using System;
using System.Linq;
using Hollowmere.Sim;
using Xunit;
using Xunit.Abstractions;

public class WorldTests
{
  readonly ITestOutputHelper output;
  public WorldTests(ITestOutputHelper output) { this.output = output; }

  static World NewGame(string region = "vale", int seed = 1) => new World(new MatchSetup { Seed = seed, Region = region });
  static Kingdom Realm(World w) => w.Kingdoms[0];
  static void Run(World w, float seconds) { for (int i = 0; i < seconds * 30 && !w.Over; i++) { w.Tick(); w.Events.Clear(); } }
  static void Send(World w, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0, int player = 0)
  {
    w.Submit(new Command { Kind = kind, Player = player, Key = key, Target = target, X = x, Y = y, Amount = amount });
    w.Tick();
  }

  /// <summary>Places a building at the first free spot around the Keep.</summary>
  static Building Place(World w, string key)
  {
    var k = Realm(w);
    for (int ring = 130; ring < 430; ring += 15)
      for (int i = 0; i < 24; i++)
      {
        float a = i * MathF.PI / 12, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
        if (w.BuildProblem(k, key, x, y) != null) continue;
        Send(w, CommandKind.Build, key, x: x, y: y);
        return w.Buildings.Last();
      }
    return null;
  }

  static Building FinishedGuild(World w, string key = "hall")
  {
    var b = Place(w, key);
    for (int i = 0; i < 120 && !b.Done; i++) Run(w, 1);
    Assert.True(b.Done);
    return b;
  }

  [Fact]
  public void AFaithIsOfferedTheMomentTheKeepReachesTierTwoUntilOneIsChosen()
  {
    var w = NewGame();
    var k = Realm(w);
    k.Gold = 5000;
    Assert.False(k.AwaitsFaith);
    Send(w, CommandKind.UpgradeKeep);
    for (int i = 0; i < 30 * 600 && k.KeepTier < 2; i++) { Assert.False(k.AwaitsFaith); w.Tick(); w.Events.Clear(); }
    Assert.Equal(2, k.KeepTier);
    Assert.True(k.AwaitsFaith);
    Send(w, CommandKind.ChooseFaith, "earth");
    Assert.False(k.AwaitsFaith);
    Assert.Equal("earth", k.Faith);
  }

