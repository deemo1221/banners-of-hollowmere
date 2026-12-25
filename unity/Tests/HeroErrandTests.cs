using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Hurt heroes drink on the run, and heroes who can afford better gear go and get it.</summary>
public class HeroErrandTests
{
  // ---------- tonics ----------

  /// <summary>Puts a hurt hero with one tonic beside a monster that cannot act, and tells whether it drank within a second.</summary>
  static bool Drinks(World w, Hero hero, Monster foe, string tonic, bool scared, bool chased = true)
  {
    hero.X = 600; hero.Y = 600; hero.Hp = hero.MaxHp * .15f;
    hero.Retreating = hero.Inside = false; hero.ItemIn = 0; hero.ThinkIn = 9;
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
}
