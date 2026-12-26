using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Hurt heroes drink and use their escape skills on the run, and heroes who can afford better gear go and get it.</summary>
public class HeroErrandTests
{
  // ---------- tonics ----------

  /// <summary>Puts a hurt hero with one tonic beside a monster that cannot act, and tells whether it drank within a second.</summary>
  static bool Drinks(World w, Hero hero, Monster foe, string tonic, bool scared, bool chased = true)
  {
    hero.X = 600; hero.Y = 600; hero.Hp = hero.MaxHp * .15f;
    hero.Retreating = hero.RunsHome = hero.Inside = false; hero.ItemIn = 0; hero.ThinkIn = 9;
    hero.FearFor = scared ? 3 : 0; hero.FearX = 560; hero.FearY = 600;
    hero.Pack.Clear(); hero.Pack[tonic] = 1;
    w.Wait(1, () => { w.Monsters.RemoveAll(m => m != foe); foe.X = chased ? hero.X - 20 : 3000; foe.Y = hero.Y; foe.Foe = chased ? hero : null; foe.StunnedUntil = w.Time + 1; });
    return hero.Pack[tonic] == 0;
  }

  [Theory]
  [InlineData("tonic", false)] [InlineData("tonic", true)] [InlineData("gtonic", false)]
  public void HurtHeroesOnTheRunUsuallyDrinkButNowAndThenForget(string tonic, bool scared)
  {
    var w = World.Empty();
    var hero = w.Stand("path", 600, 600);
    var foe = w.Place("bone", 580, 600);
    int drank = Enumerable.Range(0, 400).Count(_ => Drinks(w, hero, foe, tonic, scared));
    Assert.InRange(drank, 330, 385);
  }

  [Fact]
  public void AHeroNobodyIsAfterKeepsItsTonic()
  {
    var w = World.Empty();
    var hero = w.Stand("path", 600, 600);
    var foe = w.Place("bone", 580, 600);
    for (int i = 0; i < 40; i++) Assert.False(Drinks(w, hero, foe, "tonic", false, chased: false));
  }

  /// <summary>A badly hurt hero in the middle of a fight, with a monster that is stunned and nearly dead or far too strong.</summary>
  static (World w, Hero hero, Monster foe) HurtInAFight(bool winnable, string tonic)
  {
    var w = World.Empty();
    var hero = w.Stand("sword", 1000, 600);
    var foe = w.Place("bone", 980, 600);
    foe.StunnedUntil = 1e9f;
    if (winnable) foe.Hp = 5; else foe.MaxHp = foe.Hp = 1e6f;
    foe.Foe = hero; hero.Foe = foe;
    hero.Hp = hero.MaxHp * .1f;
    hero.ThinkIn = 9; hero.Cooldown = 9;
    hero.Pack.Clear();
    if (tonic != null) hero.Pack[tonic] = 1;
    return (w, hero, foe);
  }

  [Theory]
  [InlineData("gtonic", true)] [InlineData(null, false)]
  public void AHurtHeroWhoCanWinDrinksAndFightsOnInsteadOfRunning(string tonic, bool stays)
  {
    var (w, hero, foe) = HurtInAFight(true, tonic);
    w.Wait(.1f);
    Assert.Equal(stays, hero.Foe == foe);
    Assert.Equal(!stays, hero.Retreating);
    Assert.Equal(stays, hero.HpShare > .5f);
  }

  [Theory]
  [InlineData(false)] [InlineData(true)]
  public void AHeroWhoDrinksOnTheRunKeepsRunningUntilItHasRested(bool scared)
  {
    var (w, hero, foe) = HurtInAFight(false, "gtonic");
    foe.StunnedUntil = 0; // it gives chase
    if (scared) { hero.Foe = null; hero.FearFor = 5; hero.FearX = foe.X; hero.FearY = foe.Y; }
    for (int i = 0; i < 20 && hero.Pack["gtonic"] == 1; i++) { hero.ItemIn = 0; hero.Hp = hero.MaxHp * .1f; w.Wait(.04f); } // now and then one forgets
    Assert.True(hero.HpShare > .8f && hero.RunsHome);
    foe.StunnedUntil = 1e9f;
    hero.Home.X = hero.X + 600; hero.Home.Y = hero.Y;
    for (int i = 0; i < 3000 && hero.RunsHome; i++)
    {
      Assert.Null(hero.Foe);
      w.Wait(.04f);
    }
    Assert.False(hero.RunsHome || hero.Retreating);
    Assert.True(hero.Distance(hero.Home) < hero.Home.Radius + 20, "it stopped running before it got home");
  }

