using System;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>One action at a time, mana, utility skills, carry weight, potion slots and what Charisma does in a fight.</summary>
public class PaceTests
{
  /// <summary>A hero with every score at 10 who stands next to a stunned monster it can't kill.</summary>
  static (World w, Hero h, Monster foe) Start(string subclass, params string[] skills)
  {
    var w = World.Empty();
    var h = w.Raise(subclass, 600, 600, skills);
    foreach (var stat in h.Stats.Keys.ToList()) h.Stats[stat] = 10;
    foreach (var s in h.Skills) s.Cooldown = 0;
    w.Renew(h);
    h.Mana = h.MaxMana;
    var foe = w.Place("bone", 620, 600);
    foe.StunnedUntil = 1e9f;
    return (w, h, foe);
  }

  static void Fight(World w, Hero h, Monster foe, float seconds, Action after = null) => w.Wait(seconds, () => { after?.Invoke(); h.Foe = foe; h.ThinkIn = 9; h.FearFor = 0; h.Hp = h.MaxHp; h.X = 600; foe.X = 620; });

  // ---------- one action at a time ----------

  [Theory]
  [InlineData("thief", 1.2f)] [InlineData("path", 1.2f)] [InlineData("star", 1.2f)] [InlineData("sword", 1.2f)]
  [InlineData("friar", 1.5f)] [InlineData("deep", 1.5f)] [InlineData("stone", 1.5f)] [InlineData("grove", 1.5f)]
  [InlineData("tide", 1.8f)] [InlineData("pallid", 1.8f)] [InlineData("grave", 1.8f)] [InlineData("hex", 1.8f)] [InlineData("void", 1.8f)]
  public void DexteritySetsHowOftenAClassActs(string key, float every)
  {
    var w = World.Empty();
    var h = w.Stand(key, 600, 600);
    foreach (var (dex, share) in new[] { (10, 1f), (16, .88f), (6, 1.08f), (30, .6f), (50, .6f) })
    {
      h.Stats["dex"] = dex;
      w.Renew(h);
      Assert.Equal(every * share, h.AttackEvery, 3);
    }
  }

  [Fact]
  public void OtherBoostsTogetherSaveAQuarterAtMost()
  {
    var (w, h, foe) = Start("Blademaster");
    h.Momentum = 5; h.HasteUntil = 1e9f;
    Fight(w, h, foe, .1f, () => h.Momentum = 5);
    Assert.InRange(h.Cooldown, 1.2f * .75f - .11f, 1.2f * .75f);
  }

  [Fact]
  public void ASkillTakesTheTurnOfAnAttack()
  {
    var (w, h, foe) = Start("Runeward", "Fireburst");
    int actions = 0;
    float before = h.Cooldown;
    Fight(w, h, foe, 18, () => { if (h.Cooldown > before) actions++; before = h.Cooldown; });
    Assert.InRange(actions, 9, 11); // one every 1.8 seconds, whatever it does
    Assert.True(h.Mana < h.MaxMana - 25);
  }

  [Fact]
  public void AHealIsAnActionAndCostsMana()
  {
    var (w, h, _) = Start("Dawnkeeper");
    var friend = w.Stand("sword", 640, 600);
    w.Wait(1, () => { h.HealIn = Math.Min(h.HealIn, 0); h.ThinkIn = friend.ThinkIn = 9; h.Foe = null; friend.Hp = friend.MaxHp * .5f; friend.StunnedUntil = w.Time + 1; });
    Assert.True(h.Cooldown > 0);
    Assert.InRange(h.Mana, h.MaxMana - 10, h.MaxMana - 4); // it refills a little meanwhile
  }

  [Fact]
  public void MonstersFollowTheSameRules()
  {
    var w = World.Empty();
    foreach (var (key, every, mana) in new[] { ("rat", 1.056f, 64), ("cutter", 1.44f, 72), ("bone", 1.56f, 72), ("hexer", 1.8f, 96), ("troll", 1.944f, 64), ("cairnback", 2.4f, 72) })
    {
      var m = w.Place(key, 600, 600);
      Assert.Equal(every, m.AttackEvery, 3);
      Assert.Equal(mana, m.MaxMana);
      Assert.Equal(m.MaxMana, m.Mana);
    }
  }

  [Fact]
  public void EveryClassAndMonsterHitsAsMuchHarderAsItIsSlower()
  {
    foreach (var c in GameData.Heroes.Values) Assert.InRange(c.Heft, 1.1f, 1.6f);
    foreach (var m in GameData.Monsters.Values) Assert.InRange(m.Heft, .9f, 2.2f);
    var rat = GameData.Monsters["rat"];
    Assert.Equal(4 / .7f, rat.Attack * rat.Heft / (rat.Cooldown * .88f), 2); // a rat did 4 damage every 0.7 seconds
  }