  /// <summary>A simple player: guilds first, then heroes, towers, Keep tiers, a faith, god powers and bounties on lairs.</summary>
  static void PlayAlong(World w, int step)
  {
    var k = Realm(w);
    if (k.KeepTier >= 2 && k.Faith == null) Send(w, CommandKind.ChooseFaith, new[] { "star", "earth", "old" }[w.Setup.Seed % 3]);
    foreach (var g in w.Buildings.Where(b => b.Type.Hero != null && b.Standing).ToList())
      if (w.HeroesOf(g) < 4 && k.Gold >= GameData.Heroes[g.Type.Hero].Cost) Send(w, CommandKind.Recruit, target: g.Id);
    foreach (var shop in w.Buildings.Where(b => b.Type.Shop && b.Standing).ToList())
    {
      var next = GameData.Items.Values.FirstOrDefault(i => i.Shop == shop.Type.Key && i.Tier <= k.ShopTiers[i.Shop] && !k.Researched.Contains(i.Key));
      if (next != null && k.Researching.All(r => r.Item.Shop != next.Shop) && k.Gold > next.ResearchCost + 130) Send(w, CommandKind.Research, next.Key);
      if (next == null && k.ShopTiers[shop.Type.Key] < k.KeepTier && k.Gold > World.ShopUpgradeCost(k.ShopTiers[shop.Type.Key] + 1) + 130) Send(w, CommandKind.UpgradeShop, target: shop.Id);
    }
    if (k.KeepTier < 3 && w.Heroes.Count >= 5 + 4 * k.KeepTier && k.Gold > World.KeepUpgradeCost(k.KeepTier + 1) + 150) Send(w, CommandKind.UpgradeKeep);
    var want = new[] { "hall", "lodge", "tower", "thief", "market", "smithy", "magic", "guildhall", "spire", "friary", "earthhall", "drowned", "tower", "grove", "voidspire", "tidetemple", "statue" };
    foreach (var key in want)
      if (w.Buildings.Count(b => b.Type.Key == key) < want.Count(x => x == key) && k.Gold >= w.CostOf(k, key) + 130 && w.Buildings.All(b => b.Done)) { Place(w, key); break; }
    var tower = w.Buildings.FirstOrDefault(b => b.Type.Key == "tower" && b.Standing && !b.Armed && b.Order == null);
    if (tower != null && k.Gold > 300) Send(w, CommandKind.PostArchers, target: tower.Id);
    var lair = w.Lairs.Where(l => !l.Type.Invulnerable && k.Seen(l.X, l.Y)).OrderBy(l => l.Distance(k.Keep)).FirstOrDefault();
    if (step % 6 == 0 && k.Gold > 500 && w.Heroes.Count >= 6)
    {
      if (lair != null) Send(w, CommandKind.PostBounty, target: lair.Id, amount: 200);
    }
    foreach (var t in w.Buildings.Where(b => World.IsTemple(b) && b.Standing && b.Order == null && b.TempleLevel < k.KeepTier).ToList())
      if (k.Gold > World.TempleUpgradeCost(t.TempleLevel + 1) + 300) Send(w, CommandKind.UpgradeTemple, target: t.Id);
    // powers go where most heroes are fighting
    var fighter = w.Heroes.Where(h => h.Foe is Monster && !h.Inside).OrderByDescending(h => w.Monsters.Count(m => m.Distance(h) < 150)).FirstOrDefault();
    if (fighter == null || w.Monsters.Count(m => m.Distance(fighter) < 150) < 3) return;
    foreach (var p in GameData.Powers.Values)
    {
      var temple = w.TempleFor(k, p);
      if (temple == null || w.PowerProblem(temple, p) != null || k.Gold < p.Cost + 200) continue;
      var at = p.Target == PowerTarget.Monster ? fighter.Foe : fighter;
      Send(w, CommandKind.CastPower, p.Key, temple.Id, at.X, at.Y);
    }
  }

  [Theory]
  [InlineData("vale")] [InlineData("frost")] [InlineData("ember")] [InlineData("gloom")]
  public void AGameStartsWithATownAndEightLairs(string region)
  {
    var w = NewGame(region);
    Assert.Equal(8, w.LairsLeft);
    Assert.Equal(6, w.Buildings.Count(b => b.Type.Key == "house"));
    Assert.Equal(1000, Realm(w).Gold);
    Assert.Equal(3, w.Lairs.Count(l => l.CalmUntil > 0));
  }

  [Fact]
  public void PeasantsBuildAGuildAndHeroesTrainThere()
  {
    var w = NewGame();
    var hall = FinishedGuild(w);
    Assert.Equal(780 + Realm(w).Banked, Realm(w).Gold);
    Send(w, CommandKind.Recruit, target: hall.Id);
    Assert.Equal(660 + Realm(w).Banked, Realm(w).Gold);
    Assert.Empty(w.Heroes);
    Run(w, 21);
    Assert.Single(w.Heroes);
    Assert.Equal("sword", w.Heroes[0].Class.Key);
  }

  [Fact]
  public void AGuildHoldsFourHeroes()
  {
    var w = NewGame();
    var hall = FinishedGuild(w);
    Realm(w).Gold = 5000;
    for (int i = 0; i < 6; i++) Send(w, CommandKind.Recruit, target: hall.Id);
    Assert.Equal(4, hall.Training);
    Assert.Equal(5000 - 4 * 120, Realm(w).Gold);
  }

