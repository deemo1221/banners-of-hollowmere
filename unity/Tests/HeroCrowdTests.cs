using System.Linq;
using Hollowmere.Sim;
using Xunit;

namespace Hollowmere.Sim
{
  public sealed partial class World
  {
    /// <summary>What a hero with a clear head chooses to fight or walk toward next. A brave stand keeps the dice out of it.</summary>
    public Entity Picks(Hero h)
    {
      h.Gut = .01f; h.GutUntil = Time + 1e6f; h.HoldUntil = Time + 1e6f;
      Think(h);
      return h.Foe ?? (h.Goal?.Kind == GoalKind.Defend ? h.Goal.About : null);
    }
  }
}

/// <summary>Heroes don't all run to the same fight: vermin in town only call those close by, and a fight that is well in hand is left alone.</summary>
public class HeroCrowdTests
{
  const float FromKeep = 120;

  /// <summary>A Stonewarden this far from a monster that stands beside the Keep.</summary>
  static (World w, Hero hero, Monster foe) InTown(string kind, float apart, string lair = null)
  {
    var w = World.Empty();
    var keep = w.Kingdoms[0].Keep;
    w.Kingdoms[0].Reveal(keep.X, keep.Y, 40, 0);
    float x = keep.X + FromKeep, y = keep.Y;
    var foe = w.Place(kind, x, y, lair == null ? null : w.Den(lair, x, y));
    return (w, Tough(w, x + apart, y), foe);
  }

  static Hero Tough(World w, float x, float y)
  {
    var h = w.Stand("stone", x, y);
    h.Level = 20; h.ThinkIn = 9;
    return h;
  }

  /// <summary>Two strong heroes already on it.</summary>
  static void Cover(World w, Monster foe)
  {
    for (int i = 0; i < 2; i++) Tough(w, foe.X - 15, foe.Y + 10 * i).Foe = foe;
  }

  [Theory]
  [InlineData("rat", "grate")] [InlineData("bone", "hgrave")]
  public void VerminInTownOnlyCallHeroesCloseBy(string kind, string lair)
  {
    var (w, hero, foe) = InTown(kind, 300, lair);
    foe.Raiding = true;
    Assert.NotSame(foe, w.Picks(hero));
    hero.X = foe.X + 230; hero.Foe = null; hero.Goal = null; hero.LoafUntil = 0;
    Assert.Same(foe, w.Picks(hero));
  }

  [Fact]
  public void RaidersFromTheWildsStillCallHeroesFromAfar()
  {
    var (w, hero, foe) = InTown("imp", 450);
    foe.Raiding = true;
    Assert.Same(foe, w.Picks(hero));
  }

  [Theory]
  [InlineData(450)] [InlineData(150)]
  public void AFightWellInHandIsLeftAlone(float apart)
  {
    var (w, hero, foe) = InTown("imp", apart);
    foe.Raiding = true;
    Cover(w, foe);
    Assert.NotSame(foe, w.Picks(hero));
  }

  [Fact]
  public void ButNotIfTheMonsterIsAfterTheHeroOrRightBesideIt()
  {
    var (w, hero, foe) = InTown("imp", 150);
    Cover(w, foe);
    foe.Foe = hero;
    Assert.Same(foe, w.Picks(hero));

    (w, hero, foe) = InTown("imp", 60);
    Cover(w, foe);
    Assert.Same(foe, w.Picks(hero));
  }

  [Fact]
  public void AHeroTurnsToTheMonsterNobodyIsOn()
  {
    var (w, hero, foe) = InTown("imp", 120);
    Cover(w, foe);
    var other = w.Place("imp", hero.X + 140, hero.Y);
    Assert.Same(other, w.Picks(hero));
  }

  [Fact]
  public void WhoeverIsInTheFightStays()
  {
    var (w, hero, foe) = InTown("imp", 150);
    Cover(w, foe);
    hero.Foe = foe;
    Assert.Same(foe, w.Picks(hero));
  }
}
