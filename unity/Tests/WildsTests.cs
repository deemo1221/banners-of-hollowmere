using System;
using System.Collections.Generic;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Gnarling villages, wandering monsters, places in the wilds, and day and night.</summary>
public class WildsTests
{
  static World NewGame(string region = "vale", int seed = 3) => new World(new MatchSetup { Seed = seed, Region = region });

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

  static Lair Village(World w) => w.Lairs.First(l => l.Size > 0 && l.CalmUntil == 0);
  static List<Lair> Outbuildings(World w, Lair village) => w.Lairs.Where(l => l.Parent == village).ToList();

  /// <summary>A hero of one class standing somewhere, strong enough to be left alone.</summary>
  static Hero HeroAt(World w, float x, float y, string guild = "hall")
  {
    var k = w.Kingdoms[0];
    k.Gold += 5000;
    var home = w.Buildings.Find(b => b.Type.Key == guild);
    for (int i = 0; home == null; i++)
    {
      float a = i * .7f, ring = 130 + i, px = k.Keep.X + MathF.Cos(a) * ring, py = k.Keep.Y + MathF.Sin(a) * ring;
      if (w.BuildProblem(k, guild, px, py) != null) continue;
      w.Submit(new Command { Kind = CommandKind.Build, Key = guild, X = px, Y = py });
      w.Tick();
      home = w.Buildings.Last();
    }
    Run(w, 120, () => home.Done);
    int had = w.Heroes.Count;
    w.Submit(new Command { Kind = CommandKind.Recruit, Target = home.Id });
    Run(w, 60, () => w.Heroes.Count > had);
    var h = w.Heroes.Last();
    Put(h, x, y);
    return h;
  }

  static void Put(Hero h, float x, float y) { h.X = x; h.Y = y; h.Foe = null; h.Goal = null; h.Bounty = null; h.Inside = h.Retreating = false; h.FearFor = 0; h.Hp = h.MaxHp; }

  static Place PlaceOf(World w, string key) => w.Places.First(p => p.Type.Key == key);
  static void SendTo(Hero h, Place p) { h.Foe = null; h.FearFor = 0; h.Goal = new Goal { X = p.X, Y = p.Y + p.Radius * .7f, Kind = GoalKind.Place, About = p }; }

  // ---------- villages ----------

  [Fact]
  public void AVillageStartsSmallWithTwoTowersAndAHut()
  {
    var w = NewGame();
    var village = Village(w);
    Assert.Equal(1, village.Size);
    Assert.Equal("Warchief's Hut", village.Name);
    Assert.Equal(new[] { "ghut", "gtower", "gtower" }, Outbuildings(w, village).Select(o => o.Type.Key).OrderBy(k => k));
    Assert.Equal(8, w.LairsLeft);
  }

  [Fact]
  public void VillagesGrowAndRebuildWhatTheyLose()
  {
    var w = NewGame();
    var village = Village(w);
    village.GrowIn = .01f;
    Run(w, 1);
    Assert.Equal(2, village.Size);
    Assert.Equal("Warchief's Longhouse", village.Name);
    Assert.Equal(5, Outbuildings(w, village).Count);
    Outbuildings(w, village).First(o => o.Type.Key == "gtotem").Dead = true;
    Run(w, 100);
    Assert.DoesNotContain(Outbuildings(w, village), o => o.Type.Key == "gtotem");
    village.RebuildIn = .01f;
    Run(w, 1);
    Assert.Contains(Outbuildings(w, village), o => o.Type.Key == "gtotem");
  }

  [Fact]
  public void WatchtowersShootHeroes()
  {
    var w = NewGame();
    var village = Village(w);
    var tower = Outbuildings(w, village).First(o => o.Type.Key == "gtower");
    var hero = HeroAt(w, tower.X + 100, tower.Y);
    w.Monsters.Clear();
    hero.StunnedUntil = w.Time + 5;
    float before = hero.Hp;
    Run(w, 4, null, w.Monsters.Clear);
    Assert.True(hero.Hp < before);
  }

