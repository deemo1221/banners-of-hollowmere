using System;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

namespace Hollowmere.Sim
{
  public sealed partial class World
  {
    public bool Runs(Hero h, Entity foe) => WantsToFlee(h, foe);
    public bool CallsForABand(Bounty b) => NeedsBand(b);
    public Point Meeting(Bounty b) => MusterAt(b);
    public bool Takes(Hero h, Bounty b) => BountyScore(h, b, false) >= .5f;
    public Building MarkOf(Monster m) => PickMark(m);
    public Building Raised(string key, float x, float y) => AddBuilding(Kingdoms[0], key, x, y, true);
  }
}

/// <summary>Heroes who gather before they attack a guarded lair, and the demons who sack the town.</summary>
public class MusterTests
{
  // ---------- gathering ----------

  /// <summary>A troll den guarded by Frost Giants far from the Keep, a bounty on it, and heroes in town.</summary>
  static (World w, Lair den, Bounty bounty) Siege(int heroes, int level, int reward, int giants = 3)
  {
    var w = World.Empty();
    var k = w.Kingdoms[0];
    float x = k.Keep.X < Map.Width / 2 ? k.Keep.X + 1100 : k.Keep.X - 1100, y = k.Keep.Y;
    var den = w.Den("den", x, y);
    k.Reveal(x, y, 500, 0);
    for (int i = 0; i < giants; i++) { var m = w.Place("giant", x + 20 * i, y + 20, den); m.Hp = m.MaxHp = 3000; }
    var classes = new[] { "sword", "path", "friar", "stone", "hex" };
    for (int i = 0; i < heroes; i++)
    {
      var h = w.Stand(classes[i % classes.Length], k.Keep.X + 20 * (i % 5), k.Keep.Y + 90 + 20 * (i / 5));
      h.Level = level;
      h.MaxHp = h.Hp = h.MaxHp * (1 + .08f * level);
    }
    var bounty = new Bounty { Id = 900001, Kingdom = k, Target = den, Reward = reward, PostedAt = w.Time };
    w.Bounties.Add(bounty);
    return (w, den, bounty);
  }

  [Fact]
  public void HeroesGatherOutOfSightBeforeTheyAttackTogether()
  {
    var (w, den, bounty) = Siege(16, 12, 1000);
    Assert.True(w.CallsForABand(bounty));
    Assert.InRange(den.Distance(w.Meeting(bounty)), 400, 500);
    for (int i = 0; i < 90 && !bounty.Marching; i++)
    {
      w.Wait(1);
      if (!bounty.Marching) Assert.DoesNotContain(w.Heroes, h => h.Foe == den);
    }
    Assert.True(bounty.Marching);
    Assert.True(w.Heroes.Count(h => h.Distance(w.Meeting(bounty)) < 200) >= 4);
  }

  [Fact]
  public void AWeakGuardNeedsNoBand()
  {
    var (w, _, bounty) = Siege(8, 12, 300, giants: 0);
    Assert.False(w.CallsForABand(bounty));
  }

  [Fact]
  public void ABandHoldsWhereAHeroAloneWouldRun()
  {
    var (w, den, bounty) = Siege(12, 10, 1000);
    var giant = w.Monsters.First(m => m.Home == den);
    var hero = w.Heroes.First(h => h.Class.Key == "hex"); // no nerves of steel
    foreach (var h in w.Heroes) { h.X = den.X + 100; h.Y = den.Y; }
    foreach (var h in w.Heroes) if (h != hero) h.X = w.Kingdoms[0].Keep.X;
    Assert.Contains(Enumerable.Range(0, 50), _ => w.Runs(hero, giant));
    bounty.Marching = true;
    foreach (var h in w.Heroes) { h.X = den.X + 100; h.Bounty = bounty; }
    Assert.DoesNotContain(Enumerable.Range(0, 50), _ => w.Runs(hero, giant));
    foreach (var h in w.Heroes) if (h != hero) h.Bounty = null; // the others have left
    Assert.True(w.Runs(hero, giant));
  }

