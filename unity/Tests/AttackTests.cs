using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

namespace Hollowmere.Sim
{
  public sealed partial class World
  {
    public float NextAttack { get => attackIn; set => attackIn = value; }
    public float SizeAt(float time) { float now = Time; Time = time; float size = AttackSize(); Time = now; return size; }
    public IReadOnlyList<Monster> LastAttack => attackers;
    public void SkipTo(float time) => Time = time;
    public Monster Born(Lair l) => SpawnMonster(l);
  }
}

/// <summary>Monster categories, how monsters grow with the clock, and the attacks on the town.</summary>
public class AttackTests
{
  static World NewGame(string region = "vale", int seed = 3) => new World(new MatchSetup { Seed = seed, Region = region });

  /// <summary>Runs with a Keep that can't fall and returns what the log said.</summary>
  static List<string> Run(World w, float seconds)
  {
    var log = new List<string>();
    var keep = w.Kingdoms[0].Keep;
    for (int i = 0; i < seconds * 30; i++)
    {
      keep.Hp = keep.MaxHp;
      w.Tick();
      log.AddRange(w.Events.Where(e => e.Kind == EventKind.Log).Select(e => e.Text));
      w.Events.Clear();
    }
    return log;
  }

  // ---------- categories ----------

  [Theory]
  [InlineData("rat", MonsterCategory.Swarm)] [InlineData("imp", MonsterCategory.Swarm)] [InlineData("cutter", MonsterCategory.Group)] [InlineData("bone", MonsterCategory.Group)]
  [InlineData("chief", MonsterCategory.Solo)] [InlineData("brute", MonsterCategory.Solo)] [InlineData("hulk", MonsterCategory.Party)] [InlineData("fiend", MonsterCategory.Party)] [InlineData("troll", MonsterCategory.Party)]
  [InlineData("titan", MonsterCategory.MultiParty)] [InlineData("warlord", MonsterCategory.MultiParty)] [InlineData("cairnback", MonsterCategory.MultiParty)]
  public void EveryMonsterHasACategory(string key, MonsterCategory category) => Assert.Equal(category, GameData.Monsters[key].Category);

  [Fact]
  public void TheCategoryAndTheStrengthNumberFollowTheHeroesItTakes()
  {
    foreach (var t in GameData.Monsters.Values)
    {
      Assert.InRange(t.HeroesNeeded, .1f, 8);
      Assert.InRange(t.Threat / t.HeroesNeeded, 1.8f, 2.4f);
      foreach (var o in GameData.Monsters.Values) if (o.HeroesNeeded > t.HeroesNeeded) Assert.True(o.Category >= t.Category);
    }
  }

  [Fact]
  public void AnEvolvedMonsterTakesMoreHeroes()
  {
    foreach (var t in GameData.Monsters.Values) if (t.EvolvesTo != null) Assert.True(GameData.Monsters[t.EvolvesTo].HeroesNeeded > t.HeroesNeeded, t.Key);
  }

  // ---------- growing with the clock ----------

  static List<Monster> Births(World w, Lair l, float time, int count = 200)
  {
    w.SkipTo(time);
    return Enumerable.Range(0, count).Select(_ => w.Born(l)).ToList();
  }

  [Fact]
  public void LevelsFollowTheClock()
  {
    var w = NewGame();
    var mire = w.Lairs.First(l => l.Type.Key == "mire");
    float Average(float minutes) => (float)Births(w, mire, minutes * 60).Average(m => m.Level);
    Assert.InRange(Average(1), 1, 2.2f);
    Assert.InRange(Average(15), 3.5f, 4.6f);
    Assert.InRange(Average(28), 5, 6.5f);
    Assert.All(w.Monsters, m => Assert.InRange(m.Level, 1, 7));
  }

  [Fact]
  public void NothingGetsStrongerAfterHalfAnHour()
  {
    var w = NewGame();
    var mire = w.Lairs.First(l => l.Type.Key == "mire");
    float at30 = Births(w, mire, 1800, 1)[0].Strength, at60 = Births(w, mire, 3600, 1)[0].Strength;
    Assert.Equal(at30, at60);
    Assert.Equal(w.SizeAt(1800), w.SizeAt(3600));
    w.SkipTo(1800); float speed = w.LairSpeed;
    w.SkipTo(3600); Assert.Equal(speed, w.LairSpeed);
  }

