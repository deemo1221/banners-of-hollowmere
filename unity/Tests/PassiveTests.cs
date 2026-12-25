using System;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>The subclass passives of level 15 that were active skills before Unity 0.9.6. Each test compares a hero who knows the passive with one who doesn't.</summary>
public class PassiveTests
{
  static float Lost(Entity e) => e.MaxHp - e.Hp;
  static void Near(float expected, float actual, float share = .02f) => Assert.True(Math.Abs(expected - actual) <= Math.Abs(expected) * share + .001f, actual + " should be " + expected);

  static (World, Hero, Monster) Start(string subclass, string skill, float foeX = 615, string foe = "bone")
  {
    var w = World.Empty();
    var h = w.Raise(subclass, 600, 600, skill == null ? new string[0] : new[] { skill });
    return (w, h, w.Place(foe, foeX, 600));
  }

  /// <summary>Something measured in two worlds with the same dice: without the passive and with it.</summary>
  static (float, float) Both(string subclass, string skill, Func<World, Hero, Monster, float> measure, float foeX = 615, string foe = "bone")
  {
    var (w, h, m) = Start(subclass, null, foeX, foe);
    float without = measure(w, h, m);
    (w, h, m) = Start(subclass, skill, foeX, foe);
    return (without, measure(w, h, m));
  }

  // ---------- melee ----------

  [Fact]
  public void SunderOpensTheGuardOfOneFoe()
  {
    var (w, h, foe) = Start("Blademaster", "Sunder");
    w.Lands(h, foe); w.Lands(h, foe);
    Near(.08f, foe.Feels(EffectKind.Frailty, w.Time));
    for (int i = 0; i < 8; i++) w.Lands(h, foe);
    Near(.2f, foe.Feels(EffectKind.Frailty, w.Time));
  }

  [Fact]
  public void BladestormAlwaysCutsAndWider()
  {
    var (without, with) = Both("Blademaster", "Bladestorm", (w, h, foe) => { var other = w.Place("bone", 600, 665); h.Momentum = 5; w.Lands(h, foe); return Lost(other); });
    Assert.Equal(0, without);
    Assert.True(with > 0);
    (without, with) = Both("Blademaster", "Bladestorm", (w, h, foe) => { var other = w.Place("bone", 600, 620); w.Lands(h, foe); return Lost(other); });
    Assert.Equal(0, without);
    Assert.True(with > 0);
  }

  [Fact]
  public void BulwarkSlamAnswersEveryThirdHit()
  {
    var (w, h, foe) = Start("Bulwark", "Bulwark Slam");
    w.Hurts(foe, h, 5); w.Hurts(foe, h, 5);
    Assert.Equal(0, Lost(foe));
    w.Hurts(foe, h, 5);
    float once = Lost(foe);
    Assert.True(once > 0 && foe.Feels(EffectKind.Chill, w.Time) == .4f);
    for (int i = 0; i < 3; i++) w.Hurts(foe, h, 5);
    Assert.Equal(once, Lost(foe)); // it needs three seconds in between
  }

  [Fact]
  public void BraceDoublesFirmnessBelowHalfHealth()
  {
    float Taken(World w, Hero h, Monster foe, float share) { h.Momentum = 5; h.Hp = h.MaxHp * share; float before = h.Hp; w.Hurts(foe, h, 20); return before - h.Hp; }
    var (same, still) = Both("Bulwark", "Brace", (w, h, foe) => Taken(w, h, foe, .9f));
    Near(same, still);
    var (without, with) = Both("Bulwark", "Brace", (w, h, foe) => Taken(w, h, foe, .45f));
    Near(without * .6f / .8f, with);
  }

  [Fact]
  public void AShellGivesLandslidesAndGuardsTheOthers()
  {
    var (w, h, foe) = Start("Mountainheart", "Landslide");
    var other = w.Place("bone", 600, 620);
    w.Lands(h, foe);
    Assert.Equal(0, Lost(other));
    w.Shells(h);
    w.Lands(h, foe);
    Assert.True(Lost(other) > 0 && other.Feels(EffectKind.Chill, w.Time) == .2f && foe.Feels(EffectKind.Chill, w.Time) == .2f);

    var (without, with) = Both("Mountainheart", "Cairn Guard", (v, s, m) => { var friend = v.Stand("sword", 700, 600); v.Shells(s); v.Hurts(m, friend, 20); return Lost(friend); });
    Near(without * .88f, with);
    (without, with) = Both("Mountainheart", "Cairn Guard", (v, s, m) => { var friend = v.Stand("sword", 700, 600); v.Hurts(m, friend, 20); return Lost(friend); });
    Near(without, with);
  }

