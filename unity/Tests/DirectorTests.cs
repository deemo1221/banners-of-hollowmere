using System.IO;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>The read-out behind the M key: where the strength of heroes and monsters is, the attacks and the graph.</summary>
public class DirectorTests
{
  /// <summary>Half a second is enough for the next look at the town.</summary>
  const float ALook = .6f;

  [Fact]
  public void HeroesCountAsAwayIdleOrResting()
  {
    var w = World.Empty();
    var k = w.Kingdoms[0];
    float nearKeep = k.Keep.X + k.Keep.Radius + 60;
    Hero idle = w.Stand("sword", 0, 0), away = w.Stand("sword", 0, 0), resting = w.Stand("sword", 0, 0);
    w.Wait(ALook, () =>
    {
      w.Hold(idle, nearKeep, k.Keep.Y); w.Hold(away, 600, 600); w.Hold(resting, nearKeep, k.Keep.Y);
      idle.Goal = away.Goal = null;
      resting.Inside = true;
    });
    var watch = k.Watch;
    Assert.Equal(World.Power(idle), watch.Idle, 2);
    Assert.Equal(World.Power(idle), watch.Ready, 2);
    Assert.Equal(World.Power(away), watch.Away, 2);
    Assert.Equal(World.Power(resting), watch.Resting, 2);
    Assert.Equal(watch.All, watch.Away + watch.Resting + watch.Ready, 2);
    Assert.Equal(k.Defence, watch.Ready + watch.GuardsAndTowers, 2);
  }

  [Fact]
  public void MonstersCountAsAtTheBuildingsOnTheWayOrHunting()
  {
    var w = World.Empty();
    var k = w.Kingdoms[0];
    float x = k.Keep.X, y = k.Keep.Y;
    Monster near = w.Place("bone", x, y), coming = w.Place("bone", x, y), hunting = w.Place("bone", x, y), quiet = w.Place("bone", x, y);
    near.Raiding = coming.Raiding = true;
    w.Wait(ALook, () =>
    {
      foreach (var m in w.Monsters) { m.StunnedUntil = w.Time + 1; m.Foe = null; }
      near.X = x + 200; coming.X = hunting.X = quiet.X = x + 1200;
      hunting.HauntFor = 5;
    });
    var watch = k.Watch;
    Assert.Equal(near.Threat, watch.AtBuildings, 2);
    Assert.Equal(coming.Threat, watch.OnTheWay, 2);
    Assert.Equal(hunting.Threat, watch.Hunting, 2);
    Assert.Equal(w.Monsters.Sum(m => m.Threat * m.HpShare), watch.Monsters, 1); // those that hold hamlets count too
    Assert.Equal(k.Attack, watch.AtBuildings + watch.OnTheWay, 2);
    Assert.Equal(0, watch.Rivals, 2);
  }

  [Fact]
  public void TheBalanceTellsTooFewFromTooManyIdle()
  {
    var k = World.Empty().Kingdoms[0];
    k.Watch.All = 10; k.Watch.Idle = 6;
    k.Defence = 2; k.DefenceWanted = 2.5f;
    Assert.Equal(TownBalance.TooFewHome, World.BalanceOf(k));
    k.Defence = 8;
    Assert.Equal(TownBalance.TooManyIdle, World.BalanceOf(k));
    k.Defence = 5; // only 2.5 can be spared
    Assert.Equal(TownBalance.Even, World.BalanceOf(k));
  }

  [Fact]
  public void AttacksAreCountedAndTheirClocksShown()
  {
    var w = World.Empty();
    var mire = w.Den("mire", 600, 600);
    var grate = w.Den("grate", 900, 600);
    w.Place("rat", 900, 600, grate);
    grate.EventIn = 3;
    AttackPlan Plan(string name) => w.AttackPlans().Single(a => a.Name == name);
    Assert.Equal(0, Plan("Rat swarm").Next); // due, but the grate is not full
    Assert.Equal(3, w.AttackPlans().Count); // these two and the town attack
    Assert.Null(Plan("Town attack").Next); // no lair here sends any

    w.Place("hulk", 600, 600, mire);
    mire.EventIn = 20;
    Assert.Equal(20, Plan("Bog hulk raid").Next.Value, 1);
    Assert.Equal(0, Plan("Bog hulk raid").Sent);
    mire.EventIn = .1f;
    w.Wait(.5f);
    Assert.Equal(1, Plan("Bog hulk raid").Sent);
    Assert.InRange(Plan("Bog hulk raid").Next.Value, 239, 660);

    mire.CalmUntil = w.Time + 100; mire.EventIn = 30; // a far lair's clock stands still while it is calm
    Assert.Equal(130, Plan("Bog hulk raid").Next.Value, 1);
    mire.Dead = true;
    Assert.Null(Plan("Bog hulk raid").Next); // still listed, because it sent one
  }

  [Fact]
  public void TheGraphCoversTheWholeGameAndKeepsShortRaids()
  {
    var watch = new TownWatch();
    const float seconds = 7200;
    int looks = (int)(seconds / .5f);
    for (int i = 0; i < looks; i++) watch.Remember(i * .5f, 10, i == 5000 ? 50 : 1);
    Assert.InRange(watch.History.Count, TownWatch.MostPoints / 2, TownWatch.MostPoints - 1);
    Assert.True(watch.History[0].At < 40);
    Assert.True(watch.History.Last().At > seconds - 40);
    Assert.Equal(50, watch.History.Max(p => p.Attack));
    Assert.All(watch.History, p => Assert.Equal(10, p.Defence, 2));
    for (int i = 1; i < watch.History.Count; i++) Assert.True(watch.History[i].At > watch.History[i - 1].At);
  }

  [Fact]
  public void ASavedGameKeepsTheGraphAndTheCounts()
  {
    var w = new World(new MatchSetup { Seed = 3, Region = "vale" });
    w.Wait(330);
    var to = new MemoryStream();
    SaveGame.Write(w, to);
    var copy = SaveGame.Read(new MemoryStream(to.ToArray()));
    Assert.True(w.Kingdoms[0].Watch.History.Count > 100);
    Assert.Contains(w.AttackPlans(), a => a.Sent > 0);
    w.Wait(10); copy.Wait(10);
    Assert.Equal(w.Kingdoms[0].Watch.History, copy.Kingdoms[0].Watch.History);
    Assert.Equal(w.AttackPlans(), copy.AttackPlans());
  }
}
