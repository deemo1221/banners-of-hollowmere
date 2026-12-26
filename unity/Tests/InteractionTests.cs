using System;
using System.Collections.Generic;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>What happens when skills, god powers, heroes and monsters meet: staged fights in an empty wilderness.</summary>
public class InteractionTests
{
  // ---------- several effects at once ----------

  [Fact]
  public void AShieldSkillDoesNotReplaceAGodsBlessing()
  {
    var w = World.Empty();
    var hero = w.Stand("sword", 600, 600);
    var friar = w.Stand("friar", 620, 600);
    friar.Foe = w.Place("bone", 640, 600);
    w.Cast("constellation", 600, 600);
    Assert.True(w.Uses(friar, "Sanctuary"));
    Assert.Equal(.6f, hero.Feels(EffectKind.Fury, w.Time));
    Assert.Equal(.3f, hero.Feels(EffectKind.Guard, w.Time));
    w.Wait(5.1f);
    Assert.Equal(0, hero.Feels(EffectKind.Guard, w.Time));
    Assert.Equal(.6f, hero.Feels(EffectKind.Fury, w.Time));
    w.Wait(15);
    Assert.Equal(0, hero.Feels(EffectKind.Fury, w.Time));
  }

  [Theory]
  [InlineData(true)] [InlineData(false)]
  public void TheStrongerShieldCountsAndTheLongerOneOutlastsIt(bool godFirst)
  {
    var w = World.Empty();
    var warden = w.Stand("stone", 600, 600);
    warden.Hp = warden.MaxHp * .4f;
    if (godFirst) w.Cast("stoneskin", 600, 600);
    Assert.True(w.Uses(warden, "Stone Wall"));
    if (!godFirst) w.Cast("stoneskin", 600, 600);
    Assert.Equal(.5f, warden.Feels(EffectKind.Shield, w.Time));
    w.Wait(5.1f);
    Assert.Equal(.3f, warden.Feels(EffectKind.Shield, w.Time));
    w.Wait(5);
    Assert.Equal(0, warden.Feels(EffectKind.Shield, w.Time));
  }

  [Fact]
  public void WeakHitsDoNotKeepAStrongRotOrMarkAlive()
  {
    var w = World.Empty();
    var binder = w.Stand("grave", 3000, 600); // too far to join in
    var foe = w.Place("bone", 640, 600);
    w.Put(foe, EffectKind.Rot, 100, 10, null);
    w.Put(foe, EffectKind.Mark, .6f, 10, null);
    for (int second = 0; second < 20; second++)
    {
      w.Put(foe, EffectKind.Rot, 5, 4, binder);
      w.Put(foe, EffectKind.Mark, .2f, 6, binder);
      Assert.Equal(second < 10 ? 100 : 5, foe.Feels(EffectKind.Rot, w.Time));
      Assert.Equal(second < 10 ? .6f : .2f, foe.Feels(EffectKind.Mark, w.Time));
      Assert.Equal(second < 10 ? null : binder, foe.Strongest(EffectKind.Rot, w.Time).Source);
      Assert.True(foe.Effects.Count <= 4);
      w.Wait(1.01f);
    }
  }

  // ---------- stuns ----------

  [Fact]
  public void NoSkillStunsAnArea()
  {
    foreach (var skill in GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(pools => pools).SelectMany(pool => pool))
      Assert.False(skill.Ability is { Stun: > 0 } a && a.Kind != AbilityKind.Strike, skill.Name);
  }

  [Theory]
  [InlineData("blindingnoon", .5f)] [InlineData("fallingstar", .4f)] [InlineData("tremor", .5f)] [InlineData("graspingroots", .6f)] [InlineData("drowningdream", .6f)]
  public void AGodPowerHurtsAndSlowsAnAreaWithoutStunning(string power, float slow)
  {
    var w = World.Empty();
    var pair = new[] { w.Place("rat", 590, 600), w.Place("bone", 620, 600) };
    w.Cast(power, 600, 600);
    foreach (var m in pair)
    {
      Assert.True(m.Hp < m.MaxHp);
      Assert.Equal(slow, m.Feels(EffectKind.Chill, w.Time));
      Assert.True(m.StunnedUntil <= w.Time);
    }
  }