  [Fact]
  public void EvolvedGoblinsAreNeverYoung()
  {
    var w = NewGame();
    var warren = w.Lairs.First(l => l.Type.Key == "warren" && l.Size > 0);
    warren.Size = 5; // the largest villages raise evolved goblins
    var born = Births(w, warren, 60).Concat(Births(w, warren, 1500)).ToList();
    var evolved = born.Where(m => m.Type.Key is "brute" || m.Type.Key is "sharpeye" || m.Type.Key is "elder").ToList();
    Assert.NotEmpty(evolved);
    Assert.All(evolved, m => Assert.True(m.Level >= 5));
  }

  // ---------- town attacks ----------

  [Fact]
  public void AttacksGrowToTwelveHeroes()
  {
    var w = NewGame();
    foreach (var (minute, heroes) in new[] { (5, 2f), (10, 4f), (15, 8f), (20, 10f), (25, 12f), (30, 12f) }) Assert.Equal(heroes, w.SizeAt(minute * 60), 2);
    var forest = NewGame("gloom");
    foreach (var (minute, heroes) in new[] { (10, 4f), (20, 6f), (30, 7f) }) Assert.Equal(heroes, forest.SizeAt(minute * 60), 2);
  }

  [Theory]
  [InlineData("vale", 240, 360)] [InlineData("ember", 240, 360)] [InlineData("gloom", 480, 720)]
  public void TheFirstAttackIsAnnouncedAMinuteAhead(string region, float soonest, float latest)
  {
    var w = NewGame(region);
    Run(w, .1f);
    Assert.InRange(w.NextAttack, soonest - 1, latest);
    w.NextAttack = 61;
    Assert.DoesNotContain(Run(w, .5f), l => l.Contains("about to attack"));
    Assert.Contains(Run(w, 2), l => l.Contains("about to attack"));
    Assert.Empty(w.LastAttack);
    Run(w, 60);
    Assert.NotEmpty(w.LastAttack);
    Assert.InRange(w.NextAttack, soonest - 5, latest);
  }

  [Theory]
  [InlineData("vale")] [InlineData("ember")] [InlineData("gloom")]
  public void AnAttackIsAsLargeAsItShouldBe(string region)
  {
    var w = NewGame(region);
    w.SkipTo(1200);
    w.NextAttack = 0;
    Run(w, .05f);
    float size = w.SizeAt(1200), sent = w.LastAttack.Sum(m => m.Type.HeroesNeeded);
    Assert.InRange(sent, size - .5f, size + 1);
    Assert.All(w.LastAttack, m => Assert.True(m.Raiding));
    Assert.Contains(w.LastAttack, m => m.Type.Leader);
    Assert.Single(w.LastAttack.Select(m => m.Home).Distinct());
  }

  [Fact]
  public void AttacksDoNotOverlap()
  {
    var w = NewGame();
    w.SkipTo(600);
    w.NextAttack = 0;
    Run(w, .05f);
    var first = w.LastAttack.ToList();
    w.NextAttack = 0;
    Run(w, 1);
    Assert.Equal(first, w.LastAttack);
    foreach (var m in first) m.Dead = true;
    Run(w, 1);
    Assert.NotEqual(first, w.LastAttack);
  }

  [Fact]
  public void ADisasterDelaysTheNextAttack()
  {
    var w = NewGame();
    w.SkipTo(600);
    w.NextAttack = 0;
    Run(w, .05f);
    float next = w.NextAttack;
    w.Kingdoms[0].HeroesFallen += 4;
    Run(w, 1);
    Assert.InRange(w.NextAttack - next, 43, 90);
  }

  [Fact]
  public void WithTheLastVillageGoneNoMoreAttacksCome()
  {
    var w = NewGame();
    w.Lairs.RemoveAll(l => l.Type.Key == "warren" || l.Parent != null);
    w.SkipTo(1200);
    w.NextAttack = 0;
    Run(w, 5);
    Assert.Empty(w.LastAttack);
    Assert.Null(w.AttackPlans().Single(a => a.Name == "Town attack").Next);
  }

  [Fact]
  public void ASavedGameKeepsTheAttackClock()
  {
    var w = NewGame();
    Run(w, 400);
    var to = new MemoryStream();
    SaveGame.Write(w, to);
    var copy = SaveGame.Read(new MemoryStream(to.ToArray()));
    Assert.Equal(w.NextAttack, copy.NextAttack);
    Assert.Equal(w.LastAttack.Select(m => m.Id), copy.LastAttack.Select(m => m.Id));
    Run(w, 5); Run(copy, 5);
    Assert.Equal(w.Fingerprint(), copy.Fingerprint());
  }
}
