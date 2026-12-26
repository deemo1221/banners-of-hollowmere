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
    /// <summary>Gives off no light at night.</summary>
    public bool Unlit;
  }

  /// <summary>How many of a decoration a town has: the first one at so many houses, then one more for every few houses.</summary>
  public sealed class DecorationPlan
  {
    public int FirstAt, OneMorePer, Most;
    public bool AtTheEdge;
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
    /// <summary>What a hit is multiplied by, because heroes act less often than their numbers were made for.</summary>
    public float Heft = 1;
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
    public float Lair, Prey, Scout, Patrol, Places, Lazy;
    /// <summary>Biggest prey it hunts, as a share of its own strength.</summary>
    public float PreyMax = 1;
    public float Help, Retreat, Wealth = 1, LikesHunts, LikesScouting;
    /// <summary>Walks the town's edge when it stays home.</summary>
    public bool Watch;
    /// <summary>May leave even while the town is short of defenders.</summary>
    public bool Free;
    /// <summary>Leaves monsters near a lair alone.</summary>
    public bool Loner;
    /// <summary>Leaves a rival raiding the town to others once enough heroes are on them. Everyone does that with monsters.</summary>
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
    /// <summary>Weapons, armor and shields: how much of a hero's Strength it takes to carry.</summary>
    public int Weight;
  }

  /// <summary>How many heroes an even fight takes. Swarm: one hero beats five or more. Group: one beats three to five. Solo: one beats one or two. Party: two to four beat one. MultiParty: four to eight. Raid: more.</summary>
  public enum MonsterCategory { Swarm, Group, Solo, Party, MultiParty, Raid }

  public sealed class MonsterType
  {
    public MonsterCategory Category;
    /// <summary>How many heroes of the same level it takes to beat one: .25 is one hero for four of them. Attacks on the town are sized with it.</summary>
    public float HeroesNeeded = 1;
    public string Key, Name, Family, Behaviour, EvolvesTo, Sprite;
    public float Hp, Attack, Range, Cooldown, Speed, Radius, Xp, Loot, Threat, Armor, MagicResist, Dodge, Regen, RegenInCombat, Heal, RiseChance, Leash, SpriteSize;
    public int EvolveLevel;
    /// <summary>As for heroes: what a hit is multiplied by.</summary>
    public float Heft = 1;
    /// <summary>Its scores at level 1. They set how often it acts, how much mana it holds and how fast that comes back.</summary>
    public int Dex = 10, Int = 10, Wis = 10;
    public bool Magic, Leader;
    /// <summary>Slaying it pays like destroying a lair.</summary>
    public bool Spoils;

    public MonsterType Copy() => (MonsterType)MemberwiseClone();
  }

  public readonly struct SpawnChance
  {
    public readonly string Monster;
    public readonly float Weight;
    public SpawnChance(string monster, float weight) { Monster = monster; Weight = weight; }
  }

  /// <summary>What a lair is for on the map. These are starting points, and a lair may do some things its own way.
  /// MajorFoe: the main enemy, with big attacks on the town and few wandering bands. Harasser: small attacks on the town at uneven times, and bands that take a party of heroes.
  /// Roamer: many bands, so the wilds are full of danger. Nuisance: small trouble in town.</summary>
  public enum LairRole { None, MajorFoe, Harasser, Roamer, Nuisance }

  public sealed class LairType
  {
    public string Key, Name;
    public float Hp, Threat, Radius, SpawnEvery, Armor, MagicResist, RingMin, RingMax, SpriteWidth;
    public int Cap;
    public bool Invulnerable, Town;
    public LairRole Role;
    /// <summary>It takes part in the big attacks on the town. See World.Attacks.cs.</summary>
    public bool BigAttacks;
    /// <summary>A hut, watchtower or totem of a gnarling village. It does not count as a lair to destroy.</summary>
    public bool Outbuilding;
    public SpawnChance[] Monsters;
  }

  /// <summary>One size of gnarling village.</summary>
  public sealed class VillageSize
  {
    /// <summary>Seat is the Warchief's own building, the one that has to fall.</summary>
    public string Name, Seat;
    public int Cap;
    public float SpawnRate, Hp;
    /// <summary>The outbuildings that go up when it reaches this size.</summary>
    public string[] Adds;
    public SpawnChance[] Monsters;
  }

  /// <summary>Somewhere in the wilds worth a visit.</summary>
  public sealed class PlaceType
  {
    public string Key, Name, Description, Says;
    /// <summary>Weight is how common it is. Hamlets are placed on their own.</summary>
    public float Radius, Weight;
  }

  /// <summary>What a monster family's numbers are multiplied by in deep night.</summary>
  public sealed class NightHabits
  {
    /// <summary>Notice is how far away it spots heroes. Spawns is how fast its lairs send out more.</summary>
    public float Attack = 1, Speed = 1, Notice = 1, Spawns = 1;
  }

  /// <summary>A kind of monster that roams on its own instead of living in a lair.</summary>
  public sealed class Wanderer
  {
    public string Monster;
    public float Weight;
    public int Fewest, Most;
    /// <summary>The most that may be alive at once. 0 is no limit.</summary>
    public int AtOnce;
    /// <summary>Regions where it is more common.</summary>
    public Dictionary<string, float> Favourite;
  }

  public sealed class Region
  {
    public string Key, Name, Description, Ground;
    public float Power;
    public int TreeCount;
    public string[] Lairs, FarLairs, Blotches, Sand, Specks;
    public int[] Fog;
  }
}