  [Fact]
  public void MoreGoldBringsMoreHeroesToAHardFight()
  {
    int Willing(int reward) { var (w, _, bounty) = Siege(16, 10, reward); return w.Heroes.Count(h => w.Takes(h, bounty)); }
    Assert.True(Willing(1000) >= 8, Willing(1000) + " would go");
    Assert.True(Willing(1000) > Willing(100));
  }

  [Fact]
  public void TooFewHeroesGiveUpInsteadOfDying()
  {
    var (w, den, bounty) = Siege(2, 3, 2000);
    w.Wait(100);
    Assert.False(bounty.Marching);
    Assert.All(w.Heroes, h => Assert.False(h.Foe == den));
    Assert.Equal(2, w.Heroes.Count(h => !h.Dead));
  }

  // ---------- the sack of the town ----------

  static (World w, Building keep) Town()
  {
    var w = World.Empty();
    w.Buildings.RemoveAll(b => b.Kingdom == w.Kingdoms[0] && b != w.Kingdoms[0].Keep);
    return (w, w.Kingdoms[0].Keep);
  }

  static Monster Raider(World w, string key, float x, float y, bool delays = false)
  {
    var m = w.Place(key, x, y);
    while ((m.Id % 3 == 0) != delays) { w.Monsters.Remove(m); m = w.Place(key, x, y); }
    m.Band = null;
    m.Raiding = true;
    return m;
  }

  [Fact]
  public void DemonsBurnGuildsBeforeHousesAndTheKeepLast()
  {
    var (w, keep) = Town();
    var house = w.Raised("house", keep.X + 300, keep.Y);
    var guild = w.Raised("hall", keep.X - 250, keep.Y);
    var imp = Raider(w, "imp", keep.X + 350, keep.Y);
    w.Kingdoms[0].Defence = 100;
    Assert.Equal(guild, w.MarkOf(imp));
    guild.Ruin = true;
    Assert.Equal(keep, w.MarkOf(imp));
    Assert.False(house.Ruin);
  }

  [Fact]
  public void DemonsGoForTheKeepEarlyIfTheyCanDestroyIt()
  {
    var (w, keep) = Town();
    w.Raised("hall", keep.X - 250, keep.Y);
    var imp = Raider(w, "imp", keep.X + 200, keep.Y);
    for (int i = 0; i < 12; i++) Raider(w, "fiend", keep.X + 200, keep.Y + 10 * i);
    w.Kingdoms[0].Defence = 0;
    Assert.Equal(keep, w.MarkOf(imp));
    w.Kingdoms[0].Defence = 1000;
    Assert.NotEqual(keep, w.MarkOf(imp));
  }

  [Fact]
  public void SomeDemonsLookForHeroesAndTheOthersFightOnlyThoseCloseBy()
  {
    foreach (var (key, delays, away, fights) in new[] { ("imp", false, 150f, false), ("imp", false, 40f, true), ("imp", true, 150f, true), ("fiend", false, 150f, true) })
    {
      var (w, keep) = Town();
      var hero = w.Stand("sword", keep.X, keep.Y + 700);
      var demon = Raider(w, key, hero.X + away, hero.Y, delays);
      w.Hold(hero, hero.X, hero.Y);
      w.Tick();
      Assert.Equal(fights, demon.Foe == hero);
    }
  }

  [Fact]
  public void AnAttackBringsOneMagmaFiendForEveryFiveHeroes()
  {
    foreach (var (minute, most) in new[] { (10, 1), (20, 2), (30, 2) })
    {
      var w = new World(new MatchSetup { Seed = 3, Region = "ember" });
      w.Wait(1);
      w.SkipTo(minute * 60);
      w.NextAttack = .01f;
      w.Wait(.1f);
      Assert.NotEmpty(w.LastAttack);
      Assert.InRange(w.LastAttack.Count(m => m.Type.Key == "fiend"), 1, most);
      Assert.True(w.LastAttack.Count(m => m.Type.Key != "fiend") > 2);
    }
  }
}
