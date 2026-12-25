using System;

namespace Hollowmere.Sim
{
  // The pace of a fight: how often heroes and monsters act, the mana their skills cost, and what Strength and Charisma do for a hero.
  // Speeds, costs and weights are in tools/unity/pace.mjs.
  public sealed partial class World
  {
    /// <summary>Everything besides Dexterity that makes a unit act sooner can shorten the wait to this share at most.</summary>
    const float MostHaste = .75f;
    /// <summary>Seconds between two utility skills.</summary>
    const float UtilityEvery = 1;
    const float HealMana = 10, CalmRefill = 5;
    public const int FewestSlots = 2, MostSlots = 8;
    const float PresenceReach = 160, MostPresence = .1f;

    // ---------- one action at a time ----------

    /// <summary>What Dexterity makes of the time between actions: 2% less for each point above 10, at most 40%.</summary>
    static float Nimble(int dex) => Math.Max(.6f, 1 - .02f * (dex - 10));

    /// <summary>A monster gains a point in each of its scores every two levels.</summary>
    static int ScoreOf(Monster m, int atFirst) => atFirst + (m.Level - 1) / 2;

    /// <summary>Seconds between a hero's actions, with what speeds it up only for now.</summary>
    static float TurnOf(Hero h, float forNow)
    {
      float haste = (h.Subclass?.Cooldown ?? 1) * h.Perks.Interval * forNow;
      if (h.Form == BeastForm.Panther) haste *= .75f;
      if (h.Bow) haste *= h.Subclass?.BowCooldown ?? 1.15f;
      return h.Class.Cooldown * Nimble(StatOf(h, "dex")) * Math.Max(MostHaste, haste);
    }

    /// <summary>Seconds until this unit can act again if it acts now.</summary>
    float TurnOf(Unit u) => u is Hero h ? TurnOf(h, (h.HasteUntil > Time ? HasteSpeed : 1) * (1 - .04f * Drive(h))) : u.AttackEvery;

    public static float HeftOf(Unit u) => u is Hero h ? h.Class.Heft : u is Monster m ? m.Type.Heft : 1;

    /// <summary>The damage of one action. It is as much bigger as heroes and monsters are slower, so plain attacks do about the same in the long run.</summary>
    float Blow(Unit u) => DamageOf(u) * HeftOf(u);

    /// <summary>Damage a second from plain attacks.</summary>
    float DamageRate(Unit u) => Blow(u) / u.AttackEvery;

    // ---------- mana ----------

    static void SetMana(Unit u, int intelligence)
    {
      u.MaxMana = Math.Max(0, 40 + 4 * intelligence);
      u.Mana = u.Mana < 0 ? u.MaxMana : Math.Min(u.Mana, u.MaxMana);
    }

    static void RefillMana(Unit u, int wisdom, bool fighting, float dt) => u.Mana = Math.Min(u.MaxMana, u.Mana + .1f * Math.Max(0, wisdom) * (fighting ? 1 : CalmRefill) * dt);

    static bool CanHeal(Unit u, bool free = false) => u.Cooldown <= 0 && (free || u.Mana >= HealMana);

    /// <summary>A regular heal is an action too.</summary>
    void SpendHeal(Unit u, bool free = false) { if (!free) u.Mana = Math.Max(0, u.Mana - HealMana); u.Cooldown = TurnOf(u); }

    /// <summary>Whether it has anything to spend mana on. The screen shows no mana bar otherwise.</summary>
    public static bool UsesMana(Unit u) => (u is Hero h ? h.Class.Heal : u is Monster m ? m.Type.Heal : 0) > 0 || u.Skills.Exists(s => s.Skill.Ability?.Mana > 0);

    // ---------- Strength ----------

    /// <summary>The most weight a hero can carry. Rings and potions weigh nothing.</summary>
    public static int CarryLimit(Hero h) => StatOf(h, "str");
    public static int WeightOf(Hero h) => (h.Weapon?.Weight ?? 0) + (h.Armor?.Weight ?? 0) + (h.Shield?.Weight ?? 0);

    /// <summary>How many things from the Marketplace a hero has room for: one for every 4 points of Strength.</summary>
    public static int PotionSlots(Hero h) => Math.Min(MostSlots, Math.Max(FewestSlots, StatOf(h, "str") / 4));

    public static int PackSize(Hero h)
    {
      int n = 0;
      foreach (int count in h.Pack.Values) n += count;
      return n;
    }

    /// <summary>Whether a hero has room for this. A new weapon, armor or shield takes the place of the old one.</summary>
    static bool Fits(Hero h, ItemType item) =>
      item.Slot == null ? PackSize(h) < PotionSlots(h) : item.Slot == "ring" || WeightOf(h) - (Worn(h, item.Slot)?.Weight ?? 0) + item.Weight <= CarryLimit(h);

    /// <summary>Fighters see to their armor first and everyone else to a weapon, so nobody is loaded with the wrong thing.</summary>
    static string FirstGear(Hero h) => h.Class.MainStat == "str" ? "arm" : "wpn";

    /// <summary>Its first piece of gear is on sale and it could carry it, so it buys nothing else from the Blacksmith yet.</summary>
    bool WaitsForFirstGear(Hero h)
    {
      string slot = FirstGear(h);
      if (Worn(h, slot) != null) return false;
      foreach (var item in GameData.Items.Values) if (item.Slot == slot && h.Kingdom.Researched.Contains(item.Key) && Fits(h, item)) return true;
      return false;
    }

    // ---------- Charisma ----------

    /// <summary>How much more damage a hero or summon does because someone inspiring is near. Only the most charismatic hero counts, and nobody inspires themselves.</summary>
    float Inspired(Unit u)
    {
      if (!(u is Hero || u is Pet)) return 0;
      float best = 0;
      foreach (var o in Heroes)
        if (o != u && !o.Dead && !o.Inside && o.Distance(u) < PresenceReach && Friendly(o.Kingdom, u.Kingdom)) best = Math.Max(best, .005f * Bonus(o, "cha"));
      return Math.Min(MostPresence, best);
    }

    /// <summary>How much tougher and stronger a hero's summons are.</summary>
    static float Following(Hero h) => 1 + .02f * Math.Max(0, Bonus(h, "cha"));
  }
}