  [Fact]
  public void GuildsAndTowersGetDearer()
  {
    var w = NewGame();
    var k = Realm(w);
    k.Gold = 5000;
    Assert.Equal(220, w.CostOf(k, "hall"));
    Place(w, "hall");
    Assert.Equal(310, w.CostOf(k, "hall"));
    Assert.Equal(260, w.CostOf(k, "lodge"));
    Place(w, "tower");
    Assert.Equal(230, w.CostOf(k, "tower"));
  }

  [Fact]
  public void TaxOnlyReachesTheTreasuryThroughACollector()
  {
    var w = NewGame();
    Run(w, 25);
    Assert.Equal(1000 + Realm(w).Banked, Realm(w).Gold);
    Run(w, 150);
    Assert.True(Realm(w).Banked > 0);
  }

  [Fact]
  public void BadCommandsAreIgnored()
  {
    var w = NewGame();
    var k = Realm(w);
    Send(w, CommandKind.Build, "nonsense", x: 100, y: 100);
    Send(w, CommandKind.Build, "keep", x: k.Keep.X + 200, y: k.Keep.Y);
    Send(w, CommandKind.Build, "hall", x: float.NaN, y: float.NaN);
    Send(w, CommandKind.Build, "hall", x: 100, y: 100);
    Send(w, CommandKind.Build, "spire", x: k.Keep.X + 200, y: k.Keep.Y);
    Send(w, CommandKind.PostBounty, x: 500, y: 500, amount: -500);
    Send(w, CommandKind.PostBounty, x: float.NaN, y: 500, amount: 50);
    Send(w, CommandKind.Demolish, target: k.Keep.Id);
    Send(w, CommandKind.ChooseFaith, "star");
    Send(w, CommandKind.UpgradeKeep, player: 7);
    Assert.Equal(1000, k.Gold);
    Assert.Equal(7, w.Buildings.Count);
    Assert.Null(k.Faith);
    Assert.Empty(w.Bounties);
  }

  [Fact]
  public void ABountyCountsTheHeroesGoingForIt()
  {
    var w = NewGame();
    var k = Realm(w);
    Bounty Post(int id) { var b = new Bounty { Id = id, Kingdom = k, Reward = 100, X = 500, Y = 500 }; w.Bounties.Add(b); return b; }
    Bounty bounty = Post(900001), other = Post(900002);
    Hero Add(Bounty on = null)
    {
      var type = GameData.Heroes["sword"];
      var h = new Hero { Id = 910000 + w.Heroes.Count, Kingdom = k, Class = type, Hp = 100, MaxHp = 100, Bounty = on };
      w.Heroes.Add(h);
      return h;
    }
    Assert.Equal(0, w.HeroesOn(bounty));
    var taker = Add(bounty);
    Add(other);
    Add();
    Assert.Equal(1, w.HeroesOn(bounty));

    var friend = Add();
    friend.Following = taker;
    var leader = Add(bounty);
    var member = Add();
    var party = new Party { Id = 1, Name = "the Test Party", Leader = leader, State = PartyState.Out };
    party.Members.Add(leader); party.Members.Add(member);
    leader.Party = member.Party = party;
    Assert.Equal(4, w.HeroesOn(bounty));
    Assert.Empty(member.Bonds); // looking forms no first impressions, which would change the game
    member.Bonds[leader.Id] = -20; // it won't follow someone it dislikes
    Assert.Equal(3, w.HeroesOn(bounty));
    member.Bonds[leader.Id] = 5;
    Assert.Equal(4, w.HeroesOn(bounty));

    party.State = PartyState.InTown; // the member stays behind
    Assert.Equal(3, w.HeroesOn(bounty));
    taker.Retreating = true; // and the friend goes home with it
    Assert.Equal(1, w.HeroesOn(bounty));
    taker.Retreating = false; taker.FearFor = 3; leader.Inside = true;
    Assert.Equal(0, w.HeroesOn(bounty));
    taker.FearFor = 0; leader.Dead = true;
    Assert.Equal(2, w.HeroesOn(bounty));
    Assert.Equal(1, w.HeroesOn(other));
  }

