using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  /// <summary>The story of one kingdom's game, for the end screen. It is put together from the tallies and only reads them.</summary>
  public sealed class Epilogue
  {
    /// <summary>One kind of monster. Slain counts everyone's kills on the map, ByHeroes only those of this kingdom's heroes, and HeroesKilled only this kingdom's heroes.</summary>
    public sealed class MonsterRow { public string Name; public MonsterType Type; public int Slain, ByHeroes, HeroesKilled; }

    /// <summary>One hero class. Heroes with a subclass count for the class they came from.</summary>
    public sealed class ClassRow { public HeroClass Class; public int Hired, Fallen, Kills; }

    public sealed class HeroRow
    {
      public Hero Hero;
      /// <summary>What became of them, such as "Slain by a Cave Troll (level 3)", or "Survived".</summary>
      public string Fate;
      /// <summary>The day they fell on, or 0 if they lived or nobody wrote it down.</summary>
      public int Day;
    }

    /// <summary>Something worth telling. The monster, item or hero it is about can lend it a picture.</summary>
    public sealed class Tale { public string Title, About, Detail; public MonsterType Monster; public ItemType Item; public HeroClass Class; public Hero Hero; }

    public readonly List<MonsterRow> Monsters = new List<MonsterRow>();
    public readonly List<ClassRow> Classes = new List<ClassRow>();
    public readonly List<HeroRow> Heroes = new List<HeroRow>();
    public readonly List<Tale> Tales = new List<Tale>();
    public int MonstersSlain, SlainByHeroes, LairsDestroyed, SpentInShops, TownsfolkLost;

    /// <summary>The kind of monster that killed the most of this kingdom's heroes, or null if none killed any.</summary>
    public MonsterRow Scariest => Most(Monsters, m => m.HeroesKilled);

    public Epilogue(World world, Kingdom kingdom)
    {
      foreach (var h in kingdom.Roll) Heroes.Add(RowOf(world, kingdom, h));
      Heroes.Sort((a, b) => First(b.Hero.Kills - a.Hero.Kills, b.Hero.Level - a.Hero.Level, string.CompareOrdinal(a.Hero.Name, b.Hero.Name), a.Hero.Id - b.Hero.Id));
      CountMonsters(world, kingdom);
      CountClasses(kingdom);
      foreach (var l in world.Lairs) if (l.Dead && !l.Type.Town && !l.Type.Outbuilding) LairsDestroyed++;
      LairsDestroyed = Math.Max(LairsDestroyed, world.Region.Lairs.Length + world.Region.FarLairs.Length - world.LairsLeft);
      foreach (int n in kingdom.Ledger.TownsfolkLost.Values) TownsfolkLost += n;
      Tell(world, kingdom);
    }

    /// <summary>The first of these that isn't a draw.</summary>
    static int First(params int[] orders) { foreach (int o in orders) if (o != 0) return o; return 0; }

    /// <summary>The one with the highest score above 0, or null. The first one wins a draw.</summary>
    static T Most<T>(IEnumerable<T> all, Func<T, float> score) where T : class
    {
      T best = null;
      float most = 0;
      foreach (var one in all) { float s = score(one); if (s > most) { most = s; best = one; } }
      return best;
    }

    // ---------- the lists ----------

    static HeroRow RowOf(World world, Kingdom kingdom, Hero h)
    {
      var row = new HeroRow { Hero = h, Fate = "Survived" };
      if (!h.Dead) return row;
      row.Fate = h.Fate;
      if (row.Fate != null) { row.Day = World.DayAt(h.FellAt); return row; }
      // fell in a save from before heroes kept their own fate. The gravestone still tells it
      var grave = kingdom.Unburied.Find(Theirs);
      foreach (var l in world.Lairs) grave = grave ?? l.Buried.Find(Theirs);
      row.Fate = grave?.Cause ?? "Fallen";
      row.Day = grave?.Day ?? 0;
      return row;

      bool Theirs(Grave g) => g.Name == h.Name && g.Title == h.Title && g.Level == h.Level;
    }

    void CountMonsters(World world, Kingdom kingdom)
    {
      var rows = new Dictionary<string, MonsterRow>();
      foreach (var type in GameData.Monsters.Values) if (!rows.ContainsKey(type.Name)) rows[type.Name] = new MonsterRow { Name = type.Name, Type = type };
      foreach (var t in world.Tally.Monsters) if (rows.TryGetValue(t.Key, out var row)) row.Slain = t.Value.Killed;
      foreach (var c in kingdom.Ledger.Classes.Values)
      {
        foreach (var kill in c.Kills) if (rows.TryGetValue(kill.Key, out var row)) row.ByHeroes += kill.Value;
        foreach (var death in c.KilledBy) if (rows.TryGetValue(death.Key, out var row)) row.HeroesKilled += death.Value;
      }
      foreach (var row in rows.Values)
      {
        if (row.Slain == 0 && row.HeroesKilled == 0) continue;
        Monsters.Add(row);
        MonstersSlain += row.Slain;
        SlainByHeroes += row.ByHeroes;
      }
      Monsters.Sort((a, b) => First(b.Slain - a.Slain, b.HeroesKilled - a.HeroesKilled, string.CompareOrdinal(a.Name, b.Name)));
    }

    void CountClasses(Kingdom kingdom)
    {
      var rows = new Dictionary<string, ClassRow>();
      foreach (var h in kingdom.Roll)
      {
        if (!rows.TryGetValue(h.Class.Name, out var row)) rows[h.Class.Name] = row = new ClassRow { Class = h.Class };
        row.Hired++;
        row.Kills += h.Kills;
        if (h.Fell) row.Fallen++;
      }
      Classes.AddRange(rows.Values);
      Classes.Sort((a, b) => First(b.Fallen - a.Fallen, b.Hired - a.Hired, string.CompareOrdinal(a.Class.Name, b.Class.Name)));
    }

    // ---------- the tales ----------

    static string Times(int n, string one, string many) => n + " " + (n == 1 ? one : many);

    static string Lasted(float seconds) => seconds < 60 ? Times((int)seconds, "second", "seconds") : Times((int)(seconds / 60), "minute", "minutes");

    void Tell(World world, Kingdom kingdom)
    {
      var bought = new SortedDictionary<string, int>(StringComparer.Ordinal);
      var spent = new SortedDictionary<string, float>(StringComparer.Ordinal);
      var pastimes = new SortedDictionary<string, float>(StringComparer.Ordinal);
      float seconds = 0;
      foreach (var c in kingdom.Ledger.Classes.Values)
      {
        foreach (var b in c.Bought) { bought.TryGetValue(b.Key, out int n); bought[b.Key] = n + b.Value; }
        foreach (var s in c.SpentOn) { spent.TryGetValue(s.Key, out float n); spent[s.Key] = n + s.Value; }
        foreach (var d in c.Doing) { pastimes.TryGetValue(d.Key, out float n); pastimes[d.Key] = n + d.Value; seconds += d.Value; }
      }
      foreach (float gold in spent.Values) SpentInShops += (int)gold;

      if (Scariest is MonsterRow scary) Tales.Add(new Tale { Title = "Scariest monster", About = scary.Name, Detail = "killed " + Times(scary.HeroesKilled, "hero", "heroes"), Monster = scary.Type });
      if (Most(Monsters, m => m.Slain) is MonsterRow prey) Tales.Add(new Tale { Title = "Most slain monster", About = prey.Name, Detail = prey.Slain + " slain", Monster = prey.Type });
      if (Most(bought.Keys, k => bought[k]) is string popular) Tales.Add(new Tale { Title = "Most bought item", About = popular, Detail = bought[popular] + " bought", Item = ItemNamed(popular) });
      if (Most(spent.Keys, k => spent[k]) is string dear && !Tales.Exists(t => t.About == dear)) Tales.Add(new Tale { Title = "Most gold spent on", About = dear, Detail = (int)spent[dear] + " gold", Item = ItemNamed(dear) });
      if (Most(Classes, c => c.Fallen) is ClassRow risky) Tales.Add(new Tale { Title = "Deadliest job", About = risky.Class.Name, Detail = risky.Fallen + " of " + risky.Hired + " fell", Class = risky.Class });
      Praise("Highest level", h => h.Level, h => "level " + h.Level);
      Praise("Best earner", h => h.Earned, h => (int)h.Earned + " gold earned");
      Praise("Best tavern guest", h => h.Drank, h => (int)h.Drank + " gold on drinks");
      Praise("Stickiest fingers", h => h.Stolen, h => (int)h.Stolen + " gold stolen");
      // a short life scores high, and one of no length still counts
      Praise("Shortest career", h => h.Fell && h.HiredAt >= 0 && h.FellAt >= 0 ? 1 / (1 + h.FellAt - h.HiredAt) : 0, h => Lasted(h.FellAt - h.HiredAt));
      if (Most(pastimes.Keys, k => pastimes[k]) is string pastime) Tales.Add(new Tale { Title = "Heroes spent most time", About = Pastime(pastime), Detail = (int)Math.Round(100 * pastimes[pastime] / seconds) + "% of it" });

      void Praise(string title, Func<Hero, float> score, Func<Hero, string> detail)
      {
        if (Most(kingdom.Roll, score) is Hero h) Tales.Add(new Tale { Title = title, About = h.Name, Detail = detail(h), Hero = h });
      }
    }

    static ItemType ItemNamed(string name)
    {
      foreach (var i in GameData.Items.Values) if (i.Name == name) return i;
      return null;
    }

    /// <summary>World.Doing in words that fit a sentence.</summary>
    static string Pastime(string doing)
    {
      switch (doing)
      {
        case "Wander": return "Wandering";
        case "Explore": return "Exploring";
        case "Defend": return "Defending the town";
        case "Bounty": return "Chasing bounties";
        case "Lair": return "Marching on lairs";
        case "Watch": return "Watching a show";
        case "Shop": return "Shopping";
        case "Follow": return "Following friends";
        case "Party": return "Out with a party";
        case "Tavern": return "Walking to the tavern";
        case "Rob": return "Planning robberies";
        case "Place": return "Visiting the wilds";
        case "Healing": return "Healing at home";
        case "Idle": return "Standing around";
        default: return doing;
      }
    }
  }
}
