using System;
using System.IO;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Saved games, graves, decorations and villagers.</summary>
public class SaveTests
{
  static World NewGame(string region = "vale", int seed = 3) => new World(new MatchSetup { Seed = seed, Region = region });

  static void Run(World w, float seconds, Func<bool> until = null)
  {
    for (int i = 0; i < seconds * 30 && !w.Over && !(until?.Invoke() ?? false); i++) { w.Tick(); w.Events.Clear(); }
  }

  static byte[] Save(World w) { var to = new MemoryStream(); SaveGame.Write(w, to); return to.ToArray(); }
  static World Load(byte[] save) => SaveGame.Read(new MemoryStream(save));

  static void Build(World w, string key)
  {
    var k = w.Kingdoms[0];
    k.Gold += 3000;
    for (int i = 0; ; i++)
    {
      float a = i * .7f, ring = 130 + i, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
      if (w.BuildProblem(k, key, x, y) != null) continue;
      w.Submit(new Command { Kind = CommandKind.Build, Key = key, X = x, Y = y });
      Run(w, .1f);
      return;
    }
  }

  static void Hire(World w)
  {
    w.Kingdoms[0].Gold += 5000;
    foreach (var b in w.Buildings.Where(b => b.Type.Hero != null && b.Done).ToList()) w.Submit(new Command { Kind = CommandKind.Recruit, Target = b.Id });
  }

  /// <summary>A busy game some minutes in.</summary>
  static World Busy(string region, int seed, float seconds)
  {
    var w = NewGame(region, seed);
    foreach (var key in new[] { "hall", "lodge", "thief", "smithy", "market" }) Build(w, key);
    for (int i = 0; i < seconds / 20; i++) { Hire(w); w.Kingdoms[0].Keep.Hp = w.Kingdoms[0].Keep.MaxHp; Run(w, 20); }
    return w;
  }

  /// <summary>Everything that matters about where a game stands, to compare two of them.</summary>
  static string Standing(World w) => string.Join("\n",
    w.Heroes.Select(h => $"{h.Name} {h.Level} {h.X} {h.Y} {h.Hp} {h.Gold} {h.Foe?.Id} {h.Goal?.Kind}").Concat(w.Monsters.Select(m => $"{m.Name} {m.Id} {m.X} {m.Y} {m.Hp} {m.Foe?.Id}"))
      .Concat(w.Buildings.Select(b => $"{b.Name} {b.Hp} {b.Coffer}")).Concat(w.Lairs.Select(l => $"{l.Name} {l.Hp} {l.SpawnIn}")).Concat(new[] { $"{w.Time} {w.Kingdoms[0].Gold}" }));

  [Theory]
  [InlineData("vale", 3)] [InlineData("frost", 4)] [InlineData("ember", 5)] [InlineData("gloom", 6)]
  public void ALoadedGamePlaysOnExactlyLikeTheOneThatWasSaved(string region, int seed)
  {
    var w = Busy(region, seed, 700);
    Assert.False(w.Over);
    var copy = Load(Save(w));
    Assert.Equal(Standing(w), Standing(copy));
    Run(w, 60);
    Run(copy, 60);
    Assert.Equal(Standing(w), Standing(copy));
  }

  [Fact]
  public void AnOrderGivenJustBeforeSavingStillCounts()
  {
    var w = NewGame();
    w.Submit(new Command { Kind = CommandKind.SetCollectorLimit, Amount = 300 });
    var copy = Load(Save(w));
    copy.Tick();
    Assert.Equal(300, copy.Kingdoms[0].CollectorLimit);
  }

  [Fact]
  public void ALoadedGameUsesTheSameGameDataAndNotCopies()
  {
    var copy = Load(Save(Busy("vale", 3, 100)));
    Assert.All(copy.Buildings, b => Assert.Same(GameData.Buildings[b.Type.Key], b.Type));
    Assert.All(copy.Heroes, h => Assert.Same(GameData.Heroes[h.Class.Key], h.Class));
    Assert.Same(copy.Kingdoms[0], copy.Heroes[0].Kingdom);
    Assert.Same(copy.Kingdoms[0].Keep, copy.Buildings.First(b => b.Type.Key == "keep"));
  }