  [Fact]
  public void CancellingABountyReturnsTheGold()
  {
    var w = NewGame();
    Send(w, CommandKind.PostBounty, x: 500, y: 500, amount: 100);
    Assert.Equal(900, Realm(w).Gold);
    Send(w, CommandKind.CancelBounty, target: w.Bounties[0].Id);
    Assert.Equal(1000, Realm(w).Gold);
    Assert.Empty(w.Bounties);
  }

  [Fact]
  public void LosingTheKeepEndsTheGame()
  {
    var w = NewGame();
    Realm(w).Keep.Hp = 1;
    Realm(w).Keep.BurnFor = 5;
    Run(w, 5);
    Assert.True(w.Over);
    Assert.False(w.Won);
  }

  [Fact]
  public void HeroesClearingTheLastLairWinsTheGame()
  {
    var w = NewGame();
    var hall = FinishedGuild(w);
    Realm(w).Gold = 5000;
    for (int i = 0; i < 4; i++) Send(w, CommandKind.Recruit, target: hall.Id);
    Run(w, 85);
    Assert.NotEmpty(w.Heroes);
    var last = w.Lairs.First(l => !l.Type.Town);
    w.Lairs.RemoveAll(l => l != last);
    w.Monsters.Clear();
    last.Hp = 1;
    foreach (var h in w.Heroes) { h.X = last.X + 30; h.Y = last.Y; h.Foe = last; h.Hp = h.MaxHp; h.Inside = false; }
    Run(w, 10);
    Assert.True(w.Over);
    Assert.True(w.Won);
  }

  /// <summary>A finished shop and one hero, with plenty of gold all round.</summary>
  static (World, Building, Hero) ShopAndHero(string shopKey)
  {
    var w = NewGame();
    Realm(w).Gold = 9000;
    var hall = FinishedGuild(w);
    var shop = FinishedGuild(w, shopKey);
    Send(w, CommandKind.Recruit, target: hall.Id);
    Run(w, 21);
    w.Monsters.Clear();
    return (w, shop, w.Heroes[0]);
  }

  [Fact]
  public void HeroesBuyResearchedGearAndTheTownGetsACut()
  {
    var (w, smithy, hero) = ShopAndHero("smithy");
    float before = World.AttackOf(hero);
    int gold = Realm(w).Gold;
    Send(w, CommandKind.Research, "iron");
    Assert.True(Realm(w).Gold <= gold - 80 + Realm(w).Banked);
    hero.Gold = 200;
    Run(w, 20);
    Assert.Null(hero.Weapon);
    for (int i = 0; i < 240 && hero.Weapon == null; i++) { w.Monsters.Clear(); hero.Gold = 200; Run(w, 1); }
    Assert.Equal("iron", hero.Weapon?.Key);
    Assert.True(hero.Gold < 200);
    Assert.True(World.AttackOf(hero) > before + 3.9f);
  }

  [Fact]
  public void ShopsNeedTheirTierBeforeBetterItems()
  {
    var (w, smithy, _) = ShopAndHero("smithy");
    var k = Realm(w);
    Send(w, CommandKind.Research, "steel");
    Assert.Empty(k.Researching);
    Send(w, CommandKind.UpgradeShop, target: smithy.Id);
    Assert.Null(smithy.Order);
    k.KeepTier = 2;
    Send(w, CommandKind.UpgradeShop, target: smithy.Id);
    for (int i = 0; i < 200 && k.ShopTiers["smithy"] == 1; i++) Run(w, 1);
    Assert.Equal(2, k.ShopTiers["smithy"]);
    Send(w, CommandKind.Research, "steel");
    Send(w, CommandKind.Research, "iron");
    Assert.Single(k.Researching);
  }

