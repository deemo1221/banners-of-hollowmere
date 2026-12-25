using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Running totals for balancing. The rules only add to them and never read them, so they can't change how a game goes. They are saved with the game.

  /// <summary>What happened to the monsters of this game.</summary>
  public sealed class WorldTally
  {
    public int Ticks;
    /// <summary>By name.</summary>
    public readonly Dictionary<string, MonsterTally> Monsters = new Dictionary<string, MonsterTally>();
  }

  public sealed class MonsterTally
  {
    /// <summary>Hatched as this kind, and turned into it later.</summary>
    public int Hatched, Evolved;
    public int Killed, HeroesKilled, TownsfolkKilled, BuildingsDestroyed;
    public float Seconds, DamageToHeroes, DamageToTown;
    public readonly Dictionary<string, int> KilledBy = new Dictionary<string, int>();
    public readonly Dictionary<int, int> KilledAtLevel = new Dictionary<int, int>();
  }

  /// <summary>One kingdom's gold and heroes.</summary>
  public sealed class Ledger
  {
    /// <summary>The treasury, by where the gold came from and what it was spent on.</summary>
    public readonly Dictionary<string, float> GoldIn = new Dictionary<string, float>(), GoldOut = new Dictionary<string, float>();
    /// <summary>What went into the town's coffers, by where it came from, and what was lost before it reached the Keep.</summary>
    public readonly Dictionary<string, float> Coffers = new Dictionary<string, float>(), GoldLost = new Dictionary<string, float>();
    public readonly Dictionary<string, int> TownsfolkLost = new Dictionary<string, int>();
    public float GodPowerDamage;
    /// <summary>By the name of the class, or of the subclass once a hero has one.</summary>
    public readonly Dictionary<string, ClassTally> Classes = new Dictionary<string, ClassTally>();
  }

  public sealed class ClassTally
  {
    /// <summary>The class a subclass belongs to.</summary>
    public string Class;
    public int Hired, Fallen;
    /// <summary>Hero-seconds, and the gold in their purses added up every second. One divided by the other is the average purse.</summary>
    public float Seconds, PurseSeconds;
    public float Healing, MinionDamage, GuildCut, Drank, HealingFees, PurseLost;
    /// <summary>Hoarding: seconds with 100 gold or more in the purse, by why it isn't being spent. Gold is counted before the guild's cut.</summary>
    public readonly Dictionary<string, float> Doing = new Dictionary<string, float>(), Hoarding = new Dictionary<string, float>(), Xp = new Dictionary<string, float>(), Gold = new Dictionary<string, float>(),
      SpentOn = new Dictionary<string, float>(), DamageTo = new Dictionary<string, float>(), DamageFrom = new Dictionary<string, float>();
    public readonly Dictionary<string, int> Bought = new Dictionary<string, int>(), Kills = new Dictionary<string, int>(), KilledBy = new Dictionary<string, int>();
    /// <summary>Hero-seconds spent at each level, how many heroes reached it, and how long after being hired, added up.</summary>
    public readonly Dictionary<int, float> SecondsAtLevel = new Dictionary<int, float>(), SecondsToReach = new Dictionary<int, float>();
    public readonly Dictionary<int, int> Reached = new Dictionary<int, int>();
  }
}