  [Fact]
  public void WhenTheSeatFallsTheOutbuildingsGoWithItAndTheGameCanBeWon()
  {
    var w = NewGame();
    var village = Village(w);
    w.Lairs.RemoveAll(l => l != village && l.Parent != village);
    var hero = HeroAt(w, village.X + village.Radius + 10, village.Y);
    Run(w, 60, () => w.Over, () => { w.Monsters.Clear(); village.Hp = Math.Min(village.Hp, 1); Put(hero, village.X + village.Radius + 10, village.Y); hero.Foe = village; });
    Assert.True(w.Won);
    Assert.DoesNotContain(w.Lairs, l => l.Parent == village);
  }

  /// <summary>A village whose warband is on the march. The Keep holds out until then, because nobody defends it.</summary>
  static (World, Lair, Monster) Marching()
  {
    var w = NewGame();
    Lair village = null;
    var keep = w.Kingdoms[0].Keep;
    Run(w, 1500, () => (village = w.Lairs.Find(l => l.Warband != null)) != null, () => keep.Hp = keep.MaxHp);
    Assert.NotNull(village);
    return (w, village, village.Warband.Leader);
  }

  [Fact]
  public void AWarbandMarchesBehindItsWarchief()
  {
    var (w, village, chief) = Marching();
    Assert.Equal("chief", chief.Type.Key);
    Assert.True(w.Time >= 240);
    Assert.All(village.Warband.Members, m => Assert.True(m.Raiding));
    float before = chief.Distance(w.Kingdoms[0].Keep);
    Run(w, 8);
    Assert.True(chief.Dead || chief.Distance(w.Kingdoms[0].Keep) < before);
  }

  [Fact]
  public void WithoutItsWarchiefAWarbandSlipsAway()
  {
    var (w, village, chief) = Marching();
    var band = village.Warband.Members.Where(m => m != chief).ToList();
    chief.Dead = true;
    var log = Run(w, 1);
    Assert.Contains(log, l => l.Contains("Warchief is dead"));
    Assert.Null(village.Warband);
    Run(w, 25);
    Assert.All(band.Where(m => !m.Dead), m => Assert.False(m.Raiding));
    Assert.True(village.LullUntil > w.Time, "the village breeds slowly for a while");
  }

  [Fact]
  public void AWarchiefWhoFoughtHisWayUpLeadsEveryVillage()
  {
    var w = NewGame();
    var village = Village(w);
    Run(w, 400, () => w.Monsters.Any(m => m.Home == village && m.Type.Key == "chief"));
    var chief = w.Monsters.First(m => m.Home == village && m.Type.Key == "chief");
    chief.Level = 8;
    Run(w, 30, null, () => chief.CalmFor = 21);
    Assert.Equal("chief", chief.Type.Key);
    chief.KillLevel = 8;
    Run(w, 30, () => chief.Type.Key == "warlord", () => { chief.Foe = null; chief.CalmFor = 21; });
    Assert.Equal("warlord", chief.Type.Key);
    Run(w, 300, () => w.Monsters.Any(m => m != chief && m.Warband?.Leader == chief));
    Assert.Contains(w.Monsters, m => m != chief && m.Warband?.Leader == chief);
    Assert.Single(w.Monsters, m => m.Type.Key == "warlord");
  }

  // ---------- wanderers ----------

  [Fact]
  public void TheWildsAreFullOfWanderersFromTheStart()
  {
    var w = NewGame();
    Run(w, 1);
    var bands = w.Monsters.Where(m => m.Band != null && m.Band.Place == null).ToList();
    Assert.True(bands.Select(m => m.Band).Distinct().Count() > 12);
    Assert.All(bands, m => Assert.False(m.Raiding));
    Run(w, 60);
    Assert.All(bands.Where(m => !m.Dead), m => Assert.Null(m.Home));
  }