  // ---------- missing ----------

  [Fact]
  public void WhatMissesDoesNothingElseEither()
  {
    var w = World.Empty();
    var archer = w.Stand("path", 600, 600);
    var foe = w.Place("wraith", 640, 600);
    archer.Foe = foe;
    foe.Perks.Dodge = 1;
    Assert.True(w.Uses(archer, "Pinning Arrow"));
    Assert.Equal(foe.MaxHp, foe.Hp);
    Assert.True(foe.StunnedUntil <= w.Time);
    foe.Perks.Dodge = -1;
    Assert.True(w.Uses(archer, "Pinning Arrow"));
    Assert.True(foe.StunnedUntil > w.Time);
  }

  [Theory]
  [InlineData("wisp", EffectKind.Chill)] [InlineData("spinner", EffectKind.Chill)] [InlineData("hound", EffectKind.Rot)]
  public void AMonstersStingComesWithTheHit(string key, EffectKind sting)
  {
    foreach (float dodge in new[] { 1, -1 })
    {
      var w = World.Empty();
      var hero = w.Stand("sword", 600, 600);
      var monster = w.Place(key, 620, 600);
      hero.Perks.Dodge = dodge;
      w.Strikes(monster, hero);
      if (monster.Range > 40) Assert.Equal(0, hero.Feels(sting, w.Time)); // still in the air
      w.Wait(.5f, () => { hero.StunnedUntil = monster.StunnedUntil = w.Time + 1; });
      Assert.Equal(dodge < 0, hero.Feels(sting, w.Time) > 0);
    }
  }

  // ---------- fear ----------

  [Theory]
  [InlineData("hound")] [InlineData("rider")] [InlineData("cairnback")]
  public void GraveWhisperDrivesWanderersAwayFromTheHero(string key)
  {
    var w = World.Empty();
    var hero = w.Stand("stone", 1100, 900);
    var monster = w.Place(key, 1100, 1000);
    monster.Band.X = hero.X; monster.Band.Y = hero.Y; // where a hunting pack's ground is
    w.Cast("gravewhisper", 1100, 1000);
    w.Wait(5, () => w.Hold(hero, 1100, 900));
    Assert.True(monster.Distance(hero) > 200, "it is " + monster.Distance(hero) + " away");
  }

  [Fact]
  public void GraveWhisperEmptiesALairUnderAttack()
  {
    var w = World.Empty();
    var lair = w.Den("mire", 1500, 900);
    var hero = w.Stand("sword", 1500, 990);
    var hulk = w.Place("hulk", 1510, 900, lair);
    w.Cast("gravewhisper", 1510, 900);
    w.Wait(5, () => w.Hold(hero, 1500, 990));
    Assert.True(hulk.Distance(hero) > 200, "it is " + hulk.Distance(hero) + " away");
    // and with nobody there it stays home
    w.Heroes.Clear();
    hulk.X = 1510; hulk.Y = 900;
    w.Cast("gravewhisper", 1510, 900);
    w.Wait(4);
    Assert.True(hulk.Distance(lair) < 20);
  }

  [Fact]
  public void FrightenedRaidersStillRunHome()
  {
    var w = World.Empty();
    var lair = w.Den("mire", 1500, 900);
    var hero = w.Stand("sword", 2200, 960);
    var hulk = w.Place("hulk", 2300, 900, lair); // the hero stands between it and its lair
    w.Cast("gravewhisper", 2300, 900);
    w.Wait(5, () => w.Hold(hero, 2200, 960));
    Assert.True(hulk.X < 2220, "it is at " + hulk.X);
  }

  // ---------- wanderers ----------

