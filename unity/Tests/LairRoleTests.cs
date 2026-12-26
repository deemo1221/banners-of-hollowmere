using System;
using System.Collections.Generic;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>What each kind of lair is for, the bands it sends into the wilds, and what a kill teaches.</summary>
public class LairRoleTests
{
  static World NewGame(string region = "vale", int seed = 3) => new World(new MatchSetup { Seed = seed, Region = region });
  static void Run(World w, float seconds) { for (int i = 0; i < seconds * 30 && !w.Over; i++) { w.Tick(); w.Events.Clear(); } }

  [Fact]
  public void EveryLairButAnOutbuildingHasARole()
  {
    foreach (var l in GameData.Lairs.Values) Assert.Equal(l.Outbuilding, l.Role == LairRole.None);
  }

  [Fact]
  public void GloomwealdHasNoMajorFoe()
  {
    var gloom = GameData.Regions.First(r => r.Key == "gloom");
    Assert.All(gloom.Lairs.Concat(gloom.FarLairs), l => Assert.Equal(LairRole.Harasser, GameData.Lairs[l].Role));
    Assert.Equal(1, gloom.Power);
  }

  [Theory]
  [InlineData("vale")] [InlineData("frost")] [InlineData("ember")] [InlineData("gloom")]
  public void LairsSendBandsOfTheirOwnKindThatRoam(string region)
  {
    var w = NewGame(region);
    var seen = new HashSet<Band>();
    for (int i = 0; i < 700; i++)
    {
      Run(w, 1);
      foreach (var m in w.Monsters.Where(m => m.Band?.From != null && seen.Add(m.Band)))
      {
        var families = m.Band.From.Type.Monsters.Select(c => GameData.Monsters[c.Monster].Family);
        Assert.Contains(m.Type.Family, families);
        Assert.False(m.Raiding);
      }
      Assert.All(w.Monsters.Where(m => !m.Dead && m.Band?.From != null).GroupBy(m => m.Band.From), g => Assert.InRange(g.Select(m => m.Band).Distinct().Count(), 1, 3));
    }
    Assert.True(seen.Count >= 5, seen.Count + " bands");
  }

  [Fact]
  public void RoamersSendMoreBandsThanMajorFoes()
  {
    var w = NewGame();
    var seen = new HashSet<Band>();
    for (int i = 0; i < 590; i++) { Run(w, 1); foreach (var m in w.Monsters) if (m.Band?.From != null) seen.Add(m.Band); }
    int Of(LairRole role) => seen.Count(b => b.From.Type.Role == role);
    Assert.True(Of(LairRole.Roamer) > Of(LairRole.MajorFoe));
  }

  /// <summary>What two heroes gain in all from one kill, and each of them.</summary>
  static (float killer, float friend) Lesson(bool together)
  {
    var w = World.Empty();
    var killer = w.Stand("sword", 600, 600);
    var friend = together ? w.Stand("sword", 640, 600) : null;
    foreach (var h in w.Heroes) { h.Level = 20; h.Xp = 0; } // too far from the next level to reach it
    w.Slay(killer, "chief", 620, 600);
    return (killer.Xp, friend?.Xp ?? 0);
  }

  [Fact]
  public void AKillTeachesMoreAndSoDoesASharedOne()
  {
    float whole = GameData.Monsters["chief"].Xp * 1.6f * 1.15f; // every kind of experience has 15% on top
    var alone = Lesson(false);
    var shared = Lesson(true);
    Assert.InRange(alone.killer, whole * .99f, whole * 1.02f);
    Assert.InRange(shared.killer, whole * .6f * .99f, whole * .6f * 1.02f);
    Assert.InRange(shared.friend, whole * .4f * .99f, whole * .4f * 1.02f);
  }

  [Fact]
  public void HeroesNearbyLearnMoreWhenNoHeroMadeTheKill()
  {
    var w = World.Empty();
    var near = w.Stand("sword", 600, 600);
    near.Level = 20; near.Xp = 0;
    var prey = w.Place("chief", 620, 600);
    w.Hurts(w.Buildings.First(b => b.Kingdom == near.Kingdom), prey, 1e9f);
    Assert.True(prey.Dead);
    float whole = GameData.Monsters["chief"].Xp * 1.6f * 1.15f;
    Assert.InRange(near.Xp, whole * .99f, whole * 1.02f);
  }
}