  [Fact]
  public void GnarlingsAndOtherMonstersFightEachOther()
  {
    var w = NewGame();
    Run(w, 1);
    var hulk = w.Monsters.First(m => m.Type.Family != "gnar" && m.Band != null && m.Type.Behaviour != "colossus" && m.Type.Behaviour != "scav");
    var goblin = w.Monsters.First(m => m.Type.Key == "cutter" && m.Home != null);
    goblin.X = goblin.Home.X + 60; goblin.Y = goblin.Home.Y + 60;
    hulk.X = goblin.X + 50; hulk.Y = goblin.Y;
    w.Monsters.RemoveAll(m => m != hulk && m != goblin);
    Run(w, 5, () => goblin.Foe == hulk);
    Assert.Same(hulk, goblin.Foe);
  }

  /// <summary>A wanderer of one kind, alone with nobody but the heroes.</summary>
  static Monster Lone(World w, string kind)
  {
    for (int i = 0; i < 600 && !w.Monsters.Any(m => m.Type.Key == kind); i++) Run(w, 1);
    var one = w.Monsters.First(m => m.Type.Key == kind);
    w.Monsters.RemoveAll(m => m != one);
    return one;
  }

  [Fact]
  public void AFetchlingTakesTheShapeOfAHero()
  {
    var w = NewGame("gloom");
    var fetchling = Lone(w, "fetch");
    var hero = HeroAt(w, 0, 0, "lodge");
    if (fetchling.Dead || !w.Monsters.Contains(fetchling)) w.Monsters.Add(fetchling);
    Put(hero, fetchling.X + 100, fetchling.Y);
    Run(w, 3, () => fetchling.Shape != null);
    Assert.Same(hero, fetchling.Shape);
    Assert.Equal("Fetchling (Pathfinder)", fetchling.Name);
    Assert.Equal(hero.Class.Range, fetchling.Type.Range);
    Assert.Equal("Fetchling", GameData.Monsters["fetch"].Name);
  }

  [Fact]
  public void ACrawlerEatsTheDeadAndGrows()
  {
    var w = NewGame("ember");
    var crawler = Lone(w, "crawler");
    int level = crawler.Level;
    w.Corpses.Add(new Corpse { X = crawler.X + 60, Y = crawler.Y, Type = GameData.Monsters["rat"], Until = w.Time + 30 });
    Run(w, 15, () => crawler.Level > level, () => w.Monsters.RemoveAll(m => m != crawler));
    Assert.Equal(level + 1, crawler.Level);
    Assert.Empty(w.Corpses);
  }

  [Fact]
  public void HoundsFollowAHerosScent()
  {
    var w = NewGame("frost");
    var hound = Lone(w, "hound");
    var hero = HeroAt(w, 0, 0);
    w.Monsters.RemoveAll(m => m != hound);
    if (!w.Monsters.Contains(hound)) w.Monsters.Add(hound);
    hound.X = 600; hound.Y = 600; hound.Band.X = 600; hound.Band.Y = 600; hound.Foe = null; hound.Goal = null;
    hound.Band.Size = 1; hound.Band.Scattered = false; hound.FleeFor = 0;
    // the hero walks past out of sight and leaves a trail
    for (int i = 0; i < 12; i++) { Put(hero, 690 + i * 60, 600); hound.StunnedUntil = w.Time + 2; Run(w, 1, null, () => w.Monsters.RemoveAll(m => m != hound)); }
    hound.StunnedUntil = 0;
    Put(hero, 690 + 12 * 60, 600);
    Run(w, 6, () => hound.Trailing != null || hound.Foe == hero, () => w.Monsters.RemoveAll(m => m != hound));
    Assert.True(hound.Trailing == hero || hound.Foe == hero);
  }

  [Fact]
  public void OneCairnbackAtATimeWalksTheWilds()
  {
    var w = NewGame();
    Run(w, 400, () => w.Monsters.Any(m => m.Type.Key == "cairnback"));
    var beast = w.Monsters.Single(m => m.Type.Key == "cairnback");
    float x = beast.X, y = beast.Y;
    Run(w, 20);
    Assert.True(beast.Distance(x, y) > 100, "it keeps walking");
    Assert.True(beast.Distance(w.Kingdoms[0].Keep) > 600);
    Run(w, 60);
    Assert.Single(w.Monsters, m => m.Type.Key == "cairnback");
  }