  [Fact]
  public void OnlyItsOwnShellStopsTheCairnback()
  {
    var w = World.Empty();
    var beast = w.Place("cairnback", 1500, 1500);
    beast.Hp = beast.MaxHp * .49f;
    w.Wait(.1f);
    float x = beast.X, y = beast.Y;
    w.Wait(4);
    Assert.True(beast.Distance(x, y) < 1, "it hides in its shell");
    w.Wait(1.2f);
    beast.Hp = beast.MaxHp * .2f;
    x = beast.X; y = beast.Y;
    Assert.True(w.Uses(beast, "Cairn Ward"));
    w.Wait(3);
    Assert.True(beast.Distance(x, y) > 50, "it walked " + beast.Distance(x, y));
  }

  [Fact]
  public void TheRiderDoesNotTurnBackWhileItRecovers()
  {
    var w = World.Empty();
    var archer = w.Stand("path", 1500, 1600);
    var rider = w.Place("rider", 1500, 1500);
    rider.Hp = rider.MaxHp * .35f;
    w.Wait(1);
    Assert.True(rider.Duel.RecoverUntil > w.Time);
    w.Wait(12, () =>
    {
      archer.Hp = archer.MaxHp; archer.Foe = rider; archer.FearFor = 0; archer.ThinkIn = 9;
      rider.Hp = rider.MaxHp * .35f;
      Assert.Null(rider.Foe);
    });
    Assert.True(rider.Distance(archer) > 150, "it is " + rider.Distance(archer) + " away");
  }

  // ---------- helping each other ----------

  [Fact]
  public void ResurrectionIsKeptForHeroes()
  {
    var w = World.Empty();
    var friar = w.Stand("friar", 600, 600);
    var bones = w.Summon(friar, "skel", 610, 600);
    bones.Hp = bones.MaxHp * .1f;
    Assert.False(w.Uses(friar, "Resurrection"));
    Assert.Equal(.1f, bones.HpShare, 3);
    var ally = w.Stand("sword", 640, 600);
    ally.Hp = ally.MaxHp * .1f;
    Assert.True(w.Uses(friar, "Resurrection"));
    Assert.Equal(1, ally.HpShare);
  }

  [Theory]
  [InlineData(.31f, true)] [InlineData(.29f, false)]
  public void AStonewardenGuardsOthersOnlyWhileHealthy(float health, bool guards)
  {
    var w = World.Empty();
    var frail = w.Stand("hex", 600, 600);
    var warden = w.Stand("stone", 650, 600);
    warden.Hp = warden.MaxHp * health;
    float before = warden.Hp;
    w.Hurts(w.Place("bone", 560, 600), frail, 20);
    Assert.Equal(guards, warden.Hp < before);
    Assert.True(frail.Hp < frail.MaxHp);
  }

  // ---------- Rivals ----------

  [Fact]
  public void EnemyHeroesGetNothingFromYourKills()
  {
    var w = World.Empty(MatchMode.Rivals);
    var killer = w.Stand("sword", 600, 600);
    var friend = w.Stand("sword", 700, 600);
    var enemy = w.Stand("sword", 640, 600, 1);
    foreach (var h in w.Heroes) { h.Xp = 0; h.Gold = 0; }
    foreach (string key in new[] { "bone", "cairnback" })
    {
      var prey = w.Place(key, 620, 600);
      prey.Type = prey.Type.Copy(); prey.Type.RiseChance = 0;
      w.Hurts(killer, prey, 1e9f);
      Assert.True(prey.Dead);
    }
    w.Hurts(killer, w.Den("mire", 620, 600), 1e9f);
    Assert.True(killer.Gold > 0 && friend.Gold > 0);
    Assert.True(friend.Level > 1 || friend.Xp > 0);
    Assert.Equal(0, enemy.Gold);
    Assert.Equal(0, enemy.Xp);
    Assert.Equal(1, enemy.Level);
  }

  [Theory]
  [InlineData(100)] [InlineData(3000)]
  public void AGodsKillPaysOnlyTheFaithful(float away)
  {
    var w = World.Empty(MatchMode.Rivals);
    var mine = w.Stand("sword", 600 + away, 600);
    var enemy = w.Stand("sword", 640, 600, 1);
    mine.Xp = enemy.Xp = 0;
    var prey = w.Place("titan", 620, 600);
    prey.Hp = 1;
    w.Cast("solarlance", 620, 600);
    Assert.True(prey.Dead);
    Assert.True(mine.Level > 1 || mine.Xp > 0);
    Assert.Equal(0, enemy.Xp);
    Assert.Equal(1, enemy.Level);
  }

