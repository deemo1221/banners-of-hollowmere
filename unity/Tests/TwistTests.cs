using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>What each subclass does to its class ability, the passives with rules of their own, the Player and the Fallen Star.</summary>
public class TwistTests
{
  /// <summary>One hero of a subclass at 600, 600 with only these skills.</summary>
  static (World, Hero) Start(string subclass, params string[] skills) { var w = World.Empty(); return (w, w.Raise(subclass, 600, 600, skills)); }

  static void Close(float expected, float actual, float off = .01f) => Assert.True(Math.Abs(expected - actual) <= Math.Max(off, Math.Abs(expected) * off), actual + " should be " + expected);
  static float Lost(Entity e) => e.MaxHp - e.Hp;

  // ---------- the tables ----------

  [Fact]
  public void EverySubclassHasNineSkillsAndEverySpecialOneIsWritten()
  {
    var pools = GameData.SubclassSkills;
    var names = GameData.Heroes.Values.SelectMany(c => c.Subclasses).Select(s => s.Name).ToList();
    Assert.Equal(26, names.Count);
    Assert.Equal(names.OrderBy(n => n), pools.Keys.OrderBy(n => n));
    Assert.All(pools.Values, tiers => Assert.All(tiers, t => Assert.Equal(3, t.Length)));
    var special = pools.Values.Concat(GameData.Skills.Values).SelectMany(t => t).SelectMany(t => t).Where(s => s.Ability?.Kind == AbilityKind.Special).ToList();
    Assert.Equal(14, special.Count);
    foreach (var s in special) { var (w, h) = Start("Tragedian"); w.Uses(h, s.Name); } // throws if nobody wrote it
  }

  [Fact]
  public void EveryLevelFifteenSkillIsAPassive() => Assert.All(GameData.SubclassSkills.Values.SelectMany(tiers => tiers[1]), s => Assert.True(s.Ability == null, s.Name + " is not a passive"));

  [Fact]
  public void EverySkillWithoutNumbersIsKnownToTheRules()
  {
    string rules = string.Concat(Directory.GetFiles(Folder(), "World.*.cs").Select(File.ReadAllText));
    foreach (var s in GameData.SubclassSkills.Values.Concat(GameData.Skills.Values).SelectMany(t => t).SelectMany(t => t))
      if (s.Ability?.Kind == AbilityKind.Special || s.Ability == null && s.Passive == null) Assert.True(rules.Contains('"' + s.Name + '"'), "nothing does " + s.Name);

    static string Folder()
    {
      var at = new DirectoryInfo(AppContext.BaseDirectory);
      while (!Directory.Exists(Path.Combine(at.FullName, "Assets"))) at = at.Parent;
      return Path.Combine(at.FullName, "Assets/Hollowmere/Sim");
    }
  }

  // ---------- Sellswords ----------

  [Fact]
  public void ABlademasterBuildsMomentumOnOneFoeAndCutsAroundItWhenFull()
  {
    var (w, h) = Start("Blademaster");
    var foe = w.Place("bone", 615, 600);
    for (int i = 0; i < 3; i++) w.Strikes(h, foe);
    Assert.Equal(1, h.Momentum);
    var other = w.Place("bone", 600, 620);
    Assert.Equal(0, Lost(other));
    h.Momentum = 5;
    w.Strikes(h, foe);
    Assert.True(Lost(other) > 0);
  }

  [Fact]
  public void AParryBlocksAndStrikesBackEveryFiveSeconds()
  {
    var (w, h) = Start("Blademaster", "Parry");
    var foe = w.Place("bone", 615, 600);
    w.Hurts(foe, h, 50);
    Assert.Equal(0, Lost(h));
    Assert.True(Lost(foe) > 0);
    w.Hurts(foe, h, 50);
    Assert.True(Lost(h) > 0);
    var archer = w.Place("bonearcher", 700, 600);
    (w, h) = Start("Blademaster", "Parry");
    w.Hurts(w.Place("bonearcher", 700, 600), h, 50);
    Assert.True(Lost(h) > 0);
  }

  [Fact]
  public void MomentumFadesSlowlyWithUnfinishedBusiness()
  {
    foreach (bool knows in new[] { true, false })
    {
      var (w, h) = Start("Blademaster", knows ? new[] { "Unfinished Business" } : new string[0]);
      h.Momentum = 5;
      w.Wait(9, () => { h.ThinkIn = 9; h.Goal = null; });
      Assert.Equal(knows ? 3 : 0, h.Momentum);
    }
  }

  [Fact]
  public void APerfectCutReadiesTheSkills()
  {
    var (w, h) = Start("Blademaster", "Perfect Cut", "Riposte");
    foreach (int momentum in new[] { 2, 5 })
    {
      h.Momentum = momentum;
      h.Skills[1].Cooldown = 5;
      w.Slay(h, "rat", 615, 600);
      Assert.Equal(momentum == 5 ? 0 : 5, h.Skills[1].Cooldown);
    }
  }

  [Fact]
  public void ABulwarkTurnsHitsIntoMomentumThatProtectsIt()
  {
    var (w, h) = Start("Bulwark");
    var foe = w.Place("bone", 615, 600);
    w.Hurts(foe, h, 10);
    float first = Lost(h);
    w.Hurts(foe, h, 10); w.Hurts(foe, h, 10);
    Assert.Equal(1, h.Momentum);
    float before = Lost(h);
    w.Hurts(foe, h, 10);
    Close(first * .96f, Lost(h) - before);
    float dull = Dealt(0), full = Dealt(5);
    Close(dull, full, .4f); // Momentum adds nothing to its blows, which only vary by chance

    float Dealt(int momentum) { h.Momentum = momentum; float was = Lost(foe); w.Strikes(h, foe); return Lost(foe) - was; }
  }

  [Fact]
  public void ShoveBackThrowsTheAttacker()
  {
    var (w, h) = Start("Bulwark", "Shove Back");
    var foe = w.Place("bone", 615, 600);
    for (int i = 0; i < 4; i++) w.Hurts(foe, h, 1);
    Close(40, foe.Distance(h));
    Assert.True(foe.StunnedUntil > w.Time);
  }

  [Fact]
  public void ABulwarkCoversTheRetreat()
  {
    var (w, h) = Start("Bulwark", "Cover the Retreat");
    var friend = w.Stand("hex", 650, 600);
    var foe = w.Place("bone", 660, 600);
    foe.Foe = friend; friend.FearFor = 5;
    w.Wait(.05f);
    Assert.Same(h, foe.Foe);
  }

  [Fact]
  public void BreakTheWaveSpendsEveryStack()
  {
    var (w, h) = Start("Bulwark", "Break the Wave");
    var foe = w.Place("bone", 630, 600);
    h.Momentum = 5; h.Hp = h.MaxHp * .5f; h.Foe = foe; h.ThinkIn = 9;
    foe.StunnedUntil = 1e9f;
    w.Wait(.04f);
    Assert.Equal(0, h.Momentum);
    Assert.True(Lost(foe) > 0 && foe.Distance(h) > 60);
    Close(.7f, h.HpShare);
  }

  // ---------- Stonewardens ----------

  [Fact]
  public void AMountainheartsShellComesWithTheFightAndGrowsByGuarding()
  {
    var (w, h) = Start("Mountainheart", "Unmoved", "Stone Splinters");
    var foe = w.Place("bone", 640, 600);
    foe.StunnedUntil = 1e9f;
    h.Foe = foe; h.ThinkIn = 99;
    w.Wait(.04f);
    var shell = Assert.Single(h.Wards);
    Close(h.MaxHp * .1f, shell.Left);
    w.Put(h, EffectKind.Chill, .5f, 9, foe);
    Assert.Equal(0, h.Feels(EffectKind.Chill, w.Time));
    var friend = w.Stand("hex", 620, 600);
    float was = shell.Left;
    w.Hurts(foe, friend, 40);
    Assert.Equal(0, Lost(h));
    Close(was - 40 * .25f * .95f / 2, shell.Left, .1f);
    w.Hurts(foe, h, 150);
    Assert.Empty(h.Wards);
    Assert.True(Lost(foe) > 0);
    w.Put(h, EffectKind.Chill, .5f, 9, foe);
    Assert.Equal(.5f, h.Feels(EffectKind.Chill, w.Time));
  }

  [Fact]
  public void PetrifyTurnsDeathIntoStone()
  {
    var (w, h) = Start("Mountainheart", "Petrify");
    var foe = w.Place("bone", 640, 600);
    w.Hurts(foe, h, 1e6f);
    Assert.False(h.Dead);
    w.Hurts(foe, h, 1e6f);
    Assert.False(h.Dead);
    w.Monsters.Clear();
    w.Wait(3.9f);
    Assert.Equal(1, h.Hp);
    w.Wait(.2f);
    Close(.25f, h.HpShare, .02f);
    w.Hurts(w.Place("bone", 640, 600), h, 1e6f);
    Assert.True(h.Dead);
  }