  // ---------- mana ----------

  [Fact]
  public void IntelligenceHoldsManaAndWisdomRefillsIt()
  {
    var (w, h, foe) = Start("Runeward");
    h.Stats["int"] = 14; h.Stats["wis"] = 20;
    w.Renew(h);
    Assert.Equal(96, h.MaxMana);
    h.Mana = 0;
    Fight(w, h, foe, 10);
    Assert.Equal(20, h.Mana, 0);
    foe.X = 5000;
    w.Wait(4, () => { h.Foe = null; h.Goal = null; h.ThinkIn = 9; }); // the fight is over after 3 seconds
    Assert.InRange(h.Mana, 34, 38);
  }

  [Fact]
  public void WithoutManaAHeroKeepsAttacking()
  {
    var (w, h, foe) = Start("Runeward", "Fireburst");
    Fight(w, h, foe, 10, () => h.Mana = 0);
    Assert.True(foe.Hp < foe.MaxHp);
    Assert.True(h.Skills[0].Cooldown <= 0);
  }

  [Fact]
  public void TheDearestReadySkillGoesFirst()
  {
    var (w, h, foe) = Start("Runeward", "Fireburst", "Grand Ward");
    h.Skills[0].Cooldown = h.Skills[1].Cooldown = 0;
    Fight(w, h, foe, .1f);
    Assert.True(h.Skills[1].Cooldown > 1 && h.Skills[0].Cooldown <= 0);
  }

  [Theory]
  [InlineData(70, 5, false)] // 45 left, and 5 seconds bring back 5
  [InlineData(70, 16, true)] // 45 left, and 16 seconds bring back 16
  [InlineData(86, 0, true)] // 61 left
  public void ACheapSkillWaitsForADearerOne(float mana, float ready, bool used)
  {
    var (w, h, foe) = Start("Runeward", "Fireburst", "Grand Ward");
    var (cheap, dear) = (h.Skills[0], h.Skills[1]);
    float hp = foe.Hp;
    h.Mana = mana;
    dear.Cooldown = ready > 0 ? ready : .05f;
    w.UseSkillsOnce(h, foe);
    Assert.Equal(used, cheap.Cooldown > 1);
    Assert.Equal(used ? mana - 25 : mana, h.Mana, 2);
  }

  [Theory]
  [InlineData(100000, false)]
  [InlineData(60, true)]
  public void NobodySavesForASpellThatComesTooLate(float health, bool used)
  {
    var (w, h, foe) = Start("Runeward", "Fireburst", "Grand Ward");
    h.Mana = 30; // 30 seconds from the big one
    h.Skills[1].Cooldown = 0;
    h.MaxHp = h.Hp = 100000;
    foe.MaxHp = foe.Hp = health;
    w.UseSkillsOnce(h, foe);
    Assert.Equal(used, h.Skills[0].Cooldown > 1);
  }

  [Fact]
  public void AHeroWhoSavesKeepsAttacking()
  {
    var (w, h, foe) = Start("Runeward", "Fireburst", "Grand Ward");
    h.Skills[1].Cooldown = 9;
    Fight(w, h, foe, 6, () => h.Mana = 40);
    Assert.True(h.Skills[0].Cooldown <= 0);
    Assert.True(foe.Hp < foe.MaxHp);
  }

  [Fact]
  public void EscapesNeverWait()
  {
    var (w, h, foe) = Start("Runeward", "Blink", "Grand Ward");
    h.Mana = 59;
    h.Skills[1].Cooldown = 9;
    w.UseSkillsOnce(h, foe);
    Assert.True(h.Skills[0].Cooldown > 1);
    Assert.Equal(19, h.Mana, 2);
  }

  [Fact]
  public void FreeSkillsComeBeforeTheDearest()
  {
    var (w, h, foe) = Start("Blademaster", "Cleave", "Second Wind");
    h.Hp = h.MaxHp * .2f;
    w.UseSkillsOnce(h, foe);
    Assert.True(h.Skills[1].Cooldown > 1 && h.Skills[0].Cooldown <= 0);
  }

  [Fact]
  public void ASpellTooBigForAHeroTakesTheWholeBar()
  {
    var (w, h, foe) = Start("Runeward", "Fireburst", "Grand Ward");
    h.Stats["int"] = 3;
    w.Renew(h);
    Assert.Equal(52, h.MaxMana);
    h.Mana = 51;
    w.UseSkillsOnce(h, foe);
    Assert.Equal(51, h.Mana); // not full yet, and the cheap one waits too
    h.Mana = h.MaxMana;
    w.UseSkillsOnce(h, foe);
    Assert.True(h.Skills[1].Cooldown > 1);
    Assert.Equal(0, h.Mana);
  }

