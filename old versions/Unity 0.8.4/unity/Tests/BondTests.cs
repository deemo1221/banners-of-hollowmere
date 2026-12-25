using System;
using System.Collections.Generic;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Friendships, brawls, parties, loyalty, taverns and robbery.</summary>
public class BondTests
{
  /// <summary>Runs the match and returns what the town log said.</summary>
  static List<string> Run(World w, float seconds, Func<bool> until = null, Action before = null)
  {
    var log = new List<string>();
    for (int i = 0; i < seconds * 30 && !w.Over && !(until?.Invoke() ?? false); i++)
    {
      before?.Invoke();
      w.Tick();
      log.AddRange(w.Events.Where(e => e.Kind == EventKind.Log).Select(e => e.Text));
      w.Events.Clear();
    }
    return log;
  }

  static void Send(World w, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0)
  {
    w.Submit(new Command { Kind = kind, Key = key, Target = target, X = x, Y = y, Amount = amount });
    w.Tick();
  }

  static Building Build(World w, string key)
  {
    var k = w.Kingdoms[0];
    for (int i = 0; i < 700; i++)
    {
      float a = i * .7f, ring = 130 + i * .5f, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
      if (w.BuildProblem(k, key, x, y) != null) continue;
      Send(w, CommandKind.Build, key, x: x, y: y);
      var b = w.Buildings.Last();
      while (!b.Done) Run(w, 1);
      return b;
    }
    throw new InvalidOperationException("No room for a " + key + ".");
  }

  /// <summary>A rich, peaceful kingdom at Keep tier 3 with some heroes of one guild standing next to the Keep.</summary>
  static (World, Kingdom, List<Hero>) Start(string guild, int heroes, params string[] others)
  {
    var w = new World(new MatchSetup { Seed = 5, Region = "vale" });
    var k = w.Kingdoms[0];
    k.Gold = 50000;
    k.KeepTier = 3;
    var home = Build(w, guild);
    foreach (var key in others) Build(w, key);
    for (int i = 0; i < heroes; i++) Send(w, CommandKind.Recruit, target: home.Id);
    Run(w, 400, () => w.Heroes.Count == heroes);
    foreach (var h in w.Heroes)
    {
      h.Inside = false; h.Foe = null; h.Goal = null; h.Bounty = null; h.Hp = h.MaxHp;
      h.X = k.Keep.X + w.Heroes.IndexOf(h) * 25; h.Y = k.Keep.Y + 110;
    }
    w.Monsters.Clear();
    return (w, k, w.Heroes);
  }

  static void Feel(Hero a, Hero b, float value) { a.Bonds[b.Id] = value; b.Bonds[a.Id] = value; }
  static void AllFeel(List<Hero> heroes, float value) { foreach (var a in heroes) foreach (var b in heroes) if (a != b) a.Bonds[b.Id] = value; }

  /// <summary>Enough buildings for the ten houses a Tavern needs.</summary>
  static readonly string[] Town = { "lodge", "thief", "spire", "smithy", "market", "magic", "guildhall", "statue" };

  [Fact]
  public void EveryPersonalityGetsOnWithKnownOnes()
  {
    foreach (var p in GameData.Personalities.Values)
      if (p.GetsOn != null) Assert.All(p.GetsOn.Keys, key => Assert.True(key == "" || GameData.Personalities.ContainsKey(key), p.Key + " and " + key));
  }

  [Fact]
  public void LookingAtABondNeverRollsOne()
  {
    var (_, _, heroes) = Start("hall", 2);
    heroes[0].Bonds.Clear();
    Assert.Null(World.BondOf(heroes[0], heroes[1]));
    Assert.Empty(heroes[0].Bonds);
  }

  [Fact]
  public void BitterEnemiesComeToBlowsAndSettleIt()
  {
    var (w, _, heroes) = Start("hall", 2);
    Hero a = heroes[0], b = heroes[1];
    var log = Run(w, 120, () => a.Brawling != null, () => { w.Monsters.Clear(); Feel(a, b, -70); b.X = a.X + 30; b.Y = a.Y; });
    Assert.Same(b, a.Brawling);
    Assert.Same(a, b.Brawling);
    Assert.False(a.BrawlToDeath, "only sworn enemies fight to the death");
    Assert.Contains(log, l => l.Contains("come to blows"));
    float before = World.BondOf(a, b).Value + World.BondOf(b, a).Value;
    Run(w, 30, () => a.Brawling == null, w.Monsters.Clear);
    Assert.Null(b.Brawling);
    Assert.False(a.Dead || b.Dead);
    Assert.True(World.BondOf(a, b) + World.BondOf(b, a) > before, "a fair fight clears the air");
  }