  [Fact]
  public void AQuakefistLetsOutWhatItStored()
  {
    var (w, h) = Start("Quakefist", "Cracked Ground", "Rolling Quake", "Lairbreaker", "Fault Line");
    var foe = w.Place("bone", 615, 600);
    var friend = w.Stand("hex", 600, 640);
    for (int i = 0; i < 10; i++) { w.Hurts(foe, friend, 40); friend.Hp = friend.MaxHp; h.Hp = h.MaxHp; }
    Assert.True(h.Stored > 0 && h.Stored <= World.AttackOf(h) * 3.001f);
    var side = w.Place("bone", 600, 650);
    var lair = w.Den("den", 640, 560);
    lair.SpawnIn = 1;
    h.Skills[3].Cooldown = 5;
    for (int i = 0; i < 3; i++) w.Strikes(h, foe);
    Assert.Equal(0, Lost(side));
    w.Strikes(h, foe);
    Assert.True(Lost(side) > 0 && Lost(lair) > Lost(side));
    Assert.Equal(0, h.Stored);
    Assert.Equal(6, lair.SpawnIn);
    Assert.Equal(4, h.Skills[3].Cooldown);
    Assert.Equal(PatchKind.BrokenGround, Assert.Single(w.Patches).Kind);
    foe.StunnedUntil = side.StunnedUntil = 1e9f; h.StunnedUntil = 1e9f;
    w.Wait(.6f);
    Assert.Equal(.3f, side.Feels(EffectKind.Chill, w.Time));
  }

  // ---------- Deepcallers ----------

  [Fact]
  public void ALeviathanReachesFurtherWithEachMutation()
  {
    var (w, h) = Start("Leviathan Spawn", "Barnacle Crust");
    float bare = h.Range;
    foreach (var m in GameData.Mutations.Values.Take(4)) h.Mutations.Add(m);
    w.Renew(h);
    Assert.Equal(bare + 40, h.Range);
    var foe = w.Place("bone", 640, 600);
    var side = w.Place("bone", 560, 600);
    w.Strikes(h, foe);
    Assert.True(Lost(foe) > Lost(side) && Lost(side) > 0); // at once: nothing flies even at that reach
    Assert.Empty(w.Projectiles);
    float share = Hurt(100);
    Assert.Equal(2, h.Crusts);
    h.Crusts = 0;
    Close(share / .4f, Hurt(100));

    float Hurt(float damage) { h.Hp = h.MaxHp; w.Hurts(foe, h, damage); return Lost(h); }
  }

  [Fact]
  public void ALeviathanDragsStraysAndShooters()
  {
    var (w, h) = Start("Leviathan Spawn", "Dragged Under", "Kraken Arms");
    foreach (var m in GameData.Mutations.Values.Take(4)) h.Mutations.Add(m);
    w.Renew(h);
    var stray = w.Place("bone", 640, 600);
    var archer = w.Place("bonearcher", 750, 600);
    var friend = w.Stand("hex", 660, 600);
    h.Foe = stray; h.ThinkIn = 9; stray.Foe = friend; friend.ThinkIn = 9;
    w.Wait(.05f);
    Assert.Same(h, stray.Foe);
    Assert.True(stray.Distance(h) < 35);
    Assert.True(archer.Distance(h) < 40 && archer.Foe == h);
  }

  [Fact]
  public void AnAbyssalMawLendsMutationsWhenMonstersDie()
  {
    var (w, h) = Start("Abyssal Maw", "Shared Flesh", "Tailored Gift");
    var archer = w.Stand("path", 650, 600);
    h.Growths.Add(new Growth { Mutation = GameData.Mutations["ink"], Learned = new LearnedSkill { Skill = GameData.Mutations["ink"].Strong }, Until = 1e9f });
    archer.Hp = archer.MaxHp * .5f;
    w.Slay(archer, "rat", 660, 600);
    var growth = Assert.Single(archer.Growths);
    Assert.Contains(growth.Mutation.Key, new[] { "arm", "lure" });
    Close(.62f, archer.HpShare);
    w.Slay(archer, "rat", 660, 600);
    Assert.Single(archer.Growths); // at most one every five seconds
    w.Wait(25.5f, () => { w.Hold(archer, 650, 600); archer.StunnedUntil = 0; });
    Assert.Empty(archer.Growths);
    Assert.DoesNotContain(growth.Learned, archer.Skills);
  }

  [Fact]
  public void ABadlyHurtDeepcallerGrowsALampreyHusk()
  {
    var (w, h) = Start("Leviathan Spawn", "Desperate Growth", "Shed Flesh");
    var foe = w.Place("bone", 615, 600);
    foe.StunnedUntil = 1e9f;
    void Pass(float seconds) => w.Wait(seconds, () => { w.Hold(h, 600, 600); h.StunnedUntil = 0; });
    h.Hp = h.MaxHp * .7f;
    w.Hurts(foe, h, h.MaxHp * .05f);
    Assert.Empty(h.Growths); // not hurt enough yet
    foreach (var key in new[] { "fin", "lure" }) h.Growths.Add(new Growth { Mutation = GameData.Mutations[key], Learned = new LearnedSkill { Skill = GameData.Mutations[key].Strong }, Until = w.Time + 10 });
    h.Hp = h.MaxHp * .49f;
    w.Hurts(foe, h, 1);
    var husk = Assert.Single(h.Growths, g => g.Mutation.Key == "husk"); // even with two lent mutations
    Assert.Contains(husk.Learned, h.Skills);
    Close(h.MaxHp * .15f, Assert.Single(h.Wards).Left);
    Close(.15f, h.Perks.LifeSteal);
    Assert.InRange(h.HpShare, .57f, .59f);
    Pass(11);
    h.Hp = h.MaxHp * .2f; h.Wards.Clear();
    w.Hurts(foe, h, 1);
    Assert.Single(h.Growths); // Shed Flesh leaves the husk alone
    Pass(20);
    Assert.Empty(h.Growths);
    Assert.Equal(0, h.Perks.LifeSteal);
    h.Hp = h.MaxHp * .4f;
    w.Hurts(foe, h, 1);
    Assert.Empty(h.Growths); // once every 60 seconds
    Pass(30);
    h.Hp = h.MaxHp * .4f;
    w.Hurts(foe, h, 1);
    Assert.Single(h.Growths);
  }

  [Fact]
  public void NobodyGetsAHuskByChanceAndItSurvivesASave()
  {
    Assert.DoesNotContain("husk", GameData.Mutations.Keys);
    var (w, h) = Start("Leviathan Spawn", "Desperate Growth");
    var foe = w.Place("bone", 615, 600);
    h.Hp = h.MaxHp * .4f;
    w.Hurts(foe, h, 1);
    var to = new MemoryStream();
    SaveGame.Write(w, to);
    to.Position = 0;
    var copy = SaveGame.Read(to).Heroes.Single();
    Assert.Same(GameData.OwnMutations["husk"], Assert.Single(copy.Growths).Mutation);
    Assert.Contains(copy.Growths[0].Learned, copy.Skills);
    Close(h.Wards[0].Left, Assert.Single(copy.Wards).Left);
  }

  /// <summary>Whatever the dice say, a lasting mutation is never one the hero already carries for a while.</summary>
  [Fact]
  public void NobodyGetsAMutationForGoodThatTheyAlreadyHaveForAWhile()
  {
    for (int i = 0; i < 60; i++)
    {
      var (w, maw) = Start("Abyssal Maw");
      var friend = w.Stand("sword", 650, 600);
      for (int n = 0; n < i; n++) w.Rng.Range(0, 1f);
      Assert.True(w.Lends(maw, friend, 25) && w.Lends(maw, friend, 25));
      w.Mutates(maw, friend); w.Mutates(maw, friend);
      Assert.Equal(4, friend.Skills.Select(s => s.Skill.Name).Distinct().Count());
      Assert.Equal(4, friend.Mutations.Concat(friend.Growths.Select(g => g.Mutation)).Distinct().Count());
    }
  }

  [Fact]
  public void AnAbyssalMawsGrowthsSaveAndFeedTheParty()
  {
    var (w, h) = Start("Abyssal Maw", "Shed Flesh", "One Flesh");
    var friend = w.Stand("sword", 650, 600);
    var foe = w.Place("bone", 665, 600);
    h.Foe = foe;
    Assert.True(w.Lends(h, friend, 12) && w.Lends(h, h, 12));
    Assert.Single(friend.Growths);
    Assert.Single(h.Growths);
    friend.Hp = friend.MaxHp * .31f;
    w.Hurts(foe, friend, friend.MaxHp * .06f);
    Assert.Empty(friend.Growths);
    Assert.True(friend.HpShare > .5f);
    Assert.True(Lost(foe) > 0);
    Assert.Equal(.4f, foe.Feels(EffectKind.Chill, w.Time));
    Assert.True(foe.StunnedUntil <= w.Time);
    h.Mutations.Add(GameData.Mutations["shell"]);
    float before = friend.MaxHp;
    w.Wait(1.1f, () => { w.Hold(h, 600, 600); w.Hold(friend, 650, 600); });
    Close(before * 1.1f, friend.MaxHp);
    friend.Mutations.Add(GameData.Mutations["fin"]);
    friend.Hp = friend.MaxHp * .4f;
    h.Foe = foe;
    Assert.True(w.Uses(h, "Communion of Flesh"));
    Close(.48f, friend.HpShare);
    w.Wait(1.1f, () => { w.Hold(h, 1600, 600); w.Hold(friend, 650, 600); });
    Close(before, friend.MaxHp);
  }