  [Fact]
  public void AlliesStillShareAKill()
  {
    var w = World.Empty(MatchMode.Allied);
    var killer = w.Stand("sword", 600, 600);
    var ally = w.Stand("sword", 640, 600, 1);
    ally.Xp = 0; ally.Gold = 0;
    w.Hurts(killer, w.Place("titan", 620, 600), 1e9f);
    Assert.True(ally.Level > 1 || ally.Xp > 0);
    Assert.True(ally.Gold > 0);
  }
}

namespace Hollowmere.Sim
{
  // Only in the tests: puts heroes and monsters where a test wants them, and sets off single hits, skills and powers.
  public sealed partial class World
  {
    /// <summary>A match without lairs, monsters or townsfolk, where nothing wanders in by itself.</summary>
    public static World Empty(MatchMode mode = MatchMode.Allied)
    {
      var w = new World(new MatchSetup { Seed = 5, Region = "vale", Mode = mode, Players = 2 });
      w.Lairs.Clear(); w.Monsters.Clear(); w.Townsfolk.Clear();
      w.wanderersIn = w.cairnbackIn = 1e9f;
      return w;
    }

    public float OddsOf(Hero h) => SizeUp(h).Odds(h.Hp);
    public void Frighten(Hero h, Entity by) => RunFrom(h, by);
    public Hero Stand(string heroClass, float x, float y, int player = 0)
    {
      var guild = GameData.Buildings.Values.First(b => b.Hero == heroClass);
      var home = new Building { Id = nextId++, Kingdom = Kingdoms[player], Type = guild, X = 5000, Y = 200, Radius = guild.Radius, Done = true, MaxHp = 1000, Hp = 1000 };
      Buildings.Add(home);
      var h = AddHero(home);
      h.X = x; h.Y = y; h.Inside = false;
      h.Skills.Clear();
      Refresh(h);
      h.Hp = h.MaxHp;
      return h;
    }

    /// <summary>A sturdy monster without skills. Without a lair it is a wanderer.</summary>
    public Monster Place(string key, float x, float y, Lair home = null)
    {
      var m = Hatch(key, x, y, 0, 1, 1);
      m.Skills.Clear();
      Refresh(m);
      m.X = x; m.Y = y;
      m.Hp = m.MaxHp = 1e6f;
      m.Risen = true; // the dead stay dead
      m.Home = home;
      m.Band = home != null ? null : new Band { X = x, Y = y };
      if (m.Type.Behaviour == "colossus") m.Trek = PlanTrek(0, 1);
      return m;
    }

    public Lair Den(string key, float x, float y)
    {
      var l = NewLair(GameData.Lairs[key], x, y);
      l.SpawnIn = l.EventIn = 1e9f;
      return l;
    }

    public Pet Summon(Hero owner, string key, float x, float y) { AddPet(owner, key, x, y); return Pets.Last(); }

    /// <summary>Pins a hero to a spot, unhurt and idle.</summary>
    public void Hold(Hero h, float x, float y) { h.X = x; h.Y = y; h.Hp = h.MaxHp; h.FearFor = 0; h.Inside = false; h.Foe = null; h.ThinkIn = 9; h.StunnedUntil = Time + 1; }

    public void Wait(float seconds, Action before = null) { for (int i = 0; i < seconds * 30; i++) { before?.Invoke(); Tick(); Events.Clear(); } }
    public void Cast(string power, float x, float y) => Land(GameData.Powers[power], Kingdoms[0], x, y);
    public bool Uses(Unit u, string skill) => Try(u, GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(pools => pools).SelectMany(pool => pool).First(s => s.Name == skill));
    public void Put(Unit u, EffectKind kind, float value, float seconds, Entity source) => Affect(u, kind, value, seconds, source);
    public void Strikes(Unit u, Entity foe) => Attack(u, foe);
    public void Hurts(Entity attacker, Entity target, float damage) => Hit(target, damage, attacker);
  }
}