  [Fact]
  public void EveryAbilityHasItsPrice()
  {
    var all = GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(p => p).SelectMany(p => p).Where(s => s.Ability != null).ToList();
    Assert.All(all, s => Assert.Contains(s.Ability.Mana, new[] { 0f, 25f, 40f, 60f }));
    Assert.All(all, s => Assert.Contains((s.Ability.Mana > 0 ? s.Ability.Mana.ToString() : "no") + " mana, every ", s.Description));
    string[] utility = all.Where(s => s.Ability.Utility).Select(s => s.Name).ToArray();
    foreach (var name in new[] { "Blink", "Trapdoor", "Evening Bell", "Stone Wall", "Taunting Roar", "Resurrection", "Phase Shift" }) Assert.Contains(name, utility);
    foreach (var name in new[] { "Fireburst", "Second Wind", "Star Shard", "Healing Rain" }) Assert.DoesNotContain(name, utility);
  }

  static readonly AbilityKind[] LowHealth = { AbilityKind.HealSelf, AbilityKind.Shield, AbilityKind.Save };

  [Fact]
  public void OnlyTheEmergencySkillsOfHeroesAreFree()
  {
    foreach (var pool in GameData.Skills.Concat(GameData.SubclassSkills))
      foreach (var s in pool.Value.SelectMany(t => t).Where(s => s.Ability != null))
        Assert.Equal((!GameData.Skills.ContainsKey(pool.Key) || GameData.Heroes.ContainsKey(pool.Key)) && (LowHealth.Contains(s.Ability.Kind) || s.Name == "Last Verse"), s.Ability.Mana == 0);
  }

  [Theory]
  [InlineData("Mountainheart", "Immovable", .3f)] [InlineData("Mountainheart", "Stoneskin", .45f)] [InlineData("Dawnkeeper", "Resurrection", 1)] [InlineData("Cassilda's Voice", "Last Verse", .38f)]
  public void AnEmergencySkillWorksWithoutMana(string subclass, string skill, float share)
  {
    var (w, h, foe) = Start(subclass, skill);
    var friend = w.Stand("sword", 640, 600);
    h.MaxMana = h.Mana = 0;
    w.Wait(.2f, () => { h.Foe = foe; h.ThinkIn = friend.ThinkIn = 9; h.FearFor = 0; h.Mana = 0; if (h.Skills[0].Cooldown <= 0) { h.Hp = h.MaxHp * share; friend.Hp = friend.MaxHp * .2f; } });
    Assert.True(h.Skills[0].Cooldown > 5);
  }

  [Fact]
  public void OnlySomeoneWithAUseForManaShowsIt()
  {
    var w = World.Empty();
    Assert.False(World.UsesMana(w.Stand("sword", 600, 600)));
    Assert.True(World.UsesMana(w.Stand("friar", 600, 600)));
    Assert.True(World.UsesMana(w.Raise("Runeward", 600, 600, "Fireburst")));
    Assert.False(World.UsesMana(w.Raise("Mountainheart", 600, 600, "Immovable")));
  }

  // ---------- utility skills ----------

  [Fact]
  public void UtilitySkillsWorkBetweenActionsOneASecond()
  {
    var (w, h, foe) = Start("Runeward", "Blink", "Fireburst");
    h.Cooldown = 9;
    w.Wait(.1f, () => { h.Foe = foe; h.ThinkIn = 9; });
    Assert.True(h.Distance(foe) > 100);
    Assert.True(h.Cooldown > 8 && h.Mana < h.MaxMana - 35);
    Assert.True(h.Skills[1].Cooldown <= 0); // the other one waits for its turn
    Assert.True(h.UtilityAgainAt > w.Time + .8f);
  }

  // ---------- Strength ----------

  static Hero Shopper(World w, string key, int strength)
  {
    var h = w.Stand(key, 600, 600);
    h.Stats["str"] = strength; h.Stats["cha"] = 10;
    h.Gold = 5000;
    w.Renew(h);
    return h;
  }

  static World OpenShops(params string[] researched)
  {
    var w = World.Empty();
    var k = w.Kingdoms[0];
    foreach (var shop in new[] { "smithy", "market" }) { w.OpenShop(k, shop); k.ShopTiers[shop] = 3; }
    k.Researched.Clear();
    foreach (var i in researched) k.Researched.Add(i);
    return w;
  }