  // ---------- places ----------

  [Theory]
  [InlineData("vale")] [InlineData("frost")] [InlineData("ember")] [InlineData("gloom")]
  public void EveryMapHasPlacesToFindAwayFromTheKeep(string region)
  {
    var w = NewGame(region);
    Assert.InRange(w.Places.Count(p => p.Type.Key == "hamlet"), 3, 4);
    Assert.InRange(w.Places.Count, 15, 20);
    Assert.All(w.Places, p => Assert.True(p.Distance(w.Kingdoms[0].Keep) > 700));
    Assert.All(w.Places.Where(p => p.Type.Key == "hamlet"), p => Assert.True(p.Held && w.Monsters.Any(m => m.Band?.Place == p)));
  }

  [Fact]
  public void ARuinPaysOnceAndAShrineHeals()
  {
    var w = NewGame();
    Place ruin = PlaceOf(w, "ruin"), shrine = PlaceOf(w, "shrine");
    var hero = HeroAt(w, ruin.X + 60, ruin.Y);
    float earned = hero.Earned;
    Run(w, 20, () => ruin.Used, () => { w.Monsters.Clear(); SendTo(hero, ruin); });
    Assert.True(ruin.Used);
    Assert.True(hero.Earned >= earned + 60);
    Put(hero, shrine.X + 60, shrine.Y);
    hero.Hp = hero.MaxHp * .7f;
    Run(w, 20, () => shrine.ReadyAt > w.Time, () => { w.Monsters.Clear(); SendTo(hero, shrine); });
    Assert.Equal(hero.MaxHp, hero.Hp);
    Assert.False(shrine.Used, "a shrine recharges");
  }

  [Fact]
  public void AHoardWakesItsGuardians()
  {
    var w = NewGame();
    var hoard = PlaceOf(w, "hoard");
    var hero = HeroAt(w, hoard.X + 500, hoard.Y);
    w.Monsters.Clear();
    Put(hero, hoard.X + 100, hoard.Y);
    Run(w, 1);
    Assert.True(hoard.Woken);
    Assert.True(w.Monsters.Count(m => m.Band?.Place == hoard) >= 2);
    Assert.False(hoard.Used);
  }

  [Fact]
  public void HeroesWhoFreeAHamletSplitTheReward()
  {
    var w = NewGame();
    var hamlet = PlaceOf(w, "hamlet");
    var hero = HeroAt(w, hamlet.X, hamlet.Y + 200);
    Run(w, 1, null, () => { if (w.Monsters.Count == 0) return; Put(hero, hamlet.X, hamlet.Y + 200); });
    Assert.True(hamlet.Held, "its monsters still hold it");
    float earned = hero.Earned;
    w.Monsters.Clear();
    Put(hero, hamlet.X, hamlet.Y + 200);
    Run(w, 1);
    Assert.False(hamlet.Held);
    Assert.Equal(1, hamlet.TimesFreed);
    Assert.True(hero.Earned >= earned + World.HamletPay);
  }

  // ---------- day and night ----------

  [Fact]
  public void NightComesOnceADay()
  {
    var w = NewGame();
    Assert.Equal(0, w.Dark);
    var log = Run(w, World.DayLength * .8f, null, w.Monsters.Clear);
    Assert.Equal(DayPhase.Night, w.Phase);
    Assert.Equal(1, w.Dark);
    Assert.Contains(log, l => l.StartsWith("Dusk falls"));
    log = Run(w, World.DayLength * .3f, null, w.Monsters.Clear);
    Assert.Equal(DayPhase.Day, w.Phase);
    Assert.Equal(0, w.Dark);
    Assert.Equal(2, w.Day);
    Assert.Contains(log, l => l == "Dawn breaks on day 2.");
  }
}