  // ---------- Thieves ----------

  [Fact]
  public void AnAssassinVanishesAndBackstabsFirst()
  {
    var (w, h) = Start("Assassin", "Open Wounds", "Clean Getaway");
    var foe = w.Place("bone", 700, 600);
    foe.Foe = h; h.Foe = foe; h.ThinkIn = 9;
    w.Wait(.04f);
    Assert.True(h.HiddenUntil > w.Time);
    Assert.Null(foe.Foe);
    foe.Foe = h;
    w.Strikes(h, foe);
    Assert.True(foe.Feels(EffectKind.Rot, w.Time) > 0);
    Assert.False(h.HiddenUntil > w.Time);
    foe.Effects.Clear();
    h.BackstabAt = -99; // the clock stands still here
    w.Strikes(h, foe);
    Assert.Equal(0, foe.Feels(EffectKind.Rot, w.Time)); // it faces the Assassin now
    var hunter = w.Place("bone", 620, 600);
    hunter.Foe = h;
    foe.Foe = null; foe.Hp = 1;
    w.Strikes(h, foe);
    Assert.True(foe.Dead);
    Assert.Null(hunter.Foe);
    h.Foe = hunter; h.ThinkIn = h.Cooldown = 9;
    w.Wait(.04f);
    Assert.True(h.Ambush); // ready again at once
  }

  [Fact]
  public void AShadowshotShootsHarderFromFarAway()
  {
    var (w, h) = Start("Shadowshot", "Loose Purse", "Pinned Shadow");
    h.Bow = true; w.Renew(h);
    float near = Average(50), far = Average(185);
    Close(1.4f, far / near, .06f);
    Assert.True(h.Kingdom.Ledger.Classes["Shadowshot"].Gold["Loose purses"] >= 3);

    float Average(float distance)
    {
      var foe = w.Place("bone", 600 + distance, 600);
      foe.StunnedUntil = 1e9f;
      for (int i = 0; i < 60; i++) { h.Xp = 0; w.Strikes(h, foe); w.Wait(.03f, () => w.Hold(h, 600, 600)); foe.Effects.Clear(); }
      w.Wait(1, () => w.Hold(h, 600, 600));
      return Lost(foe) / 60;
    }
  }

  [Fact]
  public void ADecoyTakesTheMonstersForThreeSeconds()
  {
    var (w, h) = Start("Shadowshot", "Decoy");
    var foe = w.Place("bone", 625, 600);
    h.Foe = foe; h.ThinkIn = 9; foe.Foe = h;
    w.Wait(.04f);
    var decoy = Assert.Single(w.Pets);
    Assert.Same(decoy, foe.Foe);
    Assert.True(h.Distance(foe) > 100);
    decoy.Hp = decoy.MaxHp = 1e6f;
    w.Wait(3.1f, () => w.Hold(h, 450, 600));
    Assert.Empty(w.Pets);
  }

  // ---------- Sun Friars ----------

  [Fact]
  public void ADawnkeepersLightOverflowsAndPurifies()
  {
    var (w, h) = Start("Dawnkeeper", "Purifying Light", "Warm Glow", "Daybreak");
    var friend = w.Stand("sword", 650, 600);
    friend.Hp = friend.MaxHp * .9f;
    friend.Effects.Add(new Effect { Kind = EffectKind.Chill, Value = .3f, Until = 1e9f });
    h.HealIn = 0; h.ThinkIn = friend.ThinkIn = 9;
    w.Wait(.04f);
    Assert.Equal(friend.MaxHp, friend.Hp);
    var ward = Assert.Single(friend.Wards);
    Assert.True(ward.Left > 0 && ward.Left <= friend.MaxHp * .1f);
    Assert.Equal(0, friend.Feels(EffectKind.Chill, w.Time));
    var wraith = w.Place("wraith", 720, 600); // within 140, not 90
    wraith.StunnedUntil = 1e9f;
    w.Wait(1.1f, () => { h.Foe = null; h.ThinkIn = 9; h.FearFor = 0; });
    Assert.True(Lost(wraith) > 0);
    Assert.True(wraith.DaylitUntil > w.Time);
  }

  [Fact]
  public void ABattleFriarBurnsEverythingAndHealsWithIt()
  {
    var (w, h) = Start("Battle Friar", "Sunbrand", "Martyr's Fire", "Noonday");
    var bone = w.Place("bone", 640, 600);
    var beast = w.Place("hulk", 560, 600);
    var far = w.Place("hulk", 740, 600);
    foreach (var m in w.Monsters) { m.StunnedUntil = 1e9f; }
    var friend = w.Stand("sword", 600, 660);
    friend.Hp = friend.MaxHp * .5f;
    w.Strikes(h, far); // brands it
    float struck = Lost(far);
    w.Radiates(h);
    Assert.True(Lost(bone) > 0 && Lost(beast) > 0 && Lost(far) > struck);
    Assert.True(friend.HpShare > .5f);
    var edge = w.Place("bone", 600, 480);
    w.Radiates(h);
    Assert.Equal(0, Lost(edge));
    h.Hp = h.MaxHp * .3f;
    w.Radiates(h);
    Assert.True(Lost(edge) > 0);
    edge.StunnedUntil = 0;
    h.Foe = bone; h.ThinkIn = 9; h.Hp = h.MaxHp;
    beast.StunnedUntil = 0;
    w.Wait(.04f);
    Assert.Equal(.4f, beast.Feels(EffectKind.Chill, w.Time)); // Noonday
    Assert.True(beast.StunnedUntil <= w.Time);
  }

  // ---------- Hexwrights ----------

  [Fact]
  public void AStormcallersThirdHexJumpsAndItsSplashMarksNothing()
  {
    var (w, h) = Start("Stormcaller", "Conductor");
    var foe = w.Place("bone", 700, 600);
    var close = w.Place("bone", 720, 600);
    var chilled = w.Place("bone", 760, 600);
    foreach (var m in w.Monsters) m.StunnedUntil = 1e9f;
    w.Strikes(h, foe);
    w.Wait(1, () => w.Hold(h, 600, 600));
    Assert.Equal((1, 0), (foe.Hexes, close.Hexes));
    Assert.True(Lost(close) > 0);
    float before = Lost(close), chilledBefore = Lost(chilled);
    w.Put(chilled, EffectKind.Chill, .3f, 99, null);
    foe.Hexes = 2;
    w.Hurts(h, foe, 1);
    Assert.Equal((0, 1, 1), (foe.Hexes, close.Hexes, chilled.Hexes));
    Close((Lost(close) - before) * 1.5f, Lost(chilled) - chilledBefore);
    foe.Hexes = 2;
    w.Hurts(h, foe, 1);
    Assert.Equal((3, 1), (foe.Hexes, close.Hexes)); // not twice in a second
  }

  [Fact]
  public void AStormcallerFlashesAwayAndCallsAStorm()
  {
    var (w, h) = Start("Stormcaller", "Ride the Lightning", "Gathering Storm");
    var foe = w.Place("bone", 625, 600);
    foe.StunnedUntil = 1e9f;
    h.Foe = foe; h.ThinkIn = h.Cooldown = 9;
    w.Wait(.04f);
    Assert.True(h.Distance(foe) > 110);
    Assert.Equal(1, foe.Hexes);
    h.Bursts = 10;
    h.Cooldown = 9;
    w.Wait(6, () => { h.Cooldown = 9; h.ThinkIn = 9; });
    Assert.Equal(1, foe.Hexes); // lightning leaves no hexes
    Assert.True(Lost(foe) > World.AttackOf(h) * 4);
  }

  [Fact]
  public void ARunewardsBurstsShieldAndSilence()
  {
    var (w, h) = Start("Runeward", "Rune of Silence", "Reflecting Rune", "Rune Circle");
    var friend = w.Stand("sword", 650, 600);
    friend.Hp = friend.MaxHp * .5f;
    var foe = w.Place("hexer", 670, 600);
    foe.StunnedUntil = 1e9f;
    foe.Hexes = 2;
    w.Hurts(h, foe, 1);
    Assert.Single(friend.Wards);
    Assert.True(foe.Feels(EffectKind.Silence, w.Time) > 0);
    w.Hurts(foe, friend, 500);
    Assert.Empty(friend.Wards);
    Assert.Equal(1, foe.Hexes);
    h.Foe = foe;
    w.Wait(3.2f, () => { h.ThinkIn = 9; h.Cooldown = 9; h.HealIn = 9; h.FearFor = 0; friend.Hp = friend.MaxHp; friend.ThinkIn = 9; friend.Foe = null; });
    Assert.Equal(PatchKind.RuneCircle, Assert.Single(w.Patches).Kind);
    foe.Hexes = 1;
    w.Hurts(h, foe, 1);
    Assert.Equal(0, foe.Hexes);
    var ward = h.Wards[0];
    w.Wait(8, () => { h.ThinkIn = 9; h.Cooldown = 9; });
    Assert.Contains(ward, h.Wards); // six seconds without the circle
  }