  /// <summary>A Sellsword facing a foe that would beat it by this factor: at 1.3, only 30% more strength wins the fight.</summary>
  static (World w, Hero hero, Monster foe) LosingFight(float by, float health, params string[] potions)
  {
    var (w, hero, foe) = HurtInAFight(false, null);
    hero.Hp = hero.MaxHp * health;
    hero.SizedUp = foe; hero.GutError = 1;
    foe.Hp = 1000;
    foe.MaxHp = foe.Hp = 1000 * w.OddsOf(hero) * by;
    foreach (string p in potions) hero.Pack[p] = 1;
    w.Wait(.04f);
    return (w, hero, foe);
  }
  static string Left(Hero h) => string.Join(" ", h.Pack.Where(p => p.Value > 0).Select(p => p.Key).OrderBy(k => k));

  [Theory]
  [InlineData(1.1f, .6f, "haste brew draught", "brew haste")] // the cheapest that wins is enough
  [InlineData(1.3f, .6f, "haste brew", "brew")]
  [InlineData(1.45f, .6f, "haste brew", "haste")]
  [InlineData(1.3f, .9f, "tonic haste", "haste tonic")]       // the tonic will win it, but not until it is badly hurt
  [InlineData(1.3f, .4f, "tonic haste", "haste")]
  [InlineData(3f, .4f, "tonic gtonic", "gtonic")]             // it needs both, one at a time
  [InlineData(1.8f, .6f, "haste brew", "")]                   // neither wins alone, but together they do
  [InlineData(2.2f, .6f, "tonic haste", "tonic")]
  [InlineData(3f, .6f, "tonic haste brew", "tonic")]
  [InlineData(9f, .6f, "tonic haste brew", "brew haste tonic")] // nothing helps, so it saves them
  public void AHeroDrinksTheFewestPotionsThatWinTheFight(float by, float health, string potions, string left)
  {
    var (_, hero, foe) = LosingFight(by, health, potions.Split(' '));
    Assert.Equal(left, Left(hero));
    Assert.Same(foe, hero.Foe);
  }

  [Theory]
  [InlineData(8, "tonic haste", "")] [InlineData(8, "tonic gtonic", "tonic")] [InlineData(11, "tonic gtonic", "gtonic")] [InlineData(8, "tonic", null)] [InlineData(8, "haste brew", null)]
  public void AHeroAboutToRunChecksItsWholePack(float by, string potions, string left)
  {
    bool stays = left != null;
    var (_, hero, foe) = LosingFight(by, .1f, potions.Split(' '));
    Assert.Equal(!stays, hero.Retreating);
    Assert.Equal(stays, hero.Foe == foe);
    if (stays) Assert.Equal(left, Left(hero));
  }

  /// <summary>How often a hero drinks what it should in a fight that one potion turns from a loss into a win.</summary>
  static float JudgesRight(int intelligence)
  {
    var (w, hero, foe) = LosingFight(1.25f, .6f);
    hero.Stats["int"] = intelligence;
    float hp = foe.Hp;
    int right = 0;
    for (int i = 0; i < 1000; i++)
    {
      hero.SizedUp = null; hero.ItemIn = 0; hero.HasteUntil = 0; hero.Pack["haste"] = 1;
      hero.Hp = hero.MaxHp * .6f; foe.Hp = hp; hero.Foe = foe; hero.Retreating = false; hero.FearFor = 0; hero.ThinkIn = 9;
      w.Wait(.04f);
      if (hero.Pack["haste"] == 0) right++;
    }
    return right / 1000f;
  }

  [Fact]
  public void HeroesMisjudgeTheirPotionsAndCleverOnesLessOften()
  {
    float dull = JudgesRight(8), clever = JudgesRight(18);
    Assert.InRange(clever, .5f, .9f); // nobody is always right
    Assert.InRange(dull, .05f, clever - .2f);
  }

  [Fact]
  public void AHeroDrinksItsTonicsOneByOneInALongFight()
  {
    var (w, hero, foe) = LosingFight(2.5f, .6f);
    hero.Pack["tonic"] = 2;
    foreach (int left in new[] { 1, 0 })
    {
      hero.ItemIn = 0; hero.Hp = hero.MaxHp * .6f;
      w.Wait(.1f);
      Assert.Equal(left + 1, hero.Pack["tonic"]); // not hurt enough yet
      hero.ItemIn = 0; hero.Hp = hero.MaxHp * .45f;
      if (left == 0) foe.Hp *= .5f;
      w.Wait(.1f);
      Assert.Equal(left, hero.Pack["tonic"]);
      Assert.Same(foe, hero.Foe);
    }
  }