  [Fact]
  public void TheSummaryTellsWhatIsInASave()
  {
    var s = SaveGame.ReadSummary(new MemoryStream(Save(NewGame("frost"))));
    Assert.Equal(("Frostfang Reach", 1, 0, 8), (s.Region, s.Day, s.Heroes, s.LairsLeft));
    Assert.True((DateTime.UtcNow - s.SavedAt).TotalMinutes < 1);
  }

  [Fact]
  public void ADamagedSaveIsRefused()
  {
    var good = Save(NewGame());
    Assert.Throws<InvalidDataException>(() => Load(new byte[] { 1, 2, 3 }));
    Assert.Throws<InvalidDataException>(() => Load(good.Take(good.Length / 2).ToArray()));
    Assert.Throws<InvalidDataException>(() => Load(new byte[0]));
  }

  // ---------- graves ----------

  static void Kill(World w, int count)
  {
    for (int i = 0; i < count; i++)
    {
      if (w.Heroes.Count == 0) { Hire(w); Run(w, 60, () => w.Heroes.Count > 0); }
      var h = w.Heroes[0];
      h.Inside = false; h.DeathlessUntil = 0; h.Hp = 0; h.Pack.Clear();
      // rot finishes it off
      h.Afflictions[(int)AfflictionKind.Rot] = new Affliction { Value = 50, Until = w.Time + 9, Source = null };
      Run(w, 20, () => !w.Heroes.Contains(h));
      Assert.DoesNotContain(h, w.Heroes);
    }
  }

  [Fact]
  public void TheFifthDeathRaisesAGraveyardForAllFive()
  {
    var w = NewGame();
    Build(w, "hall");
    Run(w, 60);
    Kill(w, 4);
    Assert.DoesNotContain(w.Lairs, l => l.Type.Key == "hgrave");
    Assert.Equal(4, w.Kingdoms[0].Unburied.Count);
    int left = w.LairsLeft;
    Kill(w, 1);
    var yard = w.Lairs.Single(l => l.Type.Key == "hgrave");
    Assert.Equal(5, yard.Buried.Count);
    Assert.Empty(w.Kingdoms[0].Unburied);
    Assert.Equal(left, w.LairsLeft);
    Assert.True(yard.Type.Invulnerable);
    Assert.All(yard.Buried, g => Assert.NotEmpty(g.Cause));
    yard.EventIn = .01f;
    Run(w, .1f);
    Assert.Contains(w.Monsters, m => m.Home == yard && m.Raiding);
  }

  // ---------- decorations and villagers ----------

  [Fact]
  public void DecorationsGoUpAsTheTownGrows()
  {
    var w = NewGame();
    Run(w, 120, () => w.Buildings.Any(b => b.Type.Decoration));
    Assert.Equal("garden", w.Buildings.Single(b => b.Type.Decoration).Type.Key);
    Run(w, 60);
    Assert.Single(w.Buildings, b => b.Type.Key == "garden"); // six houses want just one
  }

  [Fact]
  public void AWreckedDecorationIsLeftAsARuin()
  {
    var w = NewGame();
    Run(w, 120, () => w.Buildings.Any(b => b.Type.Decoration));
    var garden = w.Buildings.Single(b => b.Type.Decoration);
    garden.BurnFor = 5; garden.Hp = .01f;
    w.Tick();
    Assert.True(garden.Ruin);
    Assert.Contains(garden, w.Buildings);
  }

  [Fact]
  public void VillagersBringGoldToABuilding()
  {
    var w = NewGame();
    Run(w, 60, () => w.Townsfolk.Any(t => t.Role == TownRole.Villager));
    var v = w.Townsfolk.First(t => t.Role == TownRole.Villager);
    Assert.Same(w.Kingdoms[0].Keep, v.Job); // there is nowhere else to bring it yet
    v.Stops = 0;
    float before = v.Job.Coffer;
    bool paid = false;
    Run(w, 60, () => paid |= v.Job.Coffer > before);
    Assert.True(paid);
    Assert.DoesNotContain(v, w.Townsfolk);
  }
}
