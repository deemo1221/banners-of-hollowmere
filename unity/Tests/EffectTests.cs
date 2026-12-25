using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>What the rules tell the screen, so that it can show what skills and signatures do.</summary>
public class EffectTests
{
  static (World, Hero) Start(string subclass, params string[] skills) { var w = World.Empty(); return (w, w.Raise(subclass, 600, 600, skills)); }

  [Fact]
  public void ASkillIsShownFromWhereItIsUsedToWhereItWorks()
  {
    var (w, h) = Start("Blademaster");
    var foe = w.Place("bone", 620, 600);
    foe.StunnedUntil = 1e9f;
    var strike = GameData.Skills["sword"].SelectMany(pool => pool).First(s => s.Ability?.Kind == AbilityKind.Strike || s.Ability?.Kind == AbilityKind.Area);
    h.Skills.Add(new LearnedSkill { Skill = strike });
    h.Mana = h.MaxMana = 100;
    h.Foe = foe;
    GameEvent? shown = null;
    for (int i = 0; i < 90 && shown == null; i++)
    {
      h.X = 600; h.Y = 600; h.Hp = h.MaxHp; h.Foe = foe; h.ThinkIn = 9; h.FearFor = 0;
      w.Events.Clear();
      w.Tick();
      if (w.Events.Exists(e => e.Kind == EventKind.Cast)) shown = w.Events.Find(e => e.Kind == EventKind.Cast);
    }
    Assert.NotNull(shown);
    Assert.Same(strike, shown.Value.Skill);
    Assert.InRange(shown.Value.X, 590, 610);
    Assert.InRange(shown.Value.ToX, strike.Ability.Kind == AbilityKind.Strike || strike.Ability.AtFoe ? 612 : 590, strike.Ability.Kind == AbilityKind.Strike || strike.Ability.AtFoe ? 630 : 610);
  }

  [Fact]
  public void LightningIsShownFromTheBurstToEachMonsterItJumpsTo()
  {
    var (w, h) = Start("Stormcaller");
    var foe = w.Place("bone", 700, 600);
    var close = w.Place("bone", 760, 600);
    foe.Hexes = 2;
    w.Events.Clear();
    w.Hurts(h, foe, 1);
    var link = Assert.Single(w.Events, e => e.Kind == EventKind.Link);
    Assert.Equal((foe.X, close.X, "lightning"), (link.X, link.ToX, link.Text));
  }

  [Fact]
  public void AFightingTidecallerTellsWhenTheTideTurns()
  {
    var (w, h) = Start("Stormtide");
    var foe = w.Place("bone", 700, 600);
    foe.StunnedUntil = 1e9f;
    int high = 0, low = 0;
    for (int i = 0; i < 30 * 40; i++)
    {
      h.X = 600; h.Y = 600; h.Hp = h.MaxHp; h.Foe = foe; h.FearFor = 0;
      w.Events.Clear();
      w.Tick();
      high += w.Events.Count(e => e.Text == "High tide");
      low += w.Events.Count(e => e.Text == "Low tide");
    }
    Assert.Equal((2, 2), (high, low));
  }

  [Fact]
  public void EveryPictureNamedInTheTablesHasASize()
  {
    var skills = GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(pools => pools).SelectMany(pool => pool).ToList();
    Assert.All(skills.Where(s => s.Picture != null), s => { Assert.NotNull(s.Ability); Assert.True(s.PictureSize > 0); });
    Assert.Contains(skills, s => s.Picture == "cloud");
  }
}