  // ---------- Pathfinders ----------

  [Fact]
  public void ADeadeyeHitsItsPreyHarderAndHarder()
  {
    var (w, h) = Start("Deadeye");
    var foe = w.Place("bone", 700, 600);
    var next = w.Place("bone", 700, 640);
    for (int i = 0; i < 12; i++) w.Lands(h, foe);
    Close(1, h.KillOrder);
    float mine = Take(h), theirs = Take(w.Stand("path", 600, 640));
    Close(2 / 1.2f, mine / theirs, .02f); // the others get the usual mark
    foe.Dead = true;
    w.Lands(h, next);
    Close(.5f, h.KillOrder);
    w.Lands(h, w.Place("bone", 700, 660));
    Close(.3f, h.KillOrder);

    float Take(Hero from) { w.Put(foe, EffectKind.Mark, .2f, 9, h); float was = Lost(foe); w.Hurts(from, foe, 100); return Lost(foe) - was; }
  }

  [Fact]
  public void ADeadeyesFirstAndSteadiedArrows()
  {
    var (w, h) = Start("Deadeye", "First Blood", "Held Breath", "Bounty Hunter");
    var foe = w.Place("bone", 700, 600);
    var behind = w.Place("bone", 760, 600);
    var aside = w.Place("bone", 700, 660);
    h.StillFor = 2;
    w.Strikes(h, foe);
    Assert.True(w.Projectiles[0].Damage > World.AttackOf(h) * 2.5f * .84f);
    Assert.True(Lost(behind) > 0);
    Assert.Equal(0, Lost(aside));
    float before = Lost(behind);
    w.Strikes(h, foe);
    Assert.Equal(before, Lost(behind)); // it has to settle again
    w.Bounties.Add(new Bounty { Id = 1, Kingdom = h.Kingdom, Reward = 100, Target = foe });
    w.Lands(h, foe); w.Lands(h, foe);
    Close(.5f, h.KillOrder);
  }

  [Fact]
  public void AThornwardenMarksTwoAndRootsWhatComesClose()
  {
    var (w, h) = Start("Thornwarden", "Briar Patch", "Trailblazer", "Living Thicket");
    var foe = w.Place("bone", 700, 600);
    var second = w.Place("bone", 730, 600);
    foe.StunnedUntil = second.StunnedUntil = 1e9f;
    w.Strikes(h, foe);
    w.Wait(1, () => { h.ThinkIn = 9; h.Foe = null; h.FearFor = 0; });
    foreach (var m in new[] { foe, second }) { Assert.Equal(.2f, m.Feels(EffectKind.Mark, w.Time)); Assert.Equal(.2f, m.Feels(EffectKind.Chill, w.Time)); }
    foe.Hp = 1;
    var near = w.Place("bone", 705, 630);
    w.Hurts(h, foe, 100);
    Assert.Equal(.4f, near.Feels(EffectKind.Chill, w.Time));
    Assert.True(near.Feels(EffectKind.Mark, w.Time) > 0);
    var close = w.Place("bone", 650, 600);
    w.Wait(.04f);
    Assert.Equal(1, close.Feels(EffectKind.Chill, w.Time));
    float x = close.X;
    close.Foe = h; close.Cooldown = 9;
    w.Wait(.5f);
    Assert.Equal(x, close.X);
    var friend = w.Stand("sword", 620, 640);
    w.Wait(1.1f, () => { w.Hold(h, 600, 600); w.Hold(friend, 620, 640); });
    w.Put(friend, EffectKind.Chill, .5f, 9, close);
    Assert.Equal(0, friend.Feels(EffectKind.Chill, w.Time));
  }

  // ---------- Tidecallers ----------

  [Fact]
  public void MoonPhasesMakesTidesSlowAndHealTheFullFortyPercentMoreAndTenOnTop()
  {
    (float Slow, float Healed, float Damage) Tides(params string[] skills)
    {
      var (w, h) = Start("Moonwell", skills);
      var foe = w.Place("giant", 700, 600);
      foe.StunnedUntil = 1e9f;
      foe.Hp = foe.MaxHp = 1e5f;
      while (w.HighTide(h)) w.Wait(.1f, () => w.Hold(h, 600, 600));
      w.Hurts(h, foe, 40);
      float slow = foe.Feels(EffectKind.Chill, w.Time);
      while (!w.HighTide(h)) w.Wait(.1f, () => w.Hold(h, 600, 600));
      h.Hp = 20;
      float before = foe.Hp;
      w.Hurts(h, foe, 40);
      return (slow, h.Hp - 20, before - foe.Hp);
    }
    var plain = Tides();
    var moon = Tides("Moon Phases");
    Close(.3f, plain.Slow);
    Close(.42f, moon.Slow);
    Close(plain.Damage * .25f, plain.Healed);
    Close(moon.Damage * .35f + 10, moon.Healed);
  }

  [Fact]
  public void AStormtidePullsAtLowTideAndPushesAtHighTide()
  {
    foreach (bool high in new[] { false, true })
    {
      var (w, h) = Start("Stormtide", "Drowning Grip", "Storm Tide", "Turning Tide");
      while (w.HighTide(h) != high) w.Wait(.1f, () => w.Hold(h, 600, 600));
      h.WasHigh = high;
      var foe = w.Place("bone", 700, 600);
      var side = w.Place("bone", 730, 600);
      foe.StunnedUntil = side.StunnedUntil = 1e9f;
      w.Strikes(h, foe);
      w.Wait(.6f, () => w.Hold(h, 600, 600));
      if (high) Assert.True(side.X > 736); else Assert.True(side.X < 724);
      Assert.Equal(high, foe.Feels(EffectKind.Chill, w.Time) <= 0);
      for (int i = 0; i < 2; i++) w.Hurts(h, foe, 1);
      Assert.Equal(high ? 0 : 1, foe.Feels(EffectKind.Chill, w.Time));
      w.Slay(h, "rat", 600, 700);
      var fresh = w.Place("bone", 700, 700);
      h.Hp = h.MaxHp * .5f;
      w.Hurts(h, fresh, 20);
      Assert.True(fresh.Feels(EffectKind.Chill, w.Time) > 0 && h.HpShare > .5f); // both tides after a kill
      var close = w.Place("bone", 650, 600);
      close.StunnedUntil = 1e9f;
      w.Wait(10, () => { h.Foe = foe; h.Cooldown = h.ThinkIn = 9; h.FearFor = 0; h.Hp = h.MaxHp; });
      Assert.True(Lost(close) > 0); // the turn of the tide
    }
  }

  [Fact]
  public void AMoonwellLeavesPools()
  {
    var (w, h) = Start("Moonwell", "Ever-full Well", "Slack Water");
    var friend = w.Stand("sword", 700, 600);
    friend.Hp = friend.MaxHp * .2f;
    w.Heals(h, friend, 1);
    Assert.Equal(.25f, friend.Feels(EffectKind.Guard, w.Time));
    var foe = w.Place("bone", 720, 600);
    foe.StunnedUntil = 1e9f;
    var kinds = new HashSet<PatchKind>();
    w.Wait(35, () => { h.X = 600; h.Y = 600; h.HealIn = 9; h.ThinkIn = 9; h.Foe = null; h.FearFor = 0; friend.X = 700; friend.Y = 600; friend.StunnedUntil = w.Time + 1; friend.Hp = friend.MaxHp * .2f; foreach (var p in w.Patches) kinds.Add(p.Kind); Assert.True(w.Patches.Count <= 3); });
    Assert.Equal(2, kinds.Count);
    var patch = w.Patches[0];
    Assert.Equal(friend.X, patch.X);
  }

  [Fact]
  public void PoolsHealAndSlow()
  {
    var (w, h) = Start("Moonwell");
    var friend = w.Stand("sword", 700, 600);
    var foe = w.Place("bone", 720, 600);
    foe.StunnedUntil = 1e9f;
    w.Patches.Add(new Patch { Kind = PatchKind.HighPool, By = h, X = 700, Y = 600, Radius = 60, Until = w.Time + 2.05f });
    w.Patches.Add(new Patch { Kind = PatchKind.LowPool, By = h, X = 700, Y = 600, Radius = 60, Until = w.Time + 9 });
    friend.Hp = friend.MaxHp * .5f;
    w.Wait(3, () => { friend.StunnedUntil = h.StunnedUntil = w.Time + 1; });
    Close(.56f, friend.HpShare, .035f);
    Assert.Equal(.3f, foe.Feels(EffectKind.Chill, w.Time));
  }