  [Fact]
  public void SlamsReachFurtherOrHitTheirTargetHarder()
  {
    var (without, with) = Both("Quakefist", "Shockwave", (w, h, foe) => { var far = w.Place("bone", 600, 685); w.Slams(h); return Lost(far); });
    Assert.Equal(0, without);
    Assert.True(with > 0);
    var (w, h, foe) = Start("Quakefist", "Boulder Smash");
    var beside = w.Place("bone", 600, 620);
    h.StreakOn = foe;
    w.Slams(h);
    Near(2.6f / .6f, Lost(foe) / Lost(beside));
  }

  [Fact]
  public void ALeviathanIsTougherWithEachMutationAndDragsAtEverything()
  {
    var (without, with) = Both("Leviathan Spawn", "Sunken Shield", (v, s, m) => { s.Mutations.Add(GameData.Mutations["arm"]); s.Mutations.Add(GameData.Mutations["lure"]); v.Hurts(m, s, 20); return Lost(s); });
    Near(without * .84f, with);
    var (w, h, foe) = Start("Leviathan Spawn", "Undertow Grip");
    var other = w.Place("bone", 600, 612);
    w.Lands(h, foe);
    Assert.Equal((.35f, .35f), (foe.Feels(EffectKind.Chill, w.Time), other.Feels(EffectKind.Chill, w.Time)));
  }

  [Fact]
  public void DevourFinishesTheWeakAndFeedsTheMaw()
  {
    float Average(World w, Hero h, Monster foe) { foe.Hp = foe.MaxHp * .39f; float was = foe.Hp; for (int i = 0; i < 60; i++) { w.Strikes(h, foe); h.Xp = 0; } return was - foe.Hp; }
    var (without, with) = Both("Abyssal Maw", "Devour", Average);
    Near(without * 1.5f, with);
    var (w, h, _) = Start("Abyssal Maw", "Devour");
    h.Hp = h.MaxHp * .5f;
    w.Slay(h, "rat", 610, 600);
    Assert.True(h.HpShare > .57f);
  }

  [Fact]
  public void SpawningTideChangesTwoHeroesAtOnce()
  {
    var (without, with) = Both("Abyssal Maw", "Spawning Tide", (w, h, foe) =>
    {
      var friends = new[] { w.Stand("sword", 640, 600), w.Stand("sword", 650, 610) };
      w.Slay(friends[0], "rat", 620, 610);
      Assert.All(w.Heroes, o => Assert.True(o.Growths.Count <= 1));
      return w.Heroes.Sum(o => o.Growths.Count);
    });
    Assert.Equal((1f, 2f), (without, with));
  }

  [Fact]
  public void ABackstabMarksForDeathAndAThroatSlitFinishes()
  {
    var (w, h, foe) = Start("Assassin", "Death Mark");
    foe.Foe = h;
    w.Strikes(h, foe);
    Assert.Equal(0, foe.Feels(EffectKind.Frailty, w.Time));
    foe.Foe = w.Stand("sword", 640, 600);
    w.Strikes(h, foe);
    Assert.Equal(.25f, foe.Feels(EffectKind.Frailty, w.Time));

    float Cut(World v, Hero s, Monster m, float share) { m.Foe = s; m.Hp = m.MaxHp * share; float was = m.Hp; for (int i = 0; i < 40; i++) { v.Strikes(s, m); s.Xp = 0; } return was - m.Hp; }
    var (without, with) = Both("Assassin", "Throat Slit", (v, s, m) => Cut(v, s, m, .29f));
    Near(without * 2, with);
    (without, with) = Both("Assassin", "Throat Slit", (v, s, m) => Cut(v, s, m, .9f));
    Near(without, with);
  }

  [Fact]
  public void ABattleFriarChargesNewFoesAndShinesHotterInACrowd()
  {
    var (w, h, foe) = Start("Battle Friar", "Righteous Charge");
    w.Lands(h, foe);
    float first = Lost(foe);
    Assert.True(first > 0 && foe.StunnedUntil > w.Time + .9f);
    w.Lands(h, foe);
    var other = w.Place("bone", 600, 615);
    w.Lands(h, other);
    Assert.Equal((first, 0f), (Lost(foe), Lost(other))); // once every six seconds

    var (without, with) = Both("Battle Friar", "Solar Flare", (v, s, m) => { v.Place("bone", 600, 630); v.Place("bone", 600, 570); v.Radiates(s); return Lost(m); });
    Near(without * 1.3f, with);
  }