  [Fact]
  public void FriendsFormAPartyAndSetOutTogether()
  {
    var (w, k, heroes) = Start("hall", 3, "guildhall");
    void Peace() { w.Monsters.Clear(); AllFeel(heroes, 80); }
    Run(w, 300, () => k.Parties.Count > 0, Peace);
    var party = Assert.Single(k.Parties);
    Assert.All(party.Members, m => Assert.Same(party, m.Party));
    Assert.Contains(party.Leader, party.Members);
    Run(w, 200, () => party.State == PartyState.Out, Peace);
    Assert.Equal(PartyState.Out, party.State);
    Run(w, 400, () => party.Trips > 0 || k.Parties.Count == 0, Peace);
    Assert.True(party.Trips > 0, "the party comes home again");
  }

  [Fact]
  public void NoGuildHallNoParties()
  {
    var (w, k, heroes) = Start("hall", 3);
    Run(w, 60, null, () => { w.Monsters.Clear(); AllFeel(heroes, 80); });
    Assert.Empty(k.Parties);
  }

  [Fact]
  public void PartiesEndWithTheirGuildHall()
  {
    var (w, k, heroes) = Start("hall", 3, "guildhall");
    Run(w, 300, () => k.Parties.Count > 0, () => { w.Monsters.Clear(); AllFeel(heroes, 80); });
    Send(w, CommandKind.Demolish, target: w.Buildings.First(b => b.Type.Key == "guildhall").Id);
    Run(w, 1);
    Assert.Empty(k.Parties);
    Assert.All(heroes, h => Assert.Null(h.Party));
  }

  [Fact]
  public void EachStatueCostsMoreThanTheLast()
  {
    var (w, k, _) = Start("hall", 1);
    Assert.Equal(200, w.CostOf(k, "statue"));
    Build(w, "statue");
    Assert.Equal(350, w.CostOf(k, "statue"));
  }

  [Fact]
  public void BountiesKeepHeroesLoyalAndNeglectDoesNot()
  {
    var (w, k, heroes) = Start("hall", 1);
    var h = heroes[0];
    h.LoyaltyDrift = 0;
    k.BountyFlow = 0;
    Run(w, 61, null, w.Monsters.Clear);
    Assert.True(h.LoyaltyDrift < 0);
    float low = h.LoyaltyDrift;
    Send(w, CommandKind.PostBounty, x: k.Keep.X + 700, y: k.Keep.Y, amount: 400);
    Run(w, 31, null, w.Monsters.Clear);
    Assert.True(h.LoyaltyDrift > low);
  }

  [Fact]
  public void ATavernOpensWhenTheTownIsBigEnough()
  {
    var (w, k, _) = Start("hall", 1, Town);
    Assert.False(World.Available(GameData.Buildings["tavern"]), "players can't place one");
    Assert.DoesNotContain(w.Buildings, b => b.Type.Key == "tavern");
    Run(w, 900, () => w.Buildings.Any(b => b.Type.Key == "tavern"), () => { w.Monsters.Clear(); k.Keep.Hp = k.Keep.MaxHp; });
    Assert.Single(w.Buildings, b => b.Type.Key == "tavern");
    Assert.True(w.Buildings.Count(b => b.Type.Key == "house") >= 10);
  }

  [Fact]
  public void HeroesDrinkTheirGoldAwayAtTheTavern()
  {
    var (w, k, heroes) = Start("hall", 1, Town);
    var h = heroes[0];
    h.LoyaltyBase = 0;
    Run(w, 900, () => w.Buildings.Any(b => b.Type.Key == "tavern" && b.Standing), () => { w.Monsters.Clear(); k.Keep.Hp = k.Keep.MaxHp; });
    Run(w, 900, () => h.Tavern != null, () => { w.Monsters.Clear(); h.Gold = 200; });
    Assert.True(h.Inside);
    var tavern = h.Tavern;
    float coffer = tavern.Coffer;
    Run(w, 20, () => h.Tavern == null, w.Monsters.Clear);
    Assert.False(h.Inside);
    Assert.InRange(h.Drank, 50, 115);
    Assert.True(h.Gold < 200 && tavern.Coffer > coffer);
  }

  [Fact]
  public void DisloyalThievesRobTheirOwnTown()
  {
    var (w, k, heroes) = Start("thief", 1, "smithy");
    var thief = heroes[0];
    var smithy = w.Buildings.First(b => b.Type.Key == "smithy");
    var log = Run(w, 600, () => thief.Stolen > 0, () => { w.Monsters.Clear(); thief.Hp = thief.MaxHp; thief.LoyaltyBase = 0; thief.LoyaltyDrift = -.3f; smithy.Coffer = Math.Max(smithy.Coffer, 400); });
    Assert.InRange(thief.Stolen, 1, World.RobMost);
    Assert.Contains(log, l => l.Contains("robbed the"));
  }
}
