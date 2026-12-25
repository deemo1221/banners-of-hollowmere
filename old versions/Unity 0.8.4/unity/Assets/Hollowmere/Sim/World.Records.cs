using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Keeps the tallies and tells the recorder what happens. Nothing in here may roll dice or change the game.
  public sealed partial class World
  {
    public readonly WorldTally Tally = new WorldTally();
    /// <summary>Writes this game down, if it is being recorded.</summary>
    [NonSerialized] public Recorder Recorder;
    /// <summary>The recording this game was last written to, so that one that starts from a save can say what it continues.</summary>
    public string RecordedAs;

    /// <summary>For a copy of the same game that takes over from this one.</summary>
    public void HandOver(World copy)
    {
      copy.Events.AddRange(Events);
      copy.Recorder = Recorder;
      copy.RecordedAs = RecordedAs;
    }

    static void Add(Dictionary<string, float> to, string key, float amount) { to.TryGetValue(key, out float n); to[key] = n + amount; }
    static void Add(Dictionary<int, float> to, int key, float amount) { to.TryGetValue(key, out float n); to[key] = n + amount; }
    static void Add(Dictionary<string, int> to, string key) { to.TryGetValue(key, out int n); to[key] = n + 1; }
    static void Add(Dictionary<int, int> to, int key) { to.TryGetValue(key, out int n); to[key] = n + 1; }

    static ClassTally TallyOf(Hero h)
    {
      var all = h.Kingdom.Ledger.Classes;
      if (!all.TryGetValue(h.Title, out var t)) all[h.Title] = t = new ClassTally { Class = h.Class.Name };
      return t;
    }

    MonsterTally TallyOf(MonsterType type)
    {
      string kind = KindOf(type);
      if (!Tally.Monsters.TryGetValue(kind, out var t)) Tally.Monsters[kind] = t = new MonsterTally();
      return t;
    }

    /// <summary>A Fetchling goes by the name of whoever it copies. Here they are all Fetchlings.</summary>
    static string KindOf(MonsterType type) => GameData.Monsters[type.Key].Name;

    /// <summary>What to call whoever did something. A minion's deeds are its owner's.</summary>
    static string Doer(Entity e) =>
      e == null ? "Unknown" : e is Hero h ? h.Class.Name : e is Pet p ? p.Owner.Class.Name : e is Townsman t ? t.Role.ToString() : e is Building b ? b.Type.Name : e is Monster m ? KindOf(m.Type) : ((Lair)e).Type.Name;

    /// <summary>An entry about a kingdom. Online it says which player's.</summary>
    Entry Record(string what, Kingdom k = null)
    {
      var entry = Recorder?.Entry(Time, what);
      return entry != null && k != null && Kingdoms.Count > 1 ? entry.With("p", Kingdoms.IndexOf(k)) : entry;
    }

    // ---------- every second ----------

    void CountTime()
    {
      if (++Tally.Ticks % 30 == 0)
      {
        foreach (var m in Monsters) TallyOf(m.Type).Seconds++;
        foreach (var h in Heroes)
        {
          var t = TallyOf(h);
          t.Seconds++;
          t.PurseSeconds += h.Gold;
          Add(t.Doing, Doing(h), 1);
          Add(t.SecondsAtLevel, h.Level, 1);
          if (h.Gold >= Rich) Add(t.Hoarding, WhyKept(h), 1);
        }
      }
      if (Recorder != null && Tally.Ticks % (30 * Recorder.Every) == 0) Recorder.Minute(this);
    }

    const float Rich = 100;

    /// <summary>Why a hero with a full purse isn't spending it.</summary>
    string WhyKept(Hero h)
    {
      bool dear = false, locked = false;
      float purse = (h.Gold - 5) * Math.Min(1, h.Personality.Shopping);
      foreach (var item in GameData.Items.Values)
      {
        if (item.Slot == null) continue;
        bool better = item.Slot == "ring" ? !h.Rings.Contains(item) && (h.Rings.Count < 2 || item.Price > CheapestRing(h).Price) : !(Worn(h, item.Slot)?.Tier >= item.Tier);
        if (!better) continue;
        if (!h.Kingdom.Researched.Contains(item.Key) || h.Kingdom.ShopTiers[item.Shop] < item.Tier || !ShopOpen(h.Kingdom, item.Shop)) locked = true;
        else if (PriceFor(h, item) > purse) dear = true;
        else return "Could buy gear now";
      }
      return Wants(h) != null ? "Could only buy consumables" : dear ? "Better gear is too dear" : locked ? "Better gear is not on sale" : "Has everything";
    }

    public static string Doing(Hero h) =>
      h.Tavern != null ? "Drinking" : h.Inside ? "Healing" : h.Brawling != null ? "Brawling" : h.FearFor > 0 || h.Retreating ? "Retreating" : h.Foe != null ? "Fighting" : h.Goal != null ? h.Goal.Kind.ToString() : "Idle";

    // ---------- players ----------

    static bool CostsGold(CommandKind kind) => !(kind == CommandKind.CancelBounty || kind == CommandKind.ChooseFaith || kind == CommandKind.Demolish || kind == CommandKind.SetCollectorLimit || kind == CommandKind.Resign);

    /// <summary>Carries out a command and writes down what came of it.</summary>
    void Obey(Command c)
    {
      if (c.Player < 0 || c.Player >= Kingdoms.Count) { Apply(c); return; }
      var k = Kingdoms[c.Player];
      int gold = k.Gold, heard = Events.Count;
      string on = c.Target == 0 || Recorder == null ? null : (Find(c.Target) ?? Bounties.Find(b => b.Id == c.Target)?.Target)?.Name;
      Apply(c);
      int spent = gold - k.Gold;
      if (spent > 0) Add(k.Ledger.GoldOut, c.Kind.ToString(), spent);
      else if (spent < 0) Add(k.Ledger.GoldIn, "Cancelled bounties", -spent);
      if (Recorder == null) return;
      string refused = null;
      if (spent == 0 && CostsGold(c.Kind))
      {
        for (int i = heard; i < Events.Count && refused == null; i++) if (Events[i].Kind == EventKind.Toast) refused = Events[i].Text;
        refused = refused ?? "Not possible";
      }
      Recorder.Order(this, c, on, spent, refused);
    }

    void NoteCoffer(Kingdom k, string from, float gold) { if (gold > 0) Add(k.Ledger.Coffers, from, gold); }

    void NoteBuilt(Building b, string what) => Record(what, b.Kingdom)?.With("id", b.Id).With("building", b.Name).Write();

    void NoteBounty(Bounty b, Hero winner) =>
      Record(winner == null ? "bounty returned" : "bounty paid", b.Kingdom)?.With("gold", b.Reward).With("on", b.Target?.Name ?? "Scouting").With("hero", winner?.Id ?? 0).With("class", winner?.Title).With("waited", Time - b.PostedAt).Write();

    // ---------- heroes ----------

    void NoteHired(Hero h)
    {
      var t = TallyOf(h);
      t.Hired++;
      Add(t.Gold, "Starting purse", h.Gold);
      h.HiredAt = Time;
      Record("hired", h.Kingdom)?.With("id", h.Id).With("name", h.Name).With("class", h.Class.Name).With("personality", h.Personality.Key).With("loyalty", h.LoyaltyBase, 2).Write();
    }

    void NoteLevel(Hero h)
    {
      float after = h.HiredAt < 0 ? -1 : Time - h.HiredAt; // hired in a save from before there were tallies
      if (after >= 0) { var t = TallyOf(h); Add(t.Reached, h.Level); Add(t.SecondsToReach, h.Level, after); }
      var entry = Record("level", h.Kingdom)?.With("id", h.Id).With("class", h.Title).With("level", h.Level);
      if (after >= 0) entry?.With("after", after);
      entry?.Write();
    }

    void NoteBought(Hero h, ItemType item, int price)
    {
      var t = TallyOf(h);
      Add(t.Bought, item.Name);
      Add(t.SpentOn, item.Name, price);
      Record("bought", h.Kingdom)?.With("id", h.Id).With("class", h.Title).With("level", h.Level).With("item", item.Name).With("price", price).With("purse left", h.Gold).Write();
    }

    /// <summary>Damage is counted up to the health that was left. Call it before the health is taken off.</summary>
    void NoteDamage(Entity target, Entity source, float damage)
    {
      damage = Math.Min(damage, target.Hp);
      if (damage <= 0) return;
      var hero = source as Hero ?? (source as Pet)?.Owner;
      if (hero != null)
      {
        var t = TallyOf(hero);
        Add(t.DamageTo, Doer(target), damage);
        if (source is Pet) t.MinionDamage += damage;
      }
      if (target is Hero hurt) Add(TallyOf(hurt).DamageFrom, Doer(source), damage);
      if (!(source is Monster m)) return;
      if (target is Hero) TallyOf(m.Type).DamageToHeroes += damage;
      else if (target is Building || target is Townsman) TallyOf(m.Type).DamageToTown += damage;
    }

    static void NoteHealing(Unit healer, Unit healed, float amount)
    {
      if (healer is Hero h) TallyOf(h).Healing += Math.Max(0, Math.Min(amount, healed.MaxHp - healed.Hp));
    }

    // ---------- deaths ----------

    /// <summary>Also for houses and the like, which only become ruins.</summary>
    void NoteDeath(Entity dead, Entity source, bool byGod)
    {
      string by = byGod ? "God power" : Doer(source);
      var killer = source as Monster;
      switch (dead)
      {
        case Monster m:
          var t = TallyOf(m.Type);
          t.Killed++;
          Add(t.KilledBy, by);
          Add(t.KilledAtLevel, m.Level);
          var slayer = Credited(source); // not one who fell first, as with rot that goes on after them
          if (slayer != null) Add(TallyOf(slayer).Kills, KindOf(m.Type));
          break;
        case Hero h:
          var mine = TallyOf(h);
          mine.Fallen++;
          mine.PurseLost += h.Gold;
          Add(mine.KilledBy, by);
          if (killer != null) TallyOf(killer.Type).HeroesKilled++;
          if (Recorder == null) break;
          Record("fell", h.Kingdom).With("id", h.Id).With("class", h.Title).With("level", h.Level).With("by", by).With("by level", source is Unit u ? LevelOf(u) : 0)
            .With("doing", h.Bounty != null ? "Bounty" : h.Party != null ? "Party" : h.Retreating ? "Retreating" : h.Goal?.Kind.ToString())
            .With("monsters near", Monsters.FindAll(o => !o.Dead && o.Distance(h) < 200).Count).With("heroes near", Heroes.FindAll(o => o != h && !o.Dead && !o.Inside && o.Distance(h) < 200).Count)
            .With("from keep", h.Distance(h.Kingdom.Keep)).With("purse", h.Gold).With("alive for", h.HiredAt < 0 ? -1 : Time - h.HiredAt).Write();
          break;
        case Building b:
          if (killer != null) TallyOf(killer.Type).BuildingsDestroyed++;
          Record("building lost", b.Kingdom)?.With("id", b.Id).With("building", b.Name).With("by", by).With("coffer", b.Coffer).Write();
          if (b.Coffer > 0) Add(b.Kingdom.Ledger.GoldLost, "In lost buildings", b.Coffer);
          break;
        case Townsman p:
          if (killer != null) TallyOf(killer.Type).TownsfolkKilled++;
          Add(p.Kingdom.Ledger.TownsfolkLost, p.Role.ToString());
          if (p.Carrying > 0) Add(p.Kingdom.Ledger.GoldLost, "Carried by a " + p.Role, p.Carrying);
          break;
        case Lair l:
          Record("lair destroyed")?.With("id", l.Id).With("lair", l.Name).With("by", by).With("counts", !l.Type.Town && !l.Type.Outbuilding).With("lairs left", LairsLeft).Write();
          break;
      }
    }
  }
}