  [Fact]
  public void ADawnkeeperBlindsMonstersAndHealsTheBadlyHurtMore()
  {
    var (w, h, foe) = Start("Dawnkeeper", "Blinding Dawn");
    var far = w.Place("bone", 800, 600);
    w.Radiates(h);
    Assert.Equal((.15f, 0f), (foe.Feels(EffectKind.Blind, w.Time), far.Feels(EffectKind.Blind, w.Time)));

    float Healed(World v, Hero s, float share) { var friend = v.Stand("sword", 640, 600); friend.Hp = friend.MaxHp * share; float was = friend.Hp; v.HealsAround(s); return friend.Hp - was; }
    var (without, with) = Both("Dawnkeeper", "Sunrise", (v, s, m) => Healed(v, s, .2f));
    Assert.True(without > 0);
    Near(without * 1.5f, with, .1f);
    (without, with) = Both("Dawnkeeper", "Sunrise", (v, s, m) => Healed(v, s, .7f));
    Assert.Equal(without, with);
  }

  // ---------- shots and spells ----------

  [Fact]
  public void AShadowshotSlowsAndShootsMore()
  {
    var (w, h, foe) = Start("Shadowshot", "Crippling Shot", 700);
    h.Bow = true;
    w.Lands(h, foe);
    Assert.Equal(.4f, foe.Feels(EffectKind.Chill, w.Time));

    (w, h, foe) = Start("Shadowshot", "Repeating Crossbow", 700);
    Monster second = w.Place("bone", 720, 600), third = w.Place("bone", 730, 600);
    h.Bow = true;
    w.Lands(h, foe); w.Lands(h, foe);
    Assert.Equal(0, Lost(second));
    w.Lands(h, foe);
    Assert.True(Lost(second) > 0 && Lost(third) > 0 && Lost(foe) == 0);
    second.X = third.X = 3000;
    for (int i = 0; i < 3; i++) w.Lands(h, foe);
    Assert.True(Lost(foe) > 0);
  }

  [Fact]
  public void AStormcallersArcsReachMoreFoesAndTheSkyAnswers()
  {
    var (without, with) = Both("Stormcaller", "Lightning Storm", (w, h, foe) =>
    {
      for (int i = 0; i < 6; i++) w.Place("bone", 720 + i * 20, 600);
      w.Bursts(h, foe);
      return w.Monsters.Count(m => m != foe && Lost(m) > 0);
    }, 700);
    Assert.Equal((3f, 6f), (without, with));
    (without, with) = Both("Stormcaller", "Sky Bolt", (w, h, foe) => { w.Bursts(h, foe); float once = Lost(foe); w.Wait(1.1f, () => { h.Foe = null; h.ThinkIn = 9; }); w.Bursts(h, foe); return (Lost(foe) - once) / once; }, 700);
    Near(1, without);
    Near(1 + 2 / 1.2f, with);
  }

  [Fact]
  public void ARunewardsBurstSlowsOrShieldsItself()
  {
    var (w, h, foe) = Start("Runeward", "Rune Prison", 700);
    w.Bursts(h, foe);
    Assert.Equal(.5f, foe.Feels(EffectKind.Chill, w.Time));
    (w, h, foe) = Start("Runeward", "Sigil Shield", 700);
    w.Bursts(h, foe);
    float once = h.Wards.Single(s => s.From == "Sigil Shield").Left;
    for (int i = 0; i < 5; i++) w.Bursts(h, foe);
    Near(once * 2, h.Wards.Single(s => s.From == "Sigil Shield").Left);
  }

  [Fact]
  public void ADeadeyesArrowsBounceOrExplode()
  {
    var (w, h, foe) = Start("Deadeye", "Ricochet", 700);
    Monster near = w.Place("bone", 720, 600), next = w.Place("bone", 740, 600);
    w.Lands(h, foe);
    Assert.True(Lost(near) > 0 && Lost(next) == 0);
    (w, h, foe) = Start("Deadeye", "Explosive Arrow", 700);
    near = w.Place("bone", 720, 600);
    for (int i = 0; i < 3; i++) w.Lands(h, foe);
    Assert.Equal(0, Lost(near));
    w.Lands(h, foe);
    Assert.True(Lost(near) > 0 && Lost(foe) > 0);
  }