  [Theory]
  [InlineData(.5f, true)] [InlineData(5f, false)]
  public void ABraveryDraughtOnlyStopsAFrightenedHeroWhoCouldWin(float by, bool stays)
  {
    var (w, hero, foe) = LosingFight(by, 1);
    hero.Pack["draught"] = 1;
    w.Frighten(hero, foe);
    Assert.Equal(stays, hero.FearFor <= 0 && hero.Foe == foe);
    Assert.Equal(stays ? "" : "draught", Left(hero));
  }

  // ---------- escape skills ----------

  /// <summary>A hero on the run who knows these skills, with a stunned monster at its heels.</summary>
  static (World w, Hero hero, Monster foe) OnTheRun(string subclass, bool scared, params string[] skills)
  {
    var w = World.Empty();
    var hero = w.Raise(subclass, 600, 600, skills);
    var foe = w.Place("bone", 580, 600);
    foe.StunnedUntil = 1e9f;
    foreach (var s in hero.Skills) s.Cooldown = 0;
    hero.ThinkIn = 9; hero.FearX = 560; hero.FearY = 600;
    if (scared) hero.FearFor = 3; else { hero.Hp = hero.MaxHp * .1f; hero.Retreating = true; }
    return (w, hero, foe);
  }

  [Theory]
  [InlineData("Runeward", "Blink")] [InlineData("Shadowshot", "Tumble")] [InlineData("Shadowshot", "Smoke Bomb")] [InlineData("Shadowshot", "Decoy")]
  public void HeroesOnTheRunLeapAwayFromWhoeverIsClose(string subclass, string skill)
  {
    foreach (bool scared in new[] { true, false })
    {
      var (w, hero, foe) = OnTheRun(subclass, scared, skill);
      w.Wait(.1f);
      Assert.True(hero.Distance(foe) > 110, skill + (scared ? " while fleeing" : " while hurt"));
      Assert.True(scared ? hero.FearFor > 0 : hero.Retreating);
      foe.X = hero.X - 20; foe.Y = hero.Y;
      w.Wait(.1f);
      Assert.True(hero.Distance(foe) < 50); // not again so soon
    }
  }

  [Fact]
  public void NoOtherSkillWorksOrRechargesOnTheRun()
  {
    var (w, hero, foe) = OnTheRun("Runeward", true, "Fireburst", "Blink");
    hero.Skills[0].Cooldown = 5;
    w.Wait(1);
    Assert.Equal(5, hero.Skills[0].Cooldown);
    Assert.Equal(foe.MaxHp, foe.Hp);
  }

  [Theory]
  [InlineData(true)] [InlineData(false)]
  public void AFallenStarOnTheRunLeapsToASafeFriendWithoutAFight(bool scared)
  {
    var (w, hero, foe) = OnTheRun("Evening Guard", scared);
    var beset = w.Stand("sword", 600, 720);
    var safe = w.Stand("sword", 780, 600);
    w.Place("bone", 600, 740).StunnedUntil = 1e9f;
    w.Wait(.04f, () => beset.ThinkIn = safe.ThinkIn = 9);
    Assert.Same(safe, hero.Flight.To);
    w.Wait(.6f, () => beset.ThinkIn = safe.ThinkIn = hero.ThinkIn = 9);
    Assert.True(hero.Flight == null && hero.Distance(foe) > 120);
    Assert.True(hero.ShineUntil <= w.Time && foe.Hp == foe.MaxHp);
    Assert.True(hero.Timers["Falling Star"] > w.Time + 10);
  }

  [Fact]
  public void AFallenStarOnTheRunNeverLeapsAtAnEnemy()
  {
    var (w, hero, _) = OnTheRun("Evening Guard", true);
    w.Wait(1);
    Assert.Null(hero.Flight);
    Assert.False(hero.Timers?.ContainsKey("Falling Star") ?? false);
  }

  // ---------- shopping ----------

  static (World w, Kingdom k, Building smithy) Town()
  {
    var w = World.Empty();
    var k = w.Kingdoms[0];
    var smithy = Raise(w, "smithy", 200);
    k.Researched.Add("iron");
    return (w, k, smithy);
  }

  static Building Raise(World w, string key, float right)
  {
    var type = GameData.Buildings[key];
    var keep = w.Kingdoms[0].Keep;
    var b = new Building { Id = 900000 + w.Buildings.Count, Kingdom = w.Kingdoms[0], Type = type, X = keep.X + right, Y = keep.Y, Radius = type.Radius, Done = true, MaxHp = 1000, Hp = 1000 };
    w.Buildings.Add(b);
    return b;
  }