  static void BuyAll(World w, Hero h) { for (int i = 0; i < 40 && w.Wish(h) is ItemType next; i++) w.Buys(h, next); }

  static readonly string[] Smithy = { "iron", "steel", "runed", "padded", "chain", "plate", "buckler", "kite", "aegis" }, Market = { "tonic", "ration", "knives", "gtonic", "draught", "flask", "elixir", "haste", "brew" };

  [Theory]
  [InlineData("hex", 9)] [InlineData("hex", 14)] [InlineData("sword", 16)] [InlineData("sword", 28)]
  public void NobodyBuysMoreThanTheyCanCarry(string key, int strength)
  {
    var w = OpenShops(Smithy);
    var h = Shopper(w, key, strength);
    BuyAll(w, h);
    Assert.InRange(World.WeightOf(h), 1, strength);
    if (strength == 28) Assert.Equal(28, World.WeightOf(h));
  }

  [Theory]
  [InlineData("sword", "arm")] [InlineData("hex", "wpn")]
  public void TheFirstPieceSuitsTheClass(string key, string slot)
  {
    var w = OpenShops("iron", "padded", "buckler");
    Assert.Equal(slot, w.Wish(Shopper(w, key, 12)).Slot);
  }

  [Theory]
  [InlineData(3, 2)] [InlineData(11, 2)] [InlineData(12, 3)] [InlineData(31, 7)] [InlineData(60, 8)]
  public void StrengthOpensPotionSlots(int strength, int slots)
  {
    var w = OpenShops(Market);
    var h = Shopper(w, "sword", strength);
    Assert.Equal(slots, World.PotionSlots(h));
    BuyAll(w, h);
    Assert.Equal(slots, World.PackSize(h));
  }

  // ---------- Charisma ----------

  [Fact]
  public void OnlyTheMostCharismaticHeroNearbyInspires()
  {
    var w = World.Empty();
    var h = w.Stand("sword", 600, 600);
    h.Stats["cha"] = 30;
    float alone = w.Might1(h);
    var bard = w.Stand("pallid", 650, 600);
    var other = w.Stand("pallid", 560, 600);
    bard.Stats["cha"] = 20; other.Stats["cha"] = 16;
    Assert.Equal(1.05f, w.Might1(h) / alone, 3);
    bard.Stats["cha"] = 60;
    Assert.Equal(1.1f, w.Might1(h) / alone, 3);
    bard.X = other.X = 900;
    Assert.Equal(alone, w.Might1(h));
  }

  [Fact]
  public void CharismaticHeroesHaveStrongerFollowers()
  {
    var w = World.Empty();
    var h = w.Stand("grave", 600, 600);
    h.Stats["cha"] = 8;
    var plain = w.Summon(h, "skel", 600, 600);
    h.Stats["cha"] = 20;
    var strong = w.Summon(h, "skel", 600, 600);
    Assert.Equal(1.2f, strong.Attack / plain.Attack, 3);
    Assert.Equal(1.2f, strong.MaxHp / plain.MaxHp, 1);
  }

  // ---------- monsters with numbers of their own ----------

  [Fact]
  public void AnAshRevenantIsWeakerThanInTheBrowserGameButStillTheElderWraith()
  {
    MonsterType revenant = GameData.Monsters["revenant"], wraith = GameData.Monsters["wraith"];
    Assert.Equal((160f, 12f, .4f), (revenant.Hp, revenant.Attack, revenant.Armor));
    Assert.True(revenant.Hp > wraith.Hp && revenant.Attack > wraith.Attack && revenant.Armor > wraith.Armor);
    Assert.True(revenant.Range > wraith.Range && revenant.Speed > wraith.Speed && revenant.Dodge > wraith.Dodge);
    Assert.True(revenant.Magic && revenant.MagicResist < revenant.Armor);
    Assert.Equal(wraith.Behaviour, revenant.Behaviour);
  }
}

namespace Hollowmere.Sim
{
  public sealed partial class World
  {
    public void OpenShop(Kingdom k, string key)
    {
      var t = GameData.Buildings[key];
      Buildings.Add(new Building { Id = nextId++, Kingdom = k, Type = t, X = 700, Y = 700, Radius = t.Radius, Done = true, MaxHp = 1000, Hp = 1000 });
    }
    public void UseSkillsOnce(Hero h, Monster foe) { h.Foe = foe; foe.X = h.X + 20; UseSkills(h, .001f); }
    public ItemType Wish(Hero h) => Wants(h);
    public void Buys(Hero h, ItemType item) => Buy(h, ShopFor(h, item), item);
  }
}