  [Fact]
  public void AThornwardensMarkWeakensAndItsArrowsSplinter()
  {
    var (w, h, foe) = Start("Thornwarden", "Thicket", 700);
    float before = w.Might1(foe);
    w.Lands(h, foe);
    Near(before * .88f, w.Might1(foe));
    (w, h, foe) = Start("Thornwarden", "Splinter Shot", 700);
    Monster near = w.Place("bone", 720, 600), far = w.Place("bone", 800, 600);
    w.Lands(h, foe);
    Assert.True(Lost(near) > 0 && Lost(far) == 0);
  }

  [Fact]
  public void AStormtideSplashesWiderAndHailsAtLowTide()
  {
    float Splash(World w, Hero h, Monster foe) { var other = w.Place("bone", 700, 620); w.Tide(h, true); w.Strikes(h, foe); for (int i = 0; i < 60 && Lost(foe) == 0; i++) w.Wait(.03f, () => { h.Foe = null; h.ThinkIn = 9; foe.StunnedUntil = other.StunnedUntil = w.Time + 9; }); return Lost(other) / Lost(foe); }
    var (without, with) = Both("Stormtide", "Tsunami", Splash, 700);
    Near(.5f, without, .05f);
    Near(.75f, with, .05f);
    var (w, h, foe) = Start("Stormtide", "Hailstorm", 700);
    var near = w.Place("bone", 760, 600);
    w.Tide(h, true);
    w.Lands(h, foe);
    Assert.Equal(0, Lost(near));
    w.Tide(h, false);
    w.Lands(h, foe);
    Assert.True(Lost(near) > 0);
  }

  [Fact]
  public void AMoonwellHealsMoreAtHighTideAndItsPoolsBurn()
  {
    float Healed(World w, Hero h, bool high) { w.Tide(h, high); var friend = w.Stand("sword", 640, 600); friend.Hp = friend.MaxHp * .1f; float was = friend.Hp; w.HealsAround(h); return friend.Hp - was; }
    var (without, with) = Both("Moonwell", "Full Moon", (w, h, m) => Healed(w, h, true));
    Near(without * 1.4f, with, .1f);
    (without, with) = Both("Moonwell", "Full Moon", (w, h, m) => Healed(w, h, false));
    Assert.Equal(without, with);
    foreach (bool high in new[] { true, false })
    {
      var (w, h, _) = Start("Moonwell", "Full Moon", 3000);
      w.Tide(h, high);
      h.MaxMana = h.Mana = 0;
      var friend = w.Stand("sword", 640, 600);
      friend.Hp = 5;
      h.HealIn = 0;
      w.Wait(.2f, () => h.Mana = h.Cooldown = 0);
      Assert.Equal(high, friend.Hp > 10);
    }
    foreach (bool high in new[] { true, false })
    {
      (without, with) = Both("Moonwell", "Moonbeam", (w, h, foe) => { h.Foe = foe; w.Pools(h, high); w.Ground(); return foe.Feels(EffectKind.Rot, w.Time); });
      Assert.Equal(0, without);
      Assert.True(with > 0);
    }
  }

  [Fact]
  public void AnOuterHeraldsMadnessUndoesAndItsHitsLashOut()
  {
    var (w, h, foe) = Start("Outer Herald", "Unmaking", 700);
    w.Maddens(foe, 4, h);
    Assert.Equal(.4f, foe.Feels(EffectKind.Frailty, w.Time));
    (w, h, foe) = Start("Outer Herald", "Void Tendrils", 700);
    var others = Enumerable.Range(0, 3).Select(i => w.Place("bone", 720 + i * 20, 600)).ToArray();
    w.Lands(h, foe);
    Assert.Equal(new[] { true, true, false }, others.Select(m => Lost(m) > 0));
  }

  [Fact]
  public void AMindwardensTurncoatHealsAndProtects()
  {
    var (w, h, foe) = Start("Mindwarden", "Mass Calm", 700);
    var friend = w.Stand("sword", 640, 600);
    friend.Hp = friend.MaxHp * .5f;
    w.Turns(h, foe);
    Near(.58f, friend.HpShare);
    float Taken(World v, Hero s, Monster m) { v.Turns(s, v.Place("bone", 700, 600)); v.Hurts(m, s, 20); return Lost(s); }
    var (without, with) = Both("Mindwarden", "Thoughtwall", Taken);
    Near(without * .8f, with);
    (without, with) = Both("Mindwarden", "Thoughtwall", (v, s, m) => { v.Hurts(m, s, 20); return Lost(s); });
    Near(without, with);
  }

  // ---------- beasts, bones and plague ----------