  [Theory]
  [InlineData(20, 60)] [InlineData(125, 120)]
  public void MoonlitNightWidensPoolsAfterDark(float at, float width)
  {
    var (w, h) = Start("Moonwell", "Moonlit Night");
    var friend = w.Stand("sword", 700, 600);
    w.Time = at;
    var widths = new HashSet<float>();
    w.Wait(11, () => { h.X = 600; h.Y = 600; h.HealIn = 9; h.ThinkIn = 9; h.Foe = null; h.FearFor = 0; friend.StunnedUntil = w.Time + 1; friend.Hp = friend.MaxHp * .2f; foreach (var p in w.Patches) widths.Add(p.Radius); });
    Assert.Equal(new[] { width }, widths);
  }

  // ---------- Grovekeepers ----------

  [Fact]
  public void APackRunsAsOne()
  {
    var (w, h) = Start("Packcaller", "Great Alpha", "Bodyguard");
    var foe = w.Place("bone", 700, 600);
    var closer = w.Place("bone", 620, 620);
    var wolf = w.Summon(h, "direwolf", 610, 610);
    wolf.Foe = closer; h.Foe = foe; h.ThinkIn = 9;
    float calm = w.Might1(wolf);
    h.Form = BeastForm.Bear;
    Close(calm * 1.3f, w.Might1(wolf));
    w.Put(h, EffectKind.Fury, .5f, 9, h);
    Close(calm * 1.3f * 1.5f, w.Might1(wolf));
    h.Form = BeastForm.None;
    float health = wolf.Hp;
    w.Hurts(closer, h, 10);
    Assert.True(wolf.Hp < health);
    Close(health - wolf.Hp, Lost(h));
    w.Wait(.04f);
    Assert.Same(foe, wolf.Foe);
    var alpha = w.Summon(h, "alpha", 600, 610);
    wolf.Hp = 1;
    w.Slay(alpha, "rat", 610, 600);
    Close(1 + wolf.MaxHp * .1f, wolf.Hp);
  }

  [Fact]
  public void AWildshapersChangesAreAttacks()
  {
    var (w, h) = Start("Wildshaper", "Scent of Blood");
    var foe = w.Place("bone", 690, 600);
    foe.StunnedUntil = 1e9f;
    h.Foe = foe; h.ThinkIn = 9;
    w.Wait(.04f);
    Assert.Equal(BeastForm.Panther, h.Form);
    Assert.True(h.Distance(foe) < 30 && Lost(foe) > 0);
    h.Hp = h.MaxHp * .5f;
    w.Slay(h, "rat", 700, 610);
    Close(.6f, h.HpShare);
    h.Hp = h.MaxHp * .5f; h.FormIn = 0; h.Foe = foe;
    var other = w.Place("bone", h.X, 670);
    w.Wait(.04f, () => { h.FearFor = 0; h.Retreating = false; });
    Assert.Equal(BeastForm.Bear, h.Form);
    Assert.Same(h, other.Foe);
    Assert.True(other.Distance(h) < 35);
  }

  [Fact]
  public void SavageRoarWeakensMonstersAroundABeastAndDoesNotPullThem()
  {
    var (w, h) = Start("Wildshaper", "Savage Roar");
    var friend = w.Raise("Bulwark", 700, 600);
    Monster near = w.Place("bone", 620, 600), beside = w.Place("bone", 690, 600), far = w.Place("bone", 900, 600);
    h.Foe = near; beside.Foe = friend;
    float before = w.Might1(beside);
    w.Auras();
    Assert.Equal(before, w.Might1(beside));
    h.Form = BeastForm.Panther;
    w.Auras();
    Close(before * .88f, w.Might1(beside));
    Assert.Same(friend, beside.Foe);
    Assert.Equal(0, far.Feels(EffectKind.Wither, w.Time));
  }

  [Fact]
  public void InkCloudWeakensAndSlowsMonstersAndTheDeepcallerStays()
  {
    var (w, h) = Start("Leviathan Spawn");
    Monster near = w.Place("bone", 620, 600), far = w.Place("bone", 900, 600);
    h.Foe = near;
    float before = w.Might1(near);
    w.Uses(h, "Ink Cloud");
    Close(before * .75f, w.Might1(near));
    Close(.25f, near.Feels(EffectKind.Chill, w.Time));
    Assert.Equal(0, far.Feels(EffectKind.Wither, w.Time));
    Assert.True(h.X == 600 && h.Y == 600);
  }

  [Fact]
  public void AWildshaperEscapesAsAStag()
  {
    var (w, h) = Start("Wildshaper", "Third Skin");
    var foe = w.Place("bone", 640, 600);
    h.Hp = h.MaxHp * .2f;
    w.Wait(.04f);
    Assert.Equal(BeastForm.Stag, h.Form);
    w.Wait(5);
    Assert.True(h.Distance(foe) > 100 && h.HpShare > .35f);
    w.Wait(3);
    Assert.NotEqual(BeastForm.Stag, h.Form);
  }

  // ---------- Gravebinders ----------

  [Fact]
  public void SkeletonsEarnPromotionsAndTheDeathKnightComesBack()
  {
    var (w, h) = Start("Bonecaller", "Bone Armor", "Death Knight Vow");
    var skeleton = w.Summon(h, "skel", 620, 600);
    for (int i = 0; i < 3; i++) { Assert.Equal("skel", skeleton.Type.Key); w.Slay(skeleton, "rat", 625, 600); }
    Assert.Contains(skeleton.Type.Key, new[] { "skelarch", "boneknight" });
    var knight = w.Summon(h, "boneknight", 610, 600);
    h.ThinkIn = 99;
    w.Wait(.04f);
    var death = w.Pets.Single(p => p.Type.Key == "deathknight");
    var foe = w.Place("bone", 640, 600);
    foe.Foe = h; death.Foe = foe; death.ThinkIn = 9;
    w.Wait(.04f);
    Assert.Same(death, foe.Foe);
    w.Hurts(foe, death, 1e6f);
    Close(h.MaxHp * .06f, Assert.Single(h.Wards).Left);
    w.Monsters.Clear();
    w.Wait(14.8f);
    Assert.DoesNotContain(w.Pets, p => p.Type.Key == "deathknight");
    w.Wait(.4f);
    Assert.Contains(w.Pets, p => p.Type.Key == "deathknight");
  }

  [Fact]
  public void ThePlagueSpreadsByItselfFromCorpsesAndIntoLairs()
  {
    var (w, h) = Start("Plaguebringer", "Contagion", "Carrier", "Festering Wounds");
    h.StunnedUntil = 1e9f;
    var sick = w.Place("bone", 900, 600);
    var well = w.Place("bone", 930, 600);
    sick.StunnedUntil = well.StunnedUntil = 1e9f;
    w.Wait(40, () => w.Put(sick, EffectKind.Rot, 5, 5, h));
    Assert.True(Lost(well) > 0);
    sick.Hp = 1;
    w.Wait(1);
    well.Dead = true;
    var passer = w.Place("bone", 900, 610);
    passer.StunnedUntil = 1e9f;
    w.Wait(1.1f);
    Assert.Equal(5, passer.Feels(EffectKind.Rot, w.Time));
    foreach (var kind in new[] { EffectKind.Wither, EffectKind.Chill }) w.Put(passer, kind, .2f, 9, h);
    float before = Lost(passer);
    w.Wait(1.1f);
    Assert.True(Lost(passer) > before + World.AttackOf(h) * .4f);
    var lair = w.Den("den", 1500, 600);
    var home = w.Place("bone", 1500, 610, lair);
    w.Put(home, EffectKind.Rot, 5, 9, h);
    w.Wait(8, () => home.Foe = null);
    Close(lair.MaxHp * .05f, Lost(lair));
  }

  // ---------- Voidseers ----------

  [Fact]
  public void MadnessSpreadsFromAnOuterHeraldsVictims()
  {
    var (w, h) = Start("Outer Herald", "Glimpse Beyond", "Feeding Rift", "Broken Loyalty");
    var mad = w.Place("bone", 700, 600);
    var other = w.Place("bone", 715, 600);
    float usual = Bite();
    w.Maddens(mad, 1e6f, h);
    Close(usual * 1.4f, Bite());
    for (int i = 0; i < 60 && other.MadUntil <= w.Time; i++) Bite();
    Assert.True(other.MadUntil > w.Time);
    var chief = w.Place("chief", 900, 600);
    var follower = w.Place("cutter", 940, 600);
    w.Maddens(chief, 4, h);
    Assert.True(chief.MadUntil > w.Time && follower.MadUntil > w.Time);
    var prey = w.Place("bone", 710, 610);
    var near = w.Place("bone", 750, 610);
    prey.Hp = 1;
    w.Hurts(mad, prey, 100);
    Assert.True(near.X < 730 && Lost(near) > 0);

    float Bite() { float was = Lost(other); w.Hurts(mad, other, 10); return Lost(other) - was; }
  }

