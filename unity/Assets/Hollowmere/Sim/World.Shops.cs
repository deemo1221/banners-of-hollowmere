using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Shops: what the player researches and upgrades, what heroes buy, and how they use it.
  public sealed partial class World
  {
    static readonly int[] ShopCost = { 0, 0, 300, 600 };
    static readonly float[] ShopWork = { 0, 0, 45, 70 };
    const float ShopCut = .4f, HasteSpeed = .75f;

    public static int ShopUpgradeCost(int tier) => tier < ShopCost.Length ? ShopCost[tier] : 0;
    public static float ResearchTime(ItemType item) => 15 + 15 * item.Tier;

    static ItemType FindItem(string key) => key != null && GameData.Items.TryGetValue(key, out var item) ? item : null;
    bool ShopOpen(Kingdom k, string shop) => Buildings.Exists(b => b.Kingdom == k && b.Type.Key == shop && b.Standing);

    // ---------- the player's side ----------

    void StartResearch(Kingdom k, string key)
    {
      var item = FindItem(key);
      if (item == null || k.Researched.Contains(key) || !ShopOpen(k, item.Shop)) return;
      string shop = GameData.Buildings[item.Shop].Name;
      if (k.ShopTiers[item.Shop] < item.Tier) { Toast(k, "Upgrade the " + shop + " to tier " + item.Tier + " first."); return; }
      if (k.Researching.Exists(r => r.Item.Shop == item.Shop)) { Toast(k, "The " + shop + " is already researching something."); return; }
      if (k.Gold < item.ResearchCost) { Toast(k, "Not enough gold to research that."); return; }
      k.Gold -= item.ResearchCost;
      k.Researching.Add(new Research { Item = item, Left = ResearchTime(item) });
      Log(k, "Research begins on the " + item.Name + ".");
    }

    /// <summary>Research only moves on while a finished shop of that kind stands.</summary>
    void UpdateResearch(Kingdom k, float dt)
    {
      for (int i = k.Researching.Count - 1; i >= 0; i--)
      {
        var r = k.Researching[i];
        if (!ShopOpen(k, r.Item.Shop) || (r.Left -= dt) > 0) continue;
        k.Researching.RemoveAt(i);
        k.Researched.Add(r.Item.Key);
        Log(k, "Research complete: heroes can now buy the " + r.Item.Name + ".");
        Toast(k, "Research complete: " + r.Item.Name);
        Sound("level", 0, 0);
      }
    }

    void UpgradeShop(Kingdom k, Building b)
    {
      if (b == null || !b.Type.Shop || !b.Standing) return;
      int tier = k.ShopTiers[b.Type.Key] + 1;
      if (tier > 3) return;
      if (k.KeepTier < tier) { Toast(k, "Upgrade the Crown Keep to tier " + tier + " first."); return; }
      if (Buildings.Exists(o => o.Kingdom == k && o.Type == b.Type && o.Order != null)) { Toast(k, "Peasants are already upgrading this shop."); return; }
      if (k.Gold < ShopCost[tier]) { Toast(k, "Not enough gold to upgrade."); return; }
      k.Gold -= ShopCost[tier];
      b.Order = new WorkOrder { Kind = WorkKind.ShopTier, Work = ShopWork[tier] };
      Log(k, "Peasants begin work: tier " + tier + " " + b.Name + ".");
    }

    // ---------- buying ----------

    /// <summary>Charming heroes get a better price.</summary>
    static int PriceFor(Hero h, ItemType item) => (int)MathF.Round(item.Price * Clamp(1 - Bonus(h, "cha") * .02f, .5f, 1.2f));

    /// <summary>"an Iron Blade", "some Trail Rations".</summary>
    public static string WithArticle(ItemType item) =>
      (item.Slot == null && item.Name.EndsWith("s") ? "some " : "AEIOU".IndexOf(item.Name[0]) >= 0 ? "an " : "a ") + item.Name;

    static int Carried(Hero h, string item) => h.Pack.TryGetValue(item, out int n) ? n : 0;

    static ItemType Worn(Hero h, string slot) => slot == "wpn" ? h.Weapon : slot == "arm" ? h.Armor : h.Shield;

    static ItemType CheapestRing(Hero h)
    {
      var low = h.Rings[0];
      foreach (var r in h.Rings) if (r.Price < low.Price) low = r;
      return low;
    }

    /// <summary>The most useful thing on sale that this hero can afford, or null. Gear is weapons, armor, shields and rings.</summary>
    ItemType Wants(Hero h, bool gearOnly = false)
    {
      ItemType best = null;
      float bestValue = 0, purse = (h.Gold - 5) * Math.Min(1, h.Personality.Shopping);
      if (purse <= 0) return null;
      var k = h.Kingdom;
      bool full = PackSize(h) >= PotionSlots(h), waits = WaitsForFirstGear(h);
      foreach (var item in GameData.Items.Values)
      {
        if (gearOnly && item.Slot == null) continue;
        if (!k.Researched.Contains(item.Key) || k.ShopTiers[item.Shop] < item.Tier || PriceFor(h, item) > purse || !ShopOpen(k, item.Shop)) continue;
        float value;
        if (item.Slot == "ring")
        {
          if (h.Rings.Contains(item)) continue;
          value = h.Rings.Count < 2 ? item.Price : item.Price - CheapestRing(h).Price;
        }
        else if (item.Slot != null)
        {
          if (Worn(h, item.Slot)?.Tier >= item.Tier || !Fits(h, item) || waits && item.Slot != FirstGear(h)) continue;
          value = item.Price * 1.2f;
        }
        else
        {
          int have = Carried(h, item.Key);
          if (full || have >= h.Personality.PotionsCarried) continue;
          value = (item.Use == "heal" ? 150 : item.Price) * (have > 0 ? .4f : 1);
        }
        if (value > bestValue) { bestValue = value; best = item; }
      }
      return best;
    }

    bool GoShopping(Hero h)
    {
      var item = Wants(h);
      if (item == null) return false;
      GoBuy(h, item, ShopFor(h, item));
      return true;
    }

    /// <summary>How close to the shop a hero must be to drop what it is doing for better gear. Further out it finishes there first.</summary>
    const float FetchReach = 600;

    /// <summary>In and around town better gear comes before bounties, adventures and following a party, and once on the way to a shop a hero
    /// finishes the trip. Only monsters, a friend in a fight, a robbery or a drink come first.</summary>
    bool FetchGear(Hero h)
    {
      if (h.Foe != null || h.Goal?.Kind == GoalKind.Rob || h.Goal?.Kind == GoalKind.Tavern) return false;
      if (h.Goal?.Kind == GoalKind.Shop && ((Building)h.Goal.About).Standing) return true;
      var item = Wants(h, gearOnly: true);
      var shop = item == null ? null : ShopFor(h, item);
      if (shop == null || h.Distance(shop) >= FetchReach) return false;
      GoBuy(h, item, shop);
      return true;
    }

    Building ShopFor(Hero h, ItemType item) => Nearest(Buildings, h, 1e9f, b => b.Kingdom == h.Kingdom && b.Type.Key == item.Shop && b.Standing);

    void GoBuy(Hero h, ItemType item, Building shop)
    {
      Go(h, shop.X, shop.Y + shop.Radius, GoalKind.Shop, shop);
      h.Goal.Item = item;
      Say(h, "Off to the " + shop.Name + " for " + WithArticle(item) + ".");
    }

    /// <summary>The town keeps a cut of every sale, at the nearest Marketplace if there is one. Collectors carry it to the Keep.</summary>
    void Buy(Hero h, Building shop, ItemType item)
    {
      int price = PriceFor(h, item);
      if (!shop.Standing || h.Gold < price || !h.Kingdom.Researched.Contains(item.Key) || !Fits(h, item)) return;
      h.Gold -= price;
      var till = shop.Type.Key == "market" ? shop : Nearest(Buildings, shop, 1e9f, b => b.Kingdom == shop.Kingdom && b.Type.Key == "market" && b.Standing) ?? shop;
      float cut = MathF.Round(price * ShopCut);
      till.Coffer += cut;
      NoteCoffer(h.Kingdom, "Shop sales", cut);
      NoteBought(h, item, price);
      Equip(h, item);
      Sound("coins", h.X, h.Y);
      Say(h, Rng.Chance(.5f) ? "Bought " + WithArticle(item) + "." : "Worth every coin.");
    }

    static void Equip(Hero h, ItemType item)
    {
      switch (item.Slot)
      {
        case "wpn": h.Weapon = item; break;
        case "arm": h.Armor = item; break;
        case "off": h.Shield = item; break;
        case "ring":
          if (h.Rings.Count >= 2) h.Rings.Remove(CheapestRing(h));
          h.Rings.Add(item);
          break;
        default: h.Pack[item.Key] = Carried(h, item.Key) + 1; return;
      }
      Refresh(h);
      h.Hp = Math.Min(h.Hp, h.MaxHp);
    }

    // ---------- using what they carry ----------

    /// <summary>Takes one from the pack. False if there is none.</summary>
    static bool Use(Hero h, string item)
    {
      int n = Carried(h, item);
      if (n <= 0) return false;
      h.Pack[item] = n - 1;
      return true;
    }

    /// <summary>How a hero reads a fight: damage coming in per second, health to get through, and its own damage per second.</summary>
    struct Outlook
    {
      public float Incoming, FoeHp, Outgoing, Error;
      /// <summary>Above 1 the hero thinks it will outlast its foes.</summary>
      public float Odds(float hp, float strength = 1) => Incoming <= 0 ? 9 : hp / Incoming / (FoeHp / (Outgoing * strength)) * Error;
    }

    Outlook SizeUp(Hero h)
    {
      var o = new Outlook();
      Resist(h, out float armor, out _);
      foreach (var m in Monsters)
      {
        if (m.Dead) continue;
        float d = m.Distance(h);
        // monsters close by that have not joined in yet count half: they may at any moment
        float weight = m == h.Foe || m.Foe == h && d < m.Range + m.Radius + h.Radius + 40 ? 1 : m.Foe != h && d < 110 && h.Kingdom.Seen(m.X, m.Y) ? .5f : 0;
        if (weight == 0) continue;
        o.Incoming += weight * DamageRate(m) * (1 - armor);
        o.FoeHp += weight * m.Hp;
      }
      if (h.Foe is Lair) o.FoeHp += h.Foe.Hp;
      if (h.Foe is Unit rival && Hostile(h.Kingdom, rival)) { o.FoeHp += rival.Hp; o.Incoming += DamageRate(rival) * (1 - armor); }
      if (h.SizedUp != h.Foe)
      {
        // one gut read per fight. Clever heroes are off by less
        h.SizedUp = h.Foe;
        h.GutError = Maths.Exp((Rng.Value() + Rng.Value() + Rng.Value() - 1.5f) * 2 * Clamp(.55f - Bonus(h, "int") * .06f, .12f, .8f));
      }
      o.Outgoing = Math.Max(1, DamageRate(h)) * (h.HasteUntil > Time ? HasteGain(h) : 1) * (1 + .6f * Allies(h, 140));
      o.Error = h.GutError;
      return o;
    }

    void UseItems(Hero h, float dt)
    {
      var foe = h.Foe;
      if (foe == null)
      {
        if (h.Hp < h.MaxHp * .7f && Use(h, "ration")) Heal(h, .25f, "Rations");
        return;
      }
      h.ItemIn -= dt;
      h.BlastIn -= dt;
      if (h.ItemIn <= 0) { h.ItemIn = .5f; DrinkSomething(h); }
      float gap = h.Distance(foe) - foe.Radius - h.Radius - h.Range;
      var blast = h.Perks.Blast;
      if (blast != null && h.BlastIn <= 0 && gap <= 40)
      {
        h.BlastIn = blast.BlastEvery;
        Blast(h, foe, blast.BlastRadius, blast.BlastPower, "Fireblast");
      }
      if (gap > 30 || foe.Dead || !Rng.Chance(dt * .6f)) return;
      if (Use(h, "knives")) { Float(h.X, h.Y - 30, "Throwing Knives", "#9fd4ff"); Hit(foe, DamageOf(h) * GameData.Items["knives"].Power, h); }
      else if (Use(h, "flask")) Blast(h, foe, 60, GameData.Items["flask"].Power, "Fire Flask");
    }

    void DrinkSomething(Hero h)
    {
      if (h.Pack.Count == 0) return;
      var o = SizeUp(h);
      if (o.Incoming > 0 && o.Odds(h.Hp) < h.Personality.PotionCare && FewestToWin(h, o) is Mix mix)
      {
        if (mix.Now > 0) DrinkUp(h, mix, "I can't win this as I am. Bottoms up."); // or else it only needs its tonics later
      }
      else if (h.Foe is Lair && h.MightFor <= 0 && Carried(h, "brew") > 0 && o.FoeHp / o.Outgoing > 8)
        DrinkUp(h, new Mix { Might = "brew" }, null);
    }
    static readonly string[] Tonics = { "tonic", "gtonic" }, HealingChoices = { null, "tonic", "gtonic" }, HasteChoices = { null, "haste" }, MightChoices = { null, "draught", "brew" };

    /// <summary>Potions to win a fight with: at most one tonic, one Haste Potion and one for strength to drink now, and more tonics to drink one by one as the fight goes on.</summary>
    sealed class Mix
    {
      public string Tonic, Haste, Might;
      public int Later, Price;
      public int Now => (Tonic != null ? 1 : 0) + (Haste != null ? 1 : 0) + (Might != null ? 1 : 0);
      public int Count => Now + Later;
    }
    /// <summary>How much more damage a hero does in the same time with a Haste Potion. Less if it is already about as fast as it can get.</summary>
    static float HasteGain(Hero h) => TurnOf(h, 1) / TurnOf(h, HasteSpeed);
    static float StrengthFrom(Hero h, Mix mix) => (mix.Haste != null ? HasteGain(h) : 1) * (1 + MightOf(mix.Might));
    static float MightOf(string item) => item == "brew" ? .5f : item == "draught" ? .2f : 0;

    static int PriceOf(string item) => item == null ? 0 : GameData.Items[item].Price;

    /// <summary>What the cheapest tonics left in its pack cost together, after it drinks this one.</summary>
    static int PriceOfLater(Hero h, string tonic, int count)
    {
      int cheap = Math.Min(count, Carried(h, "tonic") - (tonic == "tonic" ? 1 : 0));
      return cheap * PriceOf("tonic") + (count - cheap) * PriceOf("gtonic");
    }

    /// <summary>The share of its health a hero has after drinking this tonic.</summary>
    static float HealthAfter(Hero h, string tonic) => tonic == null ? h.HpShare : Math.Min(1, h.HpShare + GameData.Items[tonic].Power);

    /// <summary>The fewest potions in its pack that a hero thinks would win it the fight, and the cheapest of those. Null if even all of them would not.
    /// It drinks a tonic only when badly hurt, so each one it saves for later is worth the health from there to full.</summary>
    Mix FewestToWin(Hero h, Outlook o, float health = 0)
    {
      Mix best = null;
      int tonics = Carried(h, "tonic") + Carried(h, "gtonic");
      foreach (string tonic in HealingChoices)
      {
        if (tonic != null && (h.HpShare >= BadlyHurt || Carried(h, tonic) == 0) || HealthAfter(h, tonic) < health) continue;
        int spare = tonic != null ? tonics - 1 : h.HpShare >= BadlyHurt ? tonics : 0;
        for (int later = 0; later <= spare; later++)
        foreach (string haste in HasteChoices)
        {
          if (haste != null && (h.HasteUntil > Time || Carried(h, haste) == 0)) continue;
          foreach (string might in MightChoices)
          {
            if (might != null && (h.MightFor > 0 || Carried(h, might) == 0)) continue;
            var mix = new Mix { Tonic = tonic, Haste = haste, Might = might, Later = later, Price = PriceOf(tonic) + PriceOf(haste) + PriceOf(might) + PriceOfLater(h, tonic, later) };
            if (mix.Count == 0 || best != null && (mix.Count, mix.Price).CompareTo((best.Count, best.Price)) >= 0) continue;
            if (o.Odds(h.MaxHp * (HealthAfter(h, tonic) + later * (1 - BadlyHurt)), StrengthFrom(h, mix)) >= 1) best = mix;
          }
        }
      }
      return best;
    }

    void DrinkUp(Hero h, Mix mix, string line)
    {
      if (mix.Tonic != null) { Use(h, mix.Tonic); Heal(h, GameData.Items[mix.Tonic].Power, GameData.Items[mix.Tonic].Name); }
      if (mix.Haste != null) { Use(h, mix.Haste); h.HasteUntil = Time + 15; Float(h.X, h.Y - 36, "Haste!", "#9fd4ff"); }
      if (mix.Might != null)
      {
        Use(h, mix.Might);
        h.MightFor = mix.Might == "brew" ? 15 : 10; h.Might = MightOf(mix.Might);
        Float(h.X, h.Y - 48, GameData.Items[mix.Might].Name, "#ffe28a");
      }
      if (line != null) Say(h, line);
      h.ItemIn = 2;
      h.BoldUntil = Time + 10;
    }

    /// <summary>Below this share of its health a hero drinks a tonic, in a fight or on the run. Sooner would waste much of it.</summary>
    const float BadlyHurt = .5f;

    /// <summary>A hero about to run looks through its pack first. If some of its potions would win it the fight, it drinks the fewest that do and stays,
    /// unless it would still be too hurt or too frightened. Knowing that it has tonics left calms it. A Bravery Draught takes away the fright, but not the wounds.</summary>
    bool DrinksToStand(Hero h, Entity foe)
    {
      if (foe == null || foe.Dead || h.Pack.Count == 0) return false;
      var before = h.Foe;
      h.Foe = foe;
      var o = SizeUp(h);
      if (o.Incoming > 0)
      {
        float health = RetreatsAt(h) + .15f; // with little to spare it would soon be running after all
        bool winning = h.HpShare >= health && o.Odds(h.Hp) >= 1; // then it is only frightened, and no other potion helps
        var mix = winning ? new Mix() : FewestToWin(h, o, health);
        if (mix != null && mix.Might != "draught" && (winning || WantsToFlee(h, foe, Math.Min(1, HealthAfter(h, mix.Tonic) + mix.Later * (1 - BadlyHurt)), StrengthFrom(h, mix))))
        {
          if (mix.Might == null && h.MightFor <= 0 && Carried(h, "draught") > 0) mix.Might = "draught";
          else mix = null;
        }
        if (mix != null)
        {
          DrinkUp(h, mix, mix.Might == "draught" ? "Liquid courage! I stand!" : mix.Now > 0 ? "I'm not done yet! Bottoms up." : "I have a tonic for this.");
          return true;
        }
      }
      h.Foe = before;
      return false;
    }

    /// <summary>How often a hero on the run is too frightened to think of its tonic, and for how many seconds.</summary>
    const float ForgetTonic = .1f, ForgetFor = 15;

    /// <summary>A badly hurt hero on the run drinks a tonic if something is still after it, though now and then one forgets.
    /// It then runs all the way home, since turning back would make the running pointless.
    /// Otherwise it keeps the tonic: resting heals for next to nothing.</summary>
    void DrinkOnTheRun(Hero h, float dt)
    {
      if ((h.ItemIn -= dt) > 0) return;
      h.ItemIn = .5f;
      if (h.HpShare >= BadlyHurt || !Chased(h)) return;
      if (Carried(h, "tonic") + Carried(h, "gtonic") == 0) return;
      if (Rng.Chance(ForgetTonic)) { h.ItemIn = ForgetFor; return; }
      foreach (string key in Tonics)
      {
        if (Carried(h, key) == 0) continue;
        DrinkUp(h, new Mix { Tonic = key }, "Not today! Bottoms up.");
        h.Retreating = h.RunsHome = true;
        return;
      }
    }

    /// <summary>Is a monster, a rival or a goblin watchtower close enough to keep hurting this hero?</summary>
    bool Chased(Hero h) =>
      Monsters.Exists(m => !m.Dead && m.Foe == h && m.Distance(h) < m.Range + m.Radius + h.Radius + 60) ||
      Heroes.Exists(o => !o.Dead && o.Foe == h && Hostile(h.Kingdom, o) && o.Distance(h) < o.Range + o.Radius + h.Radius + 60) ||
      Lairs.Exists(l => !l.Dead && IsTower(l) && l.Distance(h) < TowerReach);

    void Heal(Hero h, float share, string label)
    {
      h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * share);
      Float(h.X, h.Y - 24, label, "#8fd06a");
    }

    void Blast(Hero h, Entity at, float reach, float power, string label)
    {
      Float(h.X, h.Y - 30, label, "#ff8a3a");
      Puff(at.X, at.Y);
      float damage = DamageOf(h) * power, x = at.X, y = at.Y;
      foreach (var m in Monsters.ToArray()) if (!m.Dead && m.Distance(x, y) < reach + m.Radius) Hit(m, damage, h);
      foreach (var l in Lairs.ToArray()) if (!l.Dead && l.Distance(x, y) < reach + l.Radius) Hit(l, damage, h);
    }
  }
}
