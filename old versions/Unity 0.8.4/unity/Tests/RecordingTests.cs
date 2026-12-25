using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Hollowmere.Sim;
using Xunit;

/// <summary>Recordings of games, and the tallies behind them.</summary>
public class RecordingTests : IDisposable
{
  readonly string folder = Directory.CreateTempSubdirectory("replay").FullName;
  public void Dispose() => Directory.Delete(folder, true);

  static World NewGame(int seed = 3, string region = "vale") => new World(new MatchSetup { Seed = seed, Region = region });
  string PathOf(string name) => Path.Combine(folder, name);
  Recorder Record(World w, string name) => new Recorder(w, 0, name, () => new StreamWriter(PathOf(name)) { AutoFlush = true });
  List<JsonElement> Lines(string name) => File.ReadAllLines(PathOf(name)).Select(l => JsonDocument.Parse(l).RootElement).ToList();
  static string What(JsonElement line) => line.GetProperty("e").GetString();

  static void Send(World w, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0) => w.Submit(new Command { Kind = kind, Key = key, Target = target, X = x, Y = y, Amount = amount });

  /// <summary>A simple player who only uses what it can afford: guilds, shops, heroes, research and bounties.</summary>
  static void Play(World w, float seconds)
  {
    var k = w.Kingdoms[0];
    var plan = new[] { "hall", "smithy", "lodge", "market", "thief", "tower", "magic", "spire" };
    for (int i = 0; i < seconds * 30 && !w.Over; i++)
    {
      if (w.Tally.Ticks % 60 == 0)
      {
        string next = plan.FirstOrDefault(p => GameData.Buildings.ContainsKey(p) && !w.Buildings.Exists(b => b.Type.Key == p));
        if (next != null && k.Gold >= w.CostOf(k, next))
          for (int s = 0; s < 400; s++)
          {
            float a = s * .7f, ring = 130 + s, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
            if (w.BuildProblem(k, next, x, y) != null) continue;
            Send(w, CommandKind.Build, next, x: x, y: y);
            break;
          }
        foreach (var b in w.Buildings) if (b.Type.Hero != null && b.Standing && w.HeroesOf(b) < 4) { Send(w, CommandKind.Recruit, target: b.Id); break; }
        var item = GameData.Items.Values.FirstOrDefault(o => !k.Researched.Contains(o.Key) && o.Tier == 1 && k.Gold > o.ResearchCost + 200);
        if (item != null) Send(w, CommandKind.Research, item.Key);
        if (w.Tally.Ticks % 1800 == 0 && w.Lairs.Find(l => k.Seen(l.X, l.Y) && !l.Type.Invulnerable) is Lair lair) Send(w, CommandKind.PostBounty, target: lair.Id, amount: 100);
        if (k.Gold > 900) Send(w, CommandKind.UpgradeKeep);
      }
      w.Tick();
      w.Events.Clear();
    }
  }

  [Fact]
  public void RecordingAGameDoesNotChangeIt()
  {
    var plain = NewGame();
    var recorded = NewGame();
    Record(recorded, "a.jsonl");
    Play(plain, 600);
    Play(recorded, 600);
    Assert.Equal(plain.Fingerprint(), recorded.Fingerprint());
  }

  [Theory]
  [InlineData("vale", 3)] [InlineData("frost", 4)] [InlineData("ember", 5)] [InlineData("gloom", 6)]
  public void ARecordedGameCanBePlayedAgain(string region, int seed)
  {
    var w = NewGame(seed, region);
    var recorder = Record(w, "a.jsonl");
    Play(w, 900);
    recorder.End(w);
    var tape = Rerun.Read(PathOf("a.jsonl"));
    var again = Rerun.Play(tape, null, new World(tape.Setup), out int drifted);
    Assert.Equal(-1, drifted);
    Assert.Equal(w.Fingerprint(), again.Fingerprint());
    Assert.True(tape.Checks.Count >= 5);
  }

  [Fact]
  public void EveryLineIsJsonFromTheGameToItsEnd()
  {
    var w = NewGame();
    var recorder = Record(w, "a.jsonl");
    Play(w, 900);
    recorder.Clock(w, 5, false, 2);
    recorder.Looked(w.Kingdoms[0].Keep);
    recorder.End(w);
    var lines = Lines("a.jsonl");
    Assert.Equal("game", What(lines[0]));
    Assert.Equal("end", What(lines[^1]));
    var seen = lines.Select(What).ToHashSet();
    foreach (string what in new[] { "order", "minute", "hired", "level", "bought", "built", "totals", "hero", "time" }) Assert.Contains(what, seen);
    Assert.Equal(w.Kingdoms[0].HeroesFallen, lines.Count(l => What(l) == "fell"));
    Assert.Equal(w.Kingdoms[0].HeroesHired, lines.Count(l => What(l) == "hero"));
    Assert.Equal(1, lines[^1].GetProperty("looked at").GetProperty("Crown Keep").GetInt32());
  }