  [Fact]
  public void ATurncoatGuardsTheMostHurtHero()
  {
    var (w, h) = Start("Mindwarden", "Two Puppets");
    var friend = w.Stand("hex", 660, 600);
    friend.Hp = friend.MaxHp * .6f;
    var traitor = w.Place("bone", 700, 600);
    var foe = w.Place("bone", 690, 620);
    foe.Foe = friend; h.Foe = traitor;
    w.Turns(h, traitor);
    Assert.True(traitor.Turncoat);
    Assert.Null(h.Foe);
    w.Turns(h, w.Place("bone", 900, 600));
    w.Turns(h, w.Place("bone", 900, 650));
    Assert.Equal(2, w.Monsters.Count(m => m.Turncoat));
    w.Wait(1, () => { w.Hold(h, 600, 600); friend.StunnedUntil = w.Time + 1; friend.Hp = friend.MaxHp * .6f; foe.Foe = friend; });
    Assert.Same(foe, traitor.Foe);
    Assert.True(Lost(foe) > 0);
    w.Wait(7.1f, () => { w.Hold(h, 600, 600); w.Hold(friend, 660, 600); });
    Assert.False(traitor.Turncoat);
    Assert.True(traitor.StunnedUntil > w.Time);
  }

  [Fact]
  public void AMindwardenSteadiesAndSharesStuns()
  {
    var (w, h) = Start("Mindwarden", "Calm Mind", "Mind Link");
    var friend = w.Stand("sword", 650, 600);
    var foe = w.Place("bone", 670, 600);
    friend.FearFor = 5; friend.ThinkIn = 9;
    w.Wait(.04f);
    Assert.True(friend.FearFor <= 0);
    w.Stuns(friend, 2, foe);
    Close(1, friend.StunnedUntil - w.Time);
    Close(1, foe.StunnedUntil - w.Time);
  }

  // ---------- the Player ----------

  /// <summary>A Player and a crowd around it that stands still.</summary>
  static (World, Hero, List<Monster>) OnStage(string subclass, int crowd, params string[] skills)
  {
    var (w, h) = Start(subclass, skills);
    var monsters = new List<Monster>();
    for (int i = 0; i < crowd; i++) monsters.Add(w.Place("bone", 600 + 50 * MathF.Cos(i * .7f), 600 + 50 * MathF.Sin(i * .7f)));
    foreach (var m in monsters) m.StunnedUntil = 1e9f;
    return (w, h, monsters);
  }

  [Theory]
  [InlineData("Tragedian", 4, 4, .6f)] [InlineData("Cassilda's Voice", 6, 5, .35f)]
  public void TheSecondActRepeatsTheDamage(string subclass, int seats, float lasts, float share)
  {
    var (w, h, crowd) = OnStage(subclass, 8);
    var friend = w.Stand("sword", 900, 900);
    w.Begins(h);
    Assert.Equal(seats, h.Show.Seats.Count);
    var watching = crowd.Where(m => m.Seat != null).ToList();
    Assert.All(watching, m => Assert.Equal(1, m.Feels(EffectKind.Rapt, w.Time)));
    w.Hurts(friend, watching[0], 200);
    float once = Lost(watching[0]);
    w.Wait(lasts - .2f, () => { friend.StunnedUntil = w.Time + 1; });
    Assert.NotNull(h.Show);
    Close(once, Lost(watching[0]));
    w.Wait(.4f);
    Assert.Null(h.Show);
    Close(once * (1 + share), Lost(watching[0]));
    Assert.All(crowd, m => Assert.True(m.Seat == null && m.Feels(EffectKind.Rapt, w.Time) <= 0));
    var again = w.Raise("Tragedian", 600, 600);
    w.Begins(again);
    Assert.DoesNotContain(again.Show.Seats, s => watching.Contains(s.Monster)); // they have seen it
  }

  [Fact]
  public void AnAudienceIsSlowButNotHeld()
  {
    var w = World.Empty();
    var watching = w.Place("bone", 600, 600);
    var free = w.Place("bone", 600, 900);
    foreach (var m in new[] { watching, free }) { m.Goal = new Point(900, m.Y); m.Cooldown = 10; }
    w.Put(watching, EffectKind.Rapt, 1, 9, null);
    w.Wait(1, () => { foreach (var m in new[] { watching, free }) m.ThinkIn = 9; });
    Close((free.X - 600) * .3f, watching.X - 600, .03f);
    Close(9, free.Cooldown, .02f);
    Close(9.5f, watching.Cooldown, .02f);
  }

  [Fact]
  public void AStunEndsTheShowWithoutASecondAct()
  {
    var (w, h, crowd) = OnStage("Cassilda's Voice", 3);
    w.Begins(h);
    w.Hurts(h, crowd[0], 100);
    float before = Lost(crowd[0]);
    w.Stuns(h, 1, crowd[0]);
    w.Wait(6, () => { h.StunnedUntil = w.Time + 1; });
    Assert.Equal(before, Lost(crowd[0]));
    Assert.Null(h.Show);
    Assert.True(h.SongUntil <= w.Time);
  }

  [Fact]
  public void ThePlayerWaitsForACrowdAndFriends()
  {
    var (w, h, crowd) = OnStage("Cassilda's Voice", 4);
    h.X = 720;
    var friends = new[] { w.Stand("sword", 640, 600), w.Stand("stone", 560, 600) };
    foreach (var f in friends) f.Foe = crowd[0];
    h.Foe = crowd[0];
    w.Wait(1, () => { foreach (var o in friends.Append(h)) { o.ThinkIn = 9; o.Foe = crowd[0]; } });
    Assert.NotNull(h.Show);
    Assert.True(h.Show.Seats.Count >= 3);
    (w, h, crowd) = OnStage("Cassilda's Voice", 4);
    w.Wait(10, () => { h.ThinkIn = 9; h.Foe = crowd[0]; h.FearFor = 0; h.Hp = h.MaxHp; });
    Assert.Null(h.Show); // alone it only shoots
    Assert.True(Lost(crowd[0]) > 0);
  }

  [Fact]
  public void TheSongHealsSteadiesAndKeepsAlive()
  {
    var (w, h, crowd) = OnStage("Cassilda's Voice", 3, "Strange Moons", "Black Stars", "Unsung", "Lost Carcosa", "The Hyades Shall Sing");
    var friend = w.Stand("sword", 660, 600);
    friend.Hp = friend.MaxHp * .4f;
    w.Begins(h);
    Assert.Equal(.25f, crowd[0].Feels(EffectKind.Blind, w.Time));
    w.Wait(1, () => { friend.ThinkIn = 9; friend.Foe = null; friend.HealIn = 9; });
    Close(.42f, friend.HpShare, .02f);
    w.Stuns(friend, 3, crowd[0]);
    Assert.True(friend.StunnedUntil <= w.Time);
    float before = friend.Hp;
    w.Hurts(friend, crowd[0], 100);
    Close(before + Lost(crowd[0]) * .1f, friend.Hp);
    w.Hurts(crowd[0], friend, 1e6f);
    Assert.Equal((false, 1f), (friend.Dead, friend.Hp));
    w.Hurts(crowd[0], friend, 1e6f);
    Assert.False(friend.Dead);
    w.Wait(4.3f, () => { friend.StunnedUntil = w.Time + 1; });
    Assert.Null(h.Show);
    before = friend.Hp = friend.MaxHp * .5f; // it may have reached a new level, which heals it
    w.Wait(1, () => { friend.StunnedUntil = w.Time + 1; h.ThinkIn = 9; h.Foe = null; });
    Assert.True(friend.Hp > before); // it lingers
  }

  [Fact]
  public void SkillsOfTheSecondAct()
  {
    var (w, h, crowd) = OnStage("Tragedian", 4, "Stage Blood", "Tragic Flaw", "Curtain Call", "Foreshadowing", "The Unwritten Act", "The King Takes the Stage");
    crowd[3].Threat = 99;
    w.Hurts(h, crowd[2], 100);
    float early = Lost(crowd[2]);
    w.Begins(h);
    w.Hurts(h, crowd[2], 100);
    w.Hurts(h, crowd[3], 100);
    foreach (var m in crowd.Take(2)) { w.Hurts(h, m, 100); m.Hp = 1; }
    w.Wait(4.1f, () => { h.ThinkIn = 9; });
    Assert.True(crowd[0].Dead && crowd[1].Dead);
    float two = early * 2, lead = early;
    Close(two + two * .6f * 1.5f, Lost(crowd[2]), .02f);
    Close(lead + lead * .9f * 1.5f, Lost(crowd[3]), .02f);
    Assert.True(crowd[2].Feels(EffectKind.Rot, w.Time) > 0);
    Close(16 - 4.1f - 4, h.Timers["The Two Acts"] - w.Time, .02f);
  }