  [Fact]
  public void AnElixirBringsAHeroBackOnce()
  {
    var (w, _, hero) = ShopAndHero("market");
    hero.Pack["elixir"] = 1;
    var killer = new Monster { Type = GameData.Monsters["giant"], Hp = 1e6f, MaxHp = 1e6f, Strength = 50, X = hero.X + 5, Y = hero.Y, Radius = 10, Range = 60, AttackEvery = .5f, Foe = hero, Raiding = true };
    w.Monsters.Add(killer);
    for (int i = 0; i < 200 && !hero.Dead; i++) { killer.X = hero.X + 5; killer.Y = hero.Y; killer.Foe = hero; Run(w, .1f); } // it can't be outrun
    Assert.Equal(0, hero.Pack["elixir"]);
    Assert.True(hero.Dead);
  }

  [Fact]
  public void TheSameSeedAndCommandsPlayOutTheSame()
  {
    string Play()
    {
      var w = NewGame("frost", 5);
      for (int i = 0; i < 60; i++) { PlayAlong(w, i); Run(w, 5); }
      return Realm(w).Gold + "|" + string.Join(",", w.Heroes.Select(h => h.Name + h.X + h.Y + h.Hp)) + "|" + string.Join(",", w.Monsters.Select(m => m.Id + ":" + m.X + ":" + m.Hp));
    }
    Assert.Equal(Play(), Play());
  }

  [Theory]
  [InlineData(MatchMode.Allied)] [InlineData(MatchMode.Rivals)]
  public void OnlineGamesHaveTwoToFourPlayers(MatchMode mode)
  {
    Assert.Throws<ArgumentException>(() => new World(new MatchSetup { Mode = mode, Players = MatchSetup.MaxPlayers + 1 }));
    Assert.Throws<ArgumentException>(() => new World(new MatchSetup { Mode = mode, Players = 1 }));
    Assert.Throws<ArgumentException>(() => new World(new MatchSetup { Players = 2 }));
  }

  /// <summary>Plays whole games and prints how they went. It fails if the rules break or nothing happens.</summary>
  [Theory]
  [InlineData("vale")] [InlineData("frost")] [InlineData("ember")] [InlineData("gloom")]
  public void LongGamesHoldTogether(string region)
  {
    for (int seed = 1; seed <= 3; seed++)
    {
      var w = NewGame(region, seed);
      var k = Realm(w);
      var clock = System.Diagnostics.Stopwatch.StartNew();
      for (int i = 0; i < 420 && !w.Over; i++)
      {
        PlayAlong(w, i);
        Run(w, 5);
        foreach (var u in w.Heroes.Cast<Unit>().Concat(w.Monsters).Concat(w.Townsfolk))
        {
          Assert.InRange(u.X, 0, Map.Width);
          Assert.InRange(u.Y, 0, Map.Height);
          Assert.True(u.Hp <= u.MaxHp + .01f);
        }
        Assert.True(k.Gold >= 0);
        if (i % 60 == 59 || w.Over)
          output.WriteLine($"{region} {seed} {w.Time / 60:0} min: gold {k.Gold}, banked {k.Banked}, keep {k.KeepTier} hp {k.Keep.HpShare:P0}, buildings {w.Buildings.Count}, heroes {w.Heroes.Count} (top level {w.Heroes.Select(h => h.Level).DefaultIfEmpty().Max()}, {k.HeroesFallen} fell, {k.Roll.Sum(h => h.Kills)} kills, gear {w.Heroes.Sum(h => (h.Weapon?.Tier ?? 0) + (h.Armor?.Tier ?? 0) + (h.Shield?.Tier ?? 0) + h.Rings.Sum(r => r.Tier))}, tonics {w.Heroes.Sum(h => h.Pack.Values.Sum())}), monsters {w.Monsters.Count}, lairs {w.LairsLeft}, over {w.Over} {w.Won}, {w.Time / clock.Elapsed.TotalSeconds:0}x speed");
      }
      Assert.True(k.HeroesHired > 3);
      Assert.True(k.Roll.Sum(h => h.Kills) > 10);
    }
  }
}