  [Fact]
  public void BetterGearComesBeforeABounty()
  {
    var (w, k, smithy) = Town();
    var hero = w.Stand("path", smithy.X + 150, smithy.Y);
    hero.Gold = 400;
    hero.Bounty = new Bounty { Id = 1, Reward = 500, Kingdom = k, X = smithy.X + 1500, Y = smithy.Y };
    w.Bounties.Add(hero.Bounty);
    w.Wait(12);
    Assert.Equal("iron", hero.Weapon?.Key);
  }

  [Fact]
  public void PartyMembersLeaveTheirLeaderForBetterGear()
  {
    var (w, k, smithy) = Town();
    Raise(w, "guildhall", -200);
    var leader = w.Stand("path", smithy.X + 300, smithy.Y);
    var member = w.Stand("path", smithy.X + 300, smithy.Y + 20);
    member.Bonds[leader.Id] = 20; // nobody follows a leader it dislikes
    leader.Gold = 0;
    member.Gold = 400;
    var party = new Party { Id = 1, Name = "the Test Party", Leader = leader, State = PartyState.Out, Left = 200 };
    party.Members.Add(leader); party.Members.Add(member);
    leader.Party = member.Party = party;
    k.Parties.Add(party);
    w.Wait(20, () => { leader.X = smithy.X + 300; leader.Y = smithy.Y; leader.StunnedUntil = w.Time + 1; });
    Assert.Equal("iron", member.Weapon?.Key);
    Assert.Same(party, member.Party);
    Assert.True(member.Distance(leader) < 200, "it did not come back to the party");
  }

  [Fact]
  public void FarFromTownABountyComesFirst()
  {
    var (w, k, smithy) = Town();
    var hero = w.Stand("path", smithy.X + 900, smithy.Y);
    hero.Gold = 400;
    hero.Bounty = new Bounty { Id = 1, Reward = 500, Kingdom = k, X = smithy.X + 1500, Y = smithy.Y };
    w.Bounties.Add(hero.Bounty);
    w.Wait(3);
    Assert.Equal(GoalKind.Bounty, hero.Goal?.Kind);
  }

  [Fact]
  public void AFightComesBeforeShopping()
  {
    var (w, _, smithy) = Town();
    var hero = w.Stand("sword", smithy.X + 200, smithy.Y);
    hero.Gold = 400;
    var foe = w.Place("rat", hero.X + 30, hero.Y);
    foe.Raiding = true;
    w.Wait(4, () => { hero.Hp = hero.MaxHp; foe.StunnedUntil = w.Time + 1; });
    Assert.Same(foe, hero.Foe);
    Assert.Null(hero.Weapon);
  }

  [Theory]
  [InlineData(true)] [InlineData(false)]
  public void AHeroGivesUpOnAShopDestroyedOnTheWay(bool ruin)
  {
    var (w, _, smithy) = Town();
    var hero = w.Stand("path", smithy.X + 500, smithy.Y);
    hero.Gold = 400;
    w.Wait(3, w.Monsters.Clear);
    Assert.Same(smithy, hero.Goal?.About);
    if (ruin) smithy.Ruin = true; else smithy.Dead = true;
    w.Wait(.2f);
    Assert.NotSame(smithy, hero.Goal?.About);
  }

  [Fact]
  public void AHeroGoesToAnotherShopWhenTheirsIsDestroyed()
  {
    var (w, _, smithy) = Town();
    var hero = w.Stand("path", smithy.X + 450, smithy.Y);
    hero.Gold = 400;
    w.Wait(3, w.Monsters.Clear);
    Assert.Same(smithy, hero.Goal?.About);
    var other = Raise(w, "smithy", 700);
    smithy.Ruin = true;
    w.Wait(.2f, w.Monsters.Clear);
    Assert.Same(other, hero.Goal?.About);
  }

  [Fact]
  public void AHeroGivesUpOnATavernDestroyedOnTheWay()
  {
    var (w, _, _) = Town();
    var tavern = Raise(w, "tavern", -200);
    var hero = w.Stand("path", tavern.X - 500, tavern.Y);
    hero.Goal = new Goal { X = tavern.X, Y = tavern.Y + tavern.Radius, Kind = GoalKind.Tavern, About = tavern };
    hero.ThinkIn = 9;
    w.Wait(.2f);
    Assert.Same(tavern, hero.Goal?.About);
    tavern.Ruin = true;
    w.Wait(.2f);
    Assert.NotSame(tavern, hero.Goal?.About);
  }
}