  [Fact]
  public void TheChorusHitsThoseWhoOnlyStoodNearby()
  {
    var (w, h, crowd) = OnStage("Tragedian", 6, "Chorus");
    w.Begins(h);
    var late = w.Place("bone", crowd[0].X, crowd[0].Y);
    late.StunnedUntil = 1e9f;
    w.Hurts(h, crowd.First(m => m.Seat != null), 200);
    var struck = crowd.First(m => m.Seat != null);
    float once = Lost(struck);
    struck.X = late.X; struck.Y = late.Y;
    w.Wait(4.1f, () => { h.ThinkIn = 9; h.Foe = null; });
    Close(once * .6f * .25f, Lost(late), .02f);
  }

  [Fact]
  public void StandingRoomSeatsTwoMore()
  {
    var (w, h, _) = OnStage("Tragedian", 8, "Standing Room");
    w.Begins(h);
    Assert.Equal(6, h.Show.Seats.Count);
  }

  [Fact]
  public void APropDaggerHurtsMoreAfterThePlay()
  {
    var (w, h, crowd) = OnStage("Tragedian", 4);
    var fresh = w.Place("bone", 660, 600);
    fresh.StunnedUntil = 1e9f;
    w.Begins(h);
    var saw = crowd[0];
    h.Foe = saw;
    Assert.True(w.Uses(h, "Prop Dagger"));
    h.Foe = fresh;
    Assert.True(w.Uses(h, "Prop Dagger"));
    Close(1.5f, Lost(saw) / Lost(fresh), .02f);
  }

  [Theory]
  [InlineData(false)] [InlineData(true)]
  public void CloudWavesCarryTheSongFurther(bool learned)
  {
    var (w, h, _) = OnStage("Cassilda's Voice", 3, learned ? new[] { "Cloud Waves" } : new string[0]);
    var friend = w.Stand("sword", 770, 600);
    friend.Hp = friend.MaxHp * .4f;
    var house = w.Buildings.First();
    (house.X, house.Y, house.Hp) = (600, 720, house.MaxHp * .5f);
    w.Begins(h);
    w.Wait(1, () => { friend.ThinkIn = 9; friend.Foe = null; friend.HealIn = 9; });
    Assert.Equal(learned, friend.HpShare > .415f);
    Assert.Equal(learned, house.Hp > house.MaxHp * .505f);
  }

  [Fact]
  public void ACuedMonsterAndAFallenCurtainFillTheNextAudience()
  {
    var (w, h, crowd) = OnStage("Tragedian", 5);
    var far = w.Place("bone", 750, 600);
    far.StunnedUntil = 1e9f;
    h.Foe = crowd[0];
    w.Seen(h, 750, 600);
    Assert.True(w.Uses(h, "Cue"));
    Close(70, far.Distance(h));
    Assert.True(w.Uses(h, "Bring Down the Curtain"));
    w.Begins(h);
    Assert.Equal(6, h.Show.Seats.Count); // past the limit of four
  }

  [Fact]
  public void NobodyMindsAnInnocentPlayer()
  {
    var (w, h) = Start("Tragedian", "Innocent Opening", "Prologue");
    var foe = w.Place("bone", 640, 600);
    w.Wait(2, () => { h.ThinkIn = 9; h.Foe = null; });
    Assert.Null(foe.Foe);
    w.Lands(h, foe);
    Assert.Equal(.2f, foe.Feels(EffectKind.Chill, w.Time));
    w.Strikes(h, foe);
    w.Wait(2, () => { h.ThinkIn = 9; h.Foe = foe; h.StunnedUntil = w.Time + 1; });
    Assert.Same(h, foe.Foe);
  }

  [Fact]
  public void WhatAPlayerDoesBetweenShows()
  {
    var (w, h) = Start("Cassilda's Voice", "My Voice Is Dead");
    var friend = w.Stand("sword", 650, 600);
    var other = w.Stand("sword", 550, 600);
    var foe = w.Place("bone", 640, 600);
    friend.Skills.Add(new LearnedSkill { Skill = GameData.SubclassSkills["Blademaster"][0][0], Cooldown = 5 });
    friend.Foe = foe;
    Assert.True(w.Uses(h, "Prompter"));
    Assert.Equal(2, friend.Skills[0].Cooldown);
    friend.Hp = friend.MaxHp * .2f;
    w.Put(friend, EffectKind.Chill, .5f, 9, foe);
    Assert.True(w.Uses(h, "Camilla's Answer"));
    Close(.35f, friend.HpShare);
    Assert.Equal(0, friend.Feels(EffectKind.Chill, w.Time));
    Assert.False(w.Uses(h, "Last Verse"));
    other.Hp = other.MaxHp * .2f;
    Assert.True(w.Uses(h, "Last Verse"));
    Close(.45f, other.HpShare);
    Assert.True(w.Uses(h, "Trapdoor"));
    Assert.True(h.Distance(foe) > 110);
    h.Hp = h.MaxHp * .31f;
    w.Hurts(foe, h, h.MaxHp * .05f);
    Assert.Equal(h.Distance(foe) < 126 ? .5f : 0, foe.Feels(EffectKind.Chill, w.Time));
    Assert.True(foe.StunnedUntil <= w.Time);
  }

  // ---------- the Fallen Star ----------

  [Fact]
  public void AFallenStarGoesForTheHealerThenTheArchers()
  {
    var w = World.Empty();
    var h = w.Raise("Meteor Knight", 600, 600);
    var friend = w.Stand("sword", 680, 600);
    var front = w.Place("cutter", 700, 600);
    var archer = w.Place("slinger", 760, 600);
    var healer = w.Place("hexer", 800, 600);
    foreach (var m in w.Monsters) { m.StunnedUntil = 1e9f; m.Foe = friend; }
    w.Seen(h, 700, 600);
    h.Foe = front; h.ThinkIn = 9;
    w.Wait(.04f, () => friend.StunnedUntil = 1e9f);
    Assert.Same(healer, h.Flight.To);
    w.Hurts(front, h, 100);
    Assert.Equal(0, Lost(h)); // nothing reaches it up there
    w.Wait(.6f, () => h.ThinkIn = 9);
    Assert.Null(h.Flight);
    Assert.True(h.Distance(healer) < 25 && Lost(healer) > 0 && Lost(front) == 0);
    Assert.Equal(h.Foe, healer);
    Assert.True(h.ShineUntil > w.Time + 4);
    w.Monsters.Remove(healer);
    healer.Dead = true;
    h.Timers.Clear(); h.X = 600; h.Foe = front;
    w.Wait(.04f, () => h.ThinkIn = 9);
    Assert.Same(archer, h.Flight.To);
  }

  [Fact]
  public void TheShineProtectsAndBurnsBack()
  {
    var (w, h) = Start("Evening Guard", "Still Burning", "Dying Light");
    var foe = w.Place("bone", 620, 600);
    float dim = Hurt();
    w.Shines(h, 1);
    float hurt = Hurt();
    Close(dim * .6f, hurt);
    Close(hurt * .2f, Lost(foe));
    foe.StunnedUntil = 1e9f;
    w.Wait(1.1f, () => { h.ThinkIn = 9; h.Foe = null; });
    Assert.Equal(.4f, foe.Feels(EffectKind.Chill, w.Time));

    float Hurt() { h.Hp = h.MaxHp; w.Hurts(foe, h, 20); return Lost(h); }
  }

  [Fact]
  public void AMeteorKnightStokesItsLanding()
  {
    var (w, h) = Start("Meteor Knight", "Dazzle", "Crater", "Ember Trail", "Blaze of Glory", "Feed the Fire", "Long Fall");
    var foe = w.Place("bone", 830, 600);
    var way = w.Place("bone", 700, 600);
    var wide = w.Place("bone", 830, 680);
    foreach (var m in w.Monsters) m.StunnedUntil = 1e9f;
    w.Shines(h, 3);
    for (int i = 0; i < 12; i++) w.Lands(h, foe);
    Close(1, h.LandingBonus);
    float until = h.ShineUntil;
    w.Slay(h, "rat", 610, 600);
    Close(until + 1.5f, h.ShineUntil);
    w.Leaps(h, foe);
    foe.StunnedUntil = wide.StunnedUntil = 0;
    w.Wait(.8f, () => { h.ThinkIn = 9; h.Foe = null; });
    Assert.Equal(0, h.LandingBonus);
    Assert.True(Lost(foe) > World.AttackOf(h) * 2.5f);
    Assert.True(Lost(way) > 0 && way.Feels(EffectKind.Rot, w.Time) > 0);
    Assert.True(Lost(wide) > 0 && wide.StunnedUntil <= w.Time);
    Assert.Equal(.4f, wide.Feels(EffectKind.Chill, w.Time));
    Assert.Equal(.25f, foe.Feels(EffectKind.Blind, w.Time));
    Assert.True(foe.StunnedUntil > w.Time + 1.2f);
    Assert.Contains(w.Patches, p => p.Kind == PatchKind.Crater);
  }

