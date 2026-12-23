using System.Collections.Generic;

// The shapes of the tables in GameData.g.cs.
namespace Hollowmere.Sim
{
  public sealed class BuildingType
  {
    public string Key, Name, Description, Hero, Faith;
    public int Cost, KeepTier = 1;
    public float Radius, Hp, Tax, SpriteWidth;
    public bool Shop, Decoration;
  }

  public sealed class FaithType
  {
    public string Key, Name, Description;
    public string[] Temples;
  }

  public sealed class HeroClass
  {
    public string Key, Name, MainStat;
    /// <summary>What only this class can do.</summary>
    public string Signature, SignatureText;
    public int Cost;
    public float Hp, Attack, Range, Cooldown, Speed, Armor, MagicResist, Greed, Nerve, Vision, Heal, Splash;
    public bool Magic;
    public string[] StatOrder, PrimaryStats;
    public Subclass[] Subclasses;
    /// <summary>How loyal its heroes start out, 0 to 1.</summary>
    public float Loyalty = .5f;
    public Habits Habits;
  }

  public sealed class Subclass
  {
    public string Name, Stat, Description;
    public float Hp = 1, Attack = 1, Cooldown = 1, Heal = 1, Splash = 1, Range, DamageCut, Nerve;
    /// <summary>Thieves only: they fight differently with the knife and the crossbow.</summary>
    public float KnifeAttack = 1, BowAttack = 1, BowRange, BowCooldown = 1.15f;
    public bool TwoTargets, HealsAll;
  }

  /// <summary>What a class likes to do. Classes without their own habits yet use the general ones, so new per-class AI only needs new numbers here.</summary>
  public sealed class Habits
  {
    /// <summary>How dangerous foes look: below 1 takes on bigger ones.</summary>
    public float Fear = 1, BountyFear = 1;
    /// <summary>How far away it notices a raid on the town.</summary>
    public float Duty = 1;
    /// <summary>Chance per decision to go and do each thing.</summary>
    public float Lair, Prey, Scout, Patrol, Lazy;
    /// <summary>Biggest prey it hunts, as a share of its own strength.</summary>
    public float PreyMax = 1;
    public float Help, Retreat, Wealth = 1, LikesHunts, LikesScouting;
    /// <summary>Walks the town's edge when it stays home.</summary>
    public bool Watch;
    /// <summary>May leave even while the town is short of defenders.</summary>
    public bool Free;
    /// <summary>Leaves monsters near a lair alone.</summary>
    public bool Loner;
    /// <summary>Leaves a raider to others once enough heroes are on it.</summary>
    public bool Cover;
    /// <summary>How readily it joins parties, tags along with friends, and stops at the Tavern.</summary>
    public float Party = 1, Follow = 1, Tavern = 1;
  }

  public sealed class Personality
  {
    public string Key;
    public float Flee, Retreat, Roam, LikesHunts, LikesScouting;
    public float Hunt = 1, Aggro = 1, Duty = 1, Slow = 1, Greed = 1, ThiefWeight = 1;
    /// <summary>Shopping: share of its gold it will spend. PotionCare: odds of winning above which it saves a potion.</summary>
    public float Shopping = 1, PotionCare = 1;
    public int PotionsCarried = 2;
    public bool Pack;
    public float Loyalty, Party = 1;
    /// <summary>How it warms to (above 0) or sours on other personalities. The empty key is everyone else.</summary>
    public Dictionary<string, int> GetsOn;
  }

  /// <summary>Something a shop sells: gear for a slot ("wpn", "arm", "off" or "ring"), or a consumable with a use.</summary>
  public sealed class ItemType
  {
    public string Key, Name, Description, Shop, Slot, Use;
    public int Tier, Price, ResearchCost;
    public float Power, Attack, Armor, MagicResist, Hp, Dodge, Crit, Regen, LifeSteal, Speed = 1;
    public int MainStat, Con, Dex, AllStats;
    /// <summary>A ring that blasts the wearer's target every so many seconds.</summary>
    public float BlastEvery, BlastRadius, BlastPower;
  }

  public sealed class MonsterType
  {
    public string Key, Name, Family, Behaviour, EvolvesTo, Sprite;
    public float Hp, Attack, Range, Cooldown, Speed, Radius, Xp, Loot, Threat, Armor, MagicResist, Dodge, Regen, RegenInCombat, Heal, RiseChance, Leash, SpriteSize;
    public int EvolveLevel;
    public bool Magic, Leader;
  }

  public readonly struct SpawnChance
  {
    public readonly string Monster;
    public readonly float Weight;
    public SpawnChance(string monster, float weight) { Monster = monster; Weight = weight; }
  }

  public sealed class LairType
  {
    public string Key, Name;
    public float Hp, Threat, Radius, SpawnEvery, Armor, MagicResist, RingMin, RingMax, SpriteWidth;
    public int Cap;
    public bool Invulnerable, Town;
    public SpawnChance[] Monsters;
  }

  public sealed class Region
  {
    public string Key, Name, Description, Ground, Tree;
    public float Power;
    public int TreeCount;
    public string[] Lairs, FarLairs, Blotches, Sand, Specks, Leaves;
    public int[] Fog;
  }
}