  [Theory]
  [InlineData("vale", 3)] [InlineData("ember", 5)] [InlineData("gloom", 36)]
  public void EveryCoinIsAccountedFor(string region, int seed)
  {
    var w = NewGame(seed, region);
    Play(w, 1200);
    var k = w.Kingdoms[0];
    Assert.Equal(k.Gold, 1000 + k.Ledger.GoldIn.Values.Sum() - k.Ledger.GoldOut.Values.Sum());
    var classes = k.Ledger.Classes.Values;
    float held = k.Roll.Where(h => !h.Dead).Sum(h => h.Gold);
    Assert.True(classes.Sum(t => t.SpentOn.Values.Sum()) > 0);
    Assert.Equal(held, classes.Sum(t => t.Gold.Values.Sum() - t.GuildCut - t.SpentOn.Values.Sum() - t.Drank - t.HealingFees - t.PurseLost), 0);
  }

  [Fact]
  public void DeathsAndKillsAddUp()
  {
    var w = NewGame(5, "ember");
    Play(w, 1500);
    var k = w.Kingdoms[0];
    Assert.True(k.HeroesFallen > 0);
    Assert.Equal(k.HeroesHired, k.Ledger.Classes.Values.Sum(t => t.Hired));
    Assert.Equal(k.HeroesFallen, k.Ledger.Classes.Values.Sum(t => t.Fallen));
    Assert.Equal(k.Roll.Sum(h => h.Kills), k.Ledger.Classes.Values.Sum(t => t.Kills.Values.Sum()));
    Assert.All(w.Tally.Monsters.Values, m => Assert.Equal(m.Killed, m.KilledBy.Values.Sum()));
    foreach (var h in k.Roll) Assert.True(h.HiredAt >= 0);
  }

  [Fact]
  public void ARefusedOrderSaysWhy()
  {
    var w = NewGame();
    var recorder = Record(w, "a.jsonl");
    w.Kingdoms[0].Gold = 10;
    Send(w, CommandKind.Build, "hall", x: w.Kingdoms[0].Keep.X + 200, y: w.Kingdoms[0].Keep.Y);
    w.Tick();
    recorder.End(w);
    var order = Lines("a.jsonl").Single(l => What(l) == "order");
    Assert.Equal("Not enough gold.", order.GetProperty("refused").GetString());
    Assert.False(order.TryGetProperty("spent", out _));
  }

  [Fact]
  public void ALoadedGameGoesOnInANewRecordingWithAllItsTotals()
  {
    var w = NewGame();
    var first = Record(w, "a.jsonl");
    Play(w, 300);
    var save = new MemoryStream();
    SaveGame.Write(w, save);
    Play(w, 120); // thrown away by loading
    first.End(w);
    var copy = SaveGame.Read(new MemoryStream(save.ToArray()));
    int hired = copy.Kingdoms[0].HeroesHired;
    var second = Record(copy, "b.jsonl");
    Play(copy, 300);
    second.End(copy);
    var head = Lines("b.jsonl")[0];
    Assert.Equal("a.jsonl", head.GetProperty("continues").GetString());
    Assert.Equal(9000, head.GetProperty("from_tick").GetInt32());
    Assert.True(hired > 0 && copy.Kingdoms[0].Ledger.Classes.Values.Sum(t => t.Hired) >= hired);
    var tape = Rerun.Read(PathOf("b.jsonl"));
    Rerun.Play(tape, null, new World(tape.Setup), out int drifted);
    Assert.Equal(-1, drifted);
  }

  [Fact]
  public void AGameNobodyPlaysLeavesNoFile()
  {
    var w = NewGame();
    var recorder = Record(w, "a.jsonl");
    w.Tick();
    recorder.End(w);
    Assert.False(File.Exists(PathOf("a.jsonl")));
    Assert.Null(w.RecordedAs);
  }

  [Fact]
  public void AFullDiskStopsTheRecordingAndNotTheGame()
  {
    var w = NewGame();
    var recorder = new Recorder(w, 0, "a.jsonl", () => throw new IOException("The disk is full."));
    Play(w, 120);
    recorder.End(w);
    Assert.Contains("The disk is full.", recorder.Problem);
    Assert.InRange(w.Time, 119, 121);
  }

  [Fact]
  public void AnOnlineGameTellsThePlayersApart()
  {
    var w = new World(new MatchSetup { Seed = 3, Region = "vale", Mode = MatchMode.Allied, Players = 2, Names = new[] { "Someone", "Else" } });
    var recorder = Record(w, "a.jsonl");
    w.Submit(new Command { Kind = CommandKind.SetCollectorLimit, Player = 1, Amount = 300 });
    for (int i = 0; i < 1900; i++) { w.Tick(); w.Events.Clear(); }
    recorder.End(w);
    var lines = Lines("a.jsonl");
    Assert.Equal(1, lines.Single(l => What(l) == "order").GetProperty("p").GetInt32());
    Assert.Equal(2, lines.Count(l => What(l) == "minute"));
    Assert.DoesNotContain("Someone", File.ReadAllText(PathOf("a.jsonl")));
  }
}
