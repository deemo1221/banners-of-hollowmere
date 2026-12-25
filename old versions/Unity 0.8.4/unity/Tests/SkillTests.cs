using System;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Skills, class signatures and god powers.</summary>
public class SkillTests
{
  static void Run(World w, float seconds) { for (int i = 0; i < seconds * 30 && !w.Over; i++) { w.Tick(); w.Events.Clear(); } }

  static void Send(World w, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0)
  {
    w.Submit(new Command { Kind = kind, Key = key, Target = target, X = x, Y = y });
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

  /// <summary>A rich kingdom at Keep tier 3 with one guild or temple and one hero in it.</summary>
  static (World, Building, Hero) Start(string guild, string faith = null)
  {
    var w = new World(new MatchSetup { Seed = 5, Region = "vale" });
    var k = w.Kingdoms[0];
    k.Gold = 50000;
    k.KeepTier = 3;
    if (faith != null) Send(w, CommandKind.ChooseFaith, faith);
    var b = Build(w, guild);
    Send(w, CommandKind.Recruit, target: b.Id);
    while (w.Heroes.Count == 0) Run(w, 1);
    w.Monsters.Clear();
    var h = w.Heroes[0];
    h.Inside = false;
    return (w, b, h);
  }

  static Building Raise(World w, Building temple, int level)
  {
    while (temple.TempleLevel < level)
    {
      if (temple.Order == null) Send(w, CommandKind.UpgradeTemple, target: temple.Id);
      Run(w, 1);
    }
    return temple;
  }

  /// <summary>A sturdy monster next to the hero.</summary>
  static Monster Foe(World w, Hero h, float hp = 100000)
  {
    while (w.Monsters.Count == 0) Run(w, 1);
    var m = w.Monsters[0];
    w.Monsters.RemoveAll(o => o != m);
    m.X = h.X + 20; m.Y = h.Y;
    m.MaxHp = hp; m.Hp = hp;
    return m;
  }

  static void LevelTo(World w, Hero h, int level)
  {
    for (int i = 0; i < 900 && h.Level < level; i++)
    {
      h.Xp = Math.Max(h.Xp, World.XpNeeded(h) - .5f);
      var m = Foe(w, h, 1);
      h.Foe = m;
      Run(w, 1);
      h.Hp = h.MaxHp;
    }
    Assert.True(h.Level >= level, "only reached level " + h.Level);
  }

  [Fact]
  public void HeroesLearnSkillsAsTheyRise()
  {
    var (w, _, h) = Start("hall");
    Assert.Single(h.Skills);
    LevelTo(w, h, 5);
    Assert.Equal(2, h.Skills.Count);
    Assert.All(h.Skills, s => Assert.Contains(GameData.Skills["sword"].SelectMany(pool => pool), known => known == s.Skill));
    LevelTo(w, h, 10);
    Assert.NotNull(h.Subclass);
    Assert.Contains(h.Skills[2].Skill, GameData.SubclassSkills[h.Subclass.Name][0]);
  }

  [Fact]
  public void EverySubclassAndClassHasSkillsAndASignature()
  {
    foreach (var c in GameData.Heroes.Values)
    {
      Assert.True(GameData.Skills[c.Key].All(pool => pool.Length > 0), c.Name);
      Assert.False(string.IsNullOrEmpty(c.SignatureText), c.Name);
      foreach (var s in c.Subclasses) Assert.True(GameData.SubclassSkills[s.Name].All(pool => pool.Length > 0), s.Name);
    }
  }

  [Fact]
  public void KillsBuildMomentumAndPeaceEndsIt()
  {
    var (w, _, h) = Start("hall");
    LevelTo(w, h, 2);
    Assert.True(h.Momentum > 0);
    for (int i = 0; i < 30; i++) { w.Monsters.Clear(); h.Foe = null; Run(w, .5f); }
    Assert.Equal(0, h.Momentum);
  }

  [Fact]
  public void ADeepcallerMutatesForGood()
  {
    var (w, _, h) = Start("drowned", "old");
    for (int i = 0; i < 40 && h.Mutations.Count == 0; i++) { w.Monsters.Clear(); h.Inside = false; Run(w, 1); }
    Assert.Single(h.Mutations);
    Assert.Contains(h.Skills, s => s.Skill == h.Mutations[0].Skill);
  }

  [Fact]
  public void AGravebinderRaisesSkeletonsFromCorpses()
  {
    var (w, _, h) = Start("ossuary", "earth");
    var bones = new Corpse { X = h.X, Y = h.Y, Type = Foe(w, h).Type };
    for (int i = 0; i < 20 && w.Pets.Count == 0; i++)
    {
      w.Monsters.Clear();
      if (!w.Corpses.Contains(bones)) w.Corpses.Add(bones);
      bones.X = h.X; bones.Y = h.Y; bones.Until = w.Time + 30;
      Run(w, 1);
    }
    Assert.Same(h, Assert.Single(w.Pets).Owner);
    Assert.DoesNotContain(bones, w.Corpses);
    h.Dead = true;
    Run(w, 1);
    Assert.Empty(w.Pets);
  }

  [Fact]
  public void GodPowersNeedTheRightTempleLevelGoldAndTime()
  {
    var (w, temple, h) = Start("friary", "star");
    var k = w.Kingdoms[0];
    var mercy = GameData.Powers["dawnsmercy"];
    int at = k.Gold;
    Send(w, CommandKind.CastPower, "solarlance", temple.Id, h.X, h.Y);
    Assert.Equal(at, k.Gold);
    Assert.Null(w.TempleFor(k, GameData.Powers["solarlance"]));

    h.Hp = h.MaxHp * .5f;
    Send(w, CommandKind.CastPower, "dawnsmercy", temple.Id, h.X, h.Y);
    Assert.Equal(at - mercy.Cost, k.Gold);
    Assert.True(h.HpShare > .75f);

    Send(w, CommandKind.CastPower, "dawnsmercy", temple.Id, h.X, h.Y);
    Assert.Equal(at - mercy.Cost, k.Gold); // not ready again yet
    Run(w, mercy.Every);
    k.Gold = mercy.Cost - 1;
    Send(w, CommandKind.CastPower, "dawnsmercy", temple.Id, h.X, h.Y);
    Assert.Equal(mercy.Cost - 1, k.Gold);
  }

  [Fact]
  public void RaisingATempleNeedsTheKeepTier()
  {
    var (w, temple, _) = Start("friary", "star");
    var k = w.Kingdoms[0];
    k.KeepTier = 1;
    Send(w, CommandKind.UpgradeTemple, target: temple.Id);
    Assert.Null(temple.Order);
    k.KeepTier = 3;
    int before = k.Gold;
    Send(w, CommandKind.UpgradeTemple, target: temple.Id);
    Assert.Equal(before - World.TempleUpgradeCost(2), k.Gold);
    Raise(w, temple, 3);
    Assert.NotNull(w.TempleFor(k, GameData.Powers["solarlance"]));
  }

  [Fact]
  public void AFallingStarLandsAfterAMoment()
  {
    var (w, temple, h) = Start("observatory", "star");
    Raise(w, temple, 2);
    var m = Foe(w, h);
    Send(w, CommandKind.CastPower, "fallingstar", temple.Id, m.X, m.Y);
    Assert.Single(w.PowersAtWork);
    Assert.True(m.Hp > m.MaxHp - 200);
    Run(w, 1.4f);
    Assert.Empty(w.PowersAtWork);
    Assert.True(m.Hp < m.MaxHp - 200);
  }

  [Fact]
  public void DeathlessHeroesCannotFallUntilItEnds()
  {
    var (w, temple, h) = Start("ossuary", "earth");
    Raise(w, temple, 3);
    w.Monsters.Clear();
    h.Inside = false;
    Send(w, CommandKind.CastPower, "deathless", temple.Id, h.X, h.Y);
    Assert.True(h.DeathlessUntil > w.Time);
    for (int i = 0; i < 10; i++) { var m = Foe(w, h); m.Foe = h; m.Strength = 500; h.Inside = false; h.Hp = 1; Run(w, .5f); }
    Assert.False(h.Dead);
  }

  [Theory]
  [InlineData("star")] [InlineData("earth")] [InlineData("old")]
  public void EveryGodPowerCanBeCast(string faith)
  {
    var w = new World(new MatchSetup { Seed = 9, Region = "ember" });
    var k = w.Kingdoms[0];
    k.KeepTier = 3;
    Send(w, CommandKind.ChooseFaith, faith);
    foreach (var type in GameData.Buildings.Values.Where(b => b.Faith == faith && b.Hero != null))
    {
      k.Gold = 50000;
      var temple = Raise(w, Build(w, type.Key), 3);
      if (w.Heroes.Count == 0) { Send(w, CommandKind.Recruit, target: temple.Id); Run(w, 21); }
      foreach (var p in GameData.Powers.Values.Where(p => p.Temple == type.Key))
      {
        var h = w.Heroes[0];
        h.Inside = false; h.Hp = h.MaxHp;
        h.X = k.Keep.X; h.Y = k.Keep.Y + 90;
        var at = p.Target == PowerTarget.Hero ? h : (Entity)Foe(w, h);
        int gold = k.Gold;
        Send(w, CommandKind.CastPower, p.Key, temple.Id, at.X, at.Y);
        Assert.True(k.Gold <= gold - p.Cost + 50, p.Name);
        Run(w, 3);
      }
    }
  }
}