  [Fact]
  public void APackHuntsTogetherAndItsSpiritsStrikeBack()
  {
    var (w, h, foe) = Start("Packcaller", "Hunt Together");
    var friend = w.Stand("sword", 640, 600);
    w.Auras();
    Assert.Equal(0, friend.Feels(EffectKind.Fury, w.Time));
    h.Foe = foe;
    w.Auras();
    Assert.Equal((.1f, .05f), (friend.Feels(EffectKind.Fury, w.Time), friend.Feels(EffectKind.Guard, w.Time)));

    (w, h, foe) = Start("Packcaller", "Spirit Swarm");
    var wolf = w.Summon(h, "direwolf", 620, 600);
    h.SummonIn = 15;
    w.Hurts(foe, wolf, 1e6f);
    Assert.True(wolf.Dead && Lost(foe) > 0);
    Assert.Equal(5, h.SummonIn);
  }

  [Fact]
  public void APouncingPantherStunsAndLeapsAgain()
  {
    float Leap(World w, Hero h, Monster foe) { h.Foe = foe; h.Form = BeastForm.Panther; w.Changes(h); Assert.Equal(h.Skills.Count > 0, foe.StunnedUntil > w.Time); return Lost(foe); }
    var (without, with) = Both("Wildshaper", "Pounce", Leap, 700);
    Near(without * 2 / 1.5f, with);

    float LeapAgain(World w, Hero h, Monster foe)
    {
      h.Form = BeastForm.Panther;
      h.SummonIn = 99;
      w.Wait(12, () => { h.X = h.Y = 600; h.Foe = foe; h.ThinkIn = h.Cooldown = 9; h.Hp = h.MaxHp; foe.X = 690; foe.StunnedUntil = w.Time + 1; foe.Foe = null; });
      return Lost(foe);
    }
    (without, with) = Both("Wildshaper", "Pounce", LeapAgain, 690);
    Assert.Equal(0, without);
    Assert.True(with > 0);
  }

  [Fact]
  public void ABonecallersMinionsAreStrongerAndItsSpearsPierce()
  {
    var (without, with) = Both("Bonecaller", "Command the Dead", (v, s, m) => v.Might1(v.Summon(s, "skel", 620, 600)));
    Near(without * 1.4f, with);
    (without, with) = Both("Bonecaller", "Command the Dead", (v, s, m) => { var p = v.Summon(s, "skel", 620, 600); v.Hurts(m, p, 10); return Lost(p); });
    Near(without * .7f, with);
    var (w, h, foe) = Start("Bonecaller", "Bone Spear", 700);
    var between = w.Place("bone", 650, 600);
    w.Strikes(h, foe); w.Strikes(h, foe);
    Assert.Equal(0, Lost(between));
    w.Strikes(h, foe);
    Assert.True(Lost(between) > 0);
  }

  [Fact]
  public void PestilenceInfectsEveryoneAroundTheTarget()
  {
    var (without, with) = Both("Plaguebringer", "Pestilence", (w, h, foe) =>
    {
      Monster near = w.Place("bone", 730, 600), far = w.Place("bone", 900, 600);
      w.Hurts(h, foe, 50);
      Assert.Equal(0, far.Feels(EffectKind.Rot, w.Time));
      return near.Feels(EffectKind.Rot, w.Time) / foe.Feels(EffectKind.Rot, w.Time);
    }, 700);
    Assert.Equal(0, without);
    Near(.5f, with);
  }

  // ---------- Fallen Stars ----------

  [Fact]
  public void AMeteorKnightBringsStarsDownOnTheBackRow()
  {
    var (without, with) = Both("Meteor Knight", "Skyfall", (w, h, foe) =>
    {
      var archer = w.Place("bonearcher", 700, 700);
      w.Leaps(h, foe);
      w.Wait(.6f, () => { h.ThinkIn = 9; h.Foe = null; foreach (var m in w.Monsters) m.StunnedUntil = w.Time + 1; });
      return Lost(archer);
    });
    Assert.Equal(0, without);
    Assert.True(with > 0);
  }

  [Fact]
  public void VesperHealsAndSteadiesWhileTheStarShines()
  {
    var (w, h, _) = Start("Evening Guard", "Vesper");
    var friend = w.Stand("sword", 640, 600);
    friend.Hp = friend.MaxHp * .5f; friend.FearFor = 3;
    w.Put(friend, EffectKind.Chill, .4f, 5, null);
    w.Auras();
    Assert.Equal((.5f, 3f), (friend.HpShare, friend.FearFor));
    w.Shines(h, 5);
    w.Auras();
    Near(.51f, friend.HpShare, .005f);
    Assert.Equal((0f, 0f), (friend.FearFor, friend.Feels(EffectKind.Chill, w.Time)));
  }
}