  [Fact]
  public void MoreOfTheMeteorKnight()
  {
    var (w, h) = Start("Meteor Knight", "White Heat", "Second Fall");
    var foe = w.Place("knight", 615, 600);
    foe.StunnedUntil = 1e9f;
    float dim = Average();
    w.Shines(h, 99);
    Close((1 - foe.Type.Armor / 2) / (1 - foe.Type.Armor), Average() / dim, .06f);
    var prey = w.Place("bone", 700, 600);
    prey.Hp = 1;
    w.Leaps(h, prey);
    w.Wait(.6f, () => { h.ThinkIn = 9; h.Foe = null; });
    Assert.True(prey.Dead);
    Assert.True(h.Timers["Falling Star"] <= w.Time && h.Timers["Second Fall"] > w.Time);
    h.X = 600; h.Foe = foe;
    h.LandingBonus = 0;
    Assert.True(w.Uses(h, "Shock Wave"));
    Close(.3f, h.LandingBonus);
    var archer = w.Place("bonearcher", 700, 600);
    Assert.True(w.Uses(h, "Star Shard"));
    Assert.True(archer.Feels(EffectKind.Silence, w.Time) > 0);
    Assert.False(w.Uses(h, "Supernova"));
    h.ShineUntil = w.Time + .5f;
    float before = Lost(foe);
    Assert.True(w.Uses(h, "Supernova"));
    Assert.True(Lost(foe) > before && h.ShineUntil <= w.Time);
    Assert.True(w.Uses(h, "Burn Bright"));
    Close(.9f, h.HpShare);

    float Average() { float was = Lost(foe); for (int i = 0; i < 100; i++) { w.Strikes(h, foe); h.Xp = 0; } return (Lost(foe) - was) / 100; }
  }

  [Fact]
  public void AnEveningGuardLooksAfterTheOthers()
  {
    var (w, h) = Start("Evening Guard", "Lantern", "Gentle Landing", "Come to My Light", "Last Star Standing", "Nightfall");
    var friend = w.Stand("hex", 750, 600);
    var foe = w.Place("bone", 770, 600);
    foe.Foe = friend; h.Foe = foe; h.ThinkIn = 9;
    friend.Hp = friend.MaxHp * .2f;
    w.Seen(h, 770, 600);
    w.Wait(.04f, () => friend.StunnedUntil = 1e9f);
    Assert.Same(friend, h.Flight.To);
    w.Wait(.6f, () => { h.ThinkIn = 9; friend.Hp = friend.MaxHp * .2f; });
    Assert.Same(h, foe.Foe);
    Close(friend.MaxHp * .1f, Assert.Single(friend.Wards).Left);
    Assert.True(Lost(foe) > 0 && h.ShineUntil > w.Time + 7);
    friend.Wards.Clear();
    friend.Hp = friend.MaxHp;
    w.Hurts(foe, friend, 10);
    float lit = Lost(friend);
    h.ShineUntil = 0; friend.Hp = friend.MaxHp;
    w.Hurts(foe, friend, 10);
    Close(Lost(friend) * .9f, lit);
    h.Wards.Clear();
    w.Hurts(foe, h, 1e6f);
    Assert.Equal((false, 1f), (h.Dead, h.Hp));
    Assert.True(h.ShineUntil > w.Time + 5);
    foe.Foe = friend; h.Foe = foe;
    Assert.True(w.Uses(h, "Evening Bell"));
    Assert.Same(h, foe.Foe);
    Assert.True(w.Uses(h, "North Star"));
    friend.Hp = friend.MaxHp; h.ShineUntil = 0;
    w.Hurts(foe, friend, 10);
    Close(lit / .9f * .8f, Lost(friend));
  }

  [Fact]
  public void AFallenStarRisesAgain()
  {
    var (w, h) = Start("Meteor Knight", "Rise Again");
    var friend = w.Stand("sword", 780, 600);
    var foe = w.Place("bone", 620, 600);
    foe.StunnedUntil = friend.StunnedUntil = 1e9f;
    h.Foe = foe; h.ThinkIn = 9;
    h.Timers = new Dictionary<string, float> { ["Falling Star"] = 1e9f };
    w.Shines(h, .1f);
    w.Wait(.2f, () => h.ThinkIn = 9);
    Assert.Same(friend, h.Flight.To);
    w.Wait(.6f, () => h.ThinkIn = 9);
    Assert.True(h.Distance(friend) < 60);
    Assert.False(h.ShineUntil > w.Time); // only a way back
  }

  // ---------- saves ----------

  [Fact]
  public void EverythingRemovedHasAPlaceToGo()
  {
    Assert.Equal(4, GameData.Moved.Count(m => m.Key.Contains("/Subclasses/")));
    foreach (var to in GameData.Moved.Values)
    {
      var at = to.Split('/');
      if (at[0] == "Heroes") Assert.Contains(GameData.Heroes[at[1]].Subclasses, s => s.Name == at[3]);
      else Assert.Contains((at[0] == "Skills" ? GameData.Skills : GameData.SubclassSkills)[at[1]][int.Parse(at[2])], s => s.Name == at[3]);
    }
  }

  [Fact]
  public void AShowAndAFlightSurviveASave()
  {
    var (w, h, crowd) = OnStage("Cassilda's Voice", 4);
    var star = w.Raise("Meteor Knight", 900, 600);
    w.Begins(h);
    w.Hurts(star, crowd[0], 100);
    w.Leaps(star, crowd[1]);
    var to = new MemoryStream();
    SaveGame.Write(w, to);
    to.Position = 0;
    var copy = SaveGame.Read(to);
    foreach (var x in new[] { w, copy }) x.Wait(8);
    string Standing(World x) => string.Join(";", x.Heroes.Select(o => (o.Id, o.X, o.Y, o.Hp, o.ShineUntil, o.Show != null)).Concat(x.Monsters.Select(m => (m.Id, m.X, m.Y, m.Hp, 0f, m.Seat != null))));
    Assert.Equal(Standing(w), Standing(copy));
  }
}

namespace Hollowmere.Sim
{
  public sealed partial class World
  {
    static readonly List<Skill> allSkills = GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(pools => pools).SelectMany(pool => pool).ToList();

    /// <summary>A hero who already belongs to a subclass and knows only these skills.</summary>
    public Hero Raise(string subclass, float x, float y, params string[] skills)
    {
      var c = GameData.Heroes.Values.First(o => o.Subclasses.Any(s => s.Name == subclass));
      var h = Stand(c.Key, x, y);
      h.Subclass = c.Subclasses.First(s => s.Name == subclass);
      foreach (var name in skills) h.Skills.Add(new LearnedSkill { Skill = allSkills.First(s => s.Name == name), Cooldown = 99 });
      h.HealIn = 99; h.MutateIn = 1e9f;
      Renew(h);
      return h;
    }

    public void Renew(Hero h) { Refresh(h); h.Hp = h.MaxHp; }

    /// <summary>Someone kills a fresh weak monster.</summary>
    public void Slay(Unit by, string key, float x, float y) { var m = Place(key, x, y); m.Hp = 1; Hit(m, 1000, by); }

    public void Lands(Hero h, Entity foe) => Landed(h, foe);
    public void Radiates(Hero h) => Shine(h);
    public void Begins(Hero h) => Begin(h);
    public void Shines(Hero h, float seconds) => Blaze(h, seconds);
    public void Leaps(Hero h, Unit to) => Leap(h, to, true);
    public void Turns(Hero h, Monster m) => Turn(h, m);
    public void Maddens(Monster m, float seconds, Hero by) => Madden(m, seconds, by);
    public void Stuns(Unit u, float seconds, Entity source) => Stun(u, seconds, source);
    public void Heals(Hero by, Hero h, float amount) => Mend(h, amount, by);
    public void Mutates(Hero by, Hero h) => Mutate(by, h);
    public bool Lends(Hero by, Hero h, float seconds) => Lend(by, h, seconds);
    public void Seen(Hero h, float x, float y) => h.Kingdom.Reveal(x, y, 9, Time);
    public float Might1(Unit u) => DamageOf(u);
    public float Blow1(Unit u) => Blow(u);
    public void Auras() { aurasIn = 0; UpdateAuras(); }
    public void Ground() { groundIn = 0; UpdateGround(); }
    public void Slams(Hero h) => Slam(h);
    public void Shells(Hero h) => Shelter(h, Shell, h.MaxHp, h.MaxHp, 8, h);
    public void Bursts(Hero h, Monster m) => BurstHexes(h, m);
    public void Pools(Hero h, bool high) => FillPool(h, high);
    public void HealsAround(Hero h) => HealAround(h);
    public void Changes(Hero h) => ChangeStrikes(h);
    /// <summary>Lets time pass without anything happening until this Tidecaller's tide is high or low.</summary>
    public void Tide(Hero h, bool high) { while (HighTide(h) != high) Time += 1; }
  }
}
