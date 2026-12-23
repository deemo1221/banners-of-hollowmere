using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  public struct Point
  {
    public float X, Y;
    public Point(float x, float y) { X = x; Y = y; }
    public float DistanceTo(float x, float y) => MathF.Sqrt((X - x) * (X - x) + (Y - y) * (Y - y));
  }

  /// <summary>Anything that stands on the map and has health.</summary>
  public abstract class Entity
  {
    public int Id;
    /// <summary>The kingdom it belongs to. Null for monsters and lairs.</summary>
    public Kingdom Kingdom;
    public float X, Y, Radius, Hp, MaxHp, Flash;
    public bool Dead;
    public abstract string Name { get; }

    public float Distance(Entity other) => MathF.Sqrt((other.X - X) * (other.X - X) + (other.Y - Y) * (other.Y - Y));
    public float Distance(float x, float y) => MathF.Sqrt((x - X) * (x - X) + (y - Y) * (y - Y));
    public float Distance(Point p) => Distance(p.X, p.Y);
    public float HpShare => MaxHp <= 0 ? 0 : Math.Max(0, Hp / MaxHp);
  }

  /// <summary>Anything that walks.</summary>
  public abstract class Unit : Entity
  {
    public float Range, AttackEvery = 1.1f, Cooldown, Speed, ThinkIn, Walked, LastAttack = -99, StunnedUntil;
    public int Facing = 1;
    public Entity Foe;
    public bool Moving;
    /// <summary>Indoors: cannot be seen or hurt.</summary>
    public bool Inside;
    public readonly List<LearnedSkill> Skills = new List<LearnedSkill>();
    /// <summary>Everything its skills, mutations and gear add up to.</summary>
    public Perks Perks = new Perks();
    /// <summary>One for each AfflictionKind.</summary>
    public readonly Affliction[] Afflictions = new Affliction[4];
    public float HasteUntil, ShieldUntil, ShieldCut, BuffUntil, BuffAttack, BuffCut;
    /// <summary>Heroes deal it this much more damage.</summary>
    public float MarkedUntil, MarkedBy;
    public float RotOwed;

    /// <summary>How strongly it suffers from something right now, 0 when it does not.</summary>
    public float Suffers(AfflictionKind kind, float now) => Afflictions[(int)kind].Until > now ? Afflictions[(int)kind].Value : 0;
  }

  /// <summary>Rot hurts over time, wither weakens attacks, frailty raises damage taken, and chill slows.</summary>
  public enum AfflictionKind { Rot, Wither, Frailty, Chill }

  public struct Affliction { public float Value, Until; public Entity Source; }

  public sealed class LearnedSkill { public Skill Skill; public float Cooldown; }

  public enum GoalKind { Wander, Explore, Defend, Bounty, Lair, Watch, Shop, Follow, Party, Tavern, Rob }

  public sealed class Goal
  {
    public float X, Y;
    public GoalKind Kind;
    /// <summary>The monster or lair this trip is about, if any.</summary>
    public Entity About;
    /// <summary>What it means to buy there.</summary>
    public ItemType Item;
    /// <summary>Thieves only: how often it chased a tax collector who had walked on.</summary>
    public int Tries;
  }

  public sealed class Hero : Unit
  {
    public string FullName;
    public HeroClass Class;
    public Subclass Subclass;
    public Personality Personality;
    public Building Home;
    public readonly Dictionary<string, int> Stats = new Dictionary<string, int>();
    public int Level = 1, Kills;
    public float Xp, Gold, Earned;
    public Goal Goal;
    public Bounty Bounty;
    public float BountySharedWith, BountyRecheckAt;
    public readonly Dictionary<int, Shunned> ShunnedBounties = new Dictionary<int, Shunned>();
    public string Thought = "";
    public float ThoughtFor, HealIn = 2, LoafUntil, LoafAgainAt, HoldUntil, Gut = 1, GutUntil;
    public float FearFor, FearX, FearY;
    public bool Retreating, DecidedToRetreat;
    public float NextRetreatRoll;
    public ItemType Weapon, Armor, Shield;
    public readonly List<ItemType> Rings = new List<ItemType>();
    /// <summary>Consumables carried, by item key.</summary>
    public readonly Dictionary<string, int> Pack = new Dictionary<string, int>();
    public float MightFor, Might, ItemIn, BlastIn = 2, GutError = 1;
    public Entity SizedUp;
    /// <summary>Until then it cannot die, and until then it heals from the damage it deals.</summary>
    public float DeathlessUntil, BloodUntil;
    // class signatures
    public int Momentum, Attacks;
    public float SignatureIn, CalmFor, SummonIn = 4, MutateIn = -1, FormIn, WeaponSwapIn;
    /// <summary>Thieves only: the crossbow is out instead of the knife.</summary>
    public bool Bow;
    public BeastForm Form;
    public readonly List<Mutation> Mutations = new List<Mutation>();
    /// <summary>The Deepcallers who changed this hero, one entry for each mutation they gave.</summary>
    public readonly List<Hero> MutatedBy = new List<Hero>();
    // friends and rivals
    /// <summary>What it thinks of each hero it has met, by id, from -100 to 100. The other may see it differently.</summary>
    public readonly Dictionary<int, float> Bonds = new Dictionary<int, float>();
    /// <summary>A friend it tags along with on a hunt.</summary>
    public Hero Following;
    public float FollowUntil;
    public Party Party;
    public Hero Brawling;
    public float BrawlLeft, BrawlAgainAt;
    public bool BrawlToDeath;
    // loyalty
    /// <summary>The loyalty it was hired with, and how it has moved since.</summary>
    public float LoyaltyBase, LoyaltyDrift;
    public Building Tavern;
    public float DrinkLeft, DrinkTime, DrinkAgainAt, RobAgainAt, Drank, Stolen;
    public override string Name => FullName;
    public string Title => Subclass != null ? Subclass.Name : Class.Name;
  }

  public enum PartyState { InTown, Gathering, Out }

  /// <summary>Up to four heroes who set out from the Guild Hall together and follow their leader.</summary>
  public sealed class Party
  {
    public int Id, Trips;
    public string Name;
    public Hero Leader;
    public readonly List<Hero> Members = new List<Hero>();
    public PartyState State;
    /// <summary>Seconds left of the current state.</summary>
    public float Left;
    /// <summary>The name at the start of a sentence.</summary>
    public string Title => char.ToUpperInvariant(Name[0]) + Name.Substring(1);
  }

  public enum BeastForm { None, Bear, Panther }

  /// <summary>A beast or skeleton. It fights beside its owner until one of them falls.</summary>
  public sealed class Pet : Unit
  {
    public PetType Type;
    public Hero Owner;
    public float Attack;
    public override string Name => Type.Name;
  }

  /// <summary>Where a monster fell. Gravebinders raise skeletons from these.</summary>
  public sealed class Corpse { public float X, Y, Until; public MonsterType Type; }

  /// <summary>A god power at work: on its way down, or lasting on the ground.</summary>
  public sealed class PowerAtWork
  {
    public PowerType Type;
    public Kingdom Kingdom;
    public float X, Y, StartsAt, EndsAt, NextTick;
  }

  public struct Shunned { public float Until; public int Reward; }

  public enum TownRole { Peasant, Guard, Collector }

  public sealed class Townsman : Unit
  {
    public string FirstName;
    public TownRole Role;
    /// <summary>The watchtower a guard belongs to. Null for Keep guards.</summary>
    public Building Post;
    public Building Job, Working;
    public Point? Goal;
    public float WaitFor;
    public int Carrying;
    public override string Name => FirstName;
  }

  public sealed class Monster : Unit
  {
    public MonsterType Type;
    public Lair Home;
    public int Level = 1;
    public float Xp, Strength = 1, Threat, CalmFor, FleeFor, HauntFor, IgnoreUntil, LeashLength, HealIn = 2, HitAt = -99, MadUntil, SteadyUntil;
    /// <summary>Hexes piled on it. The third one bursts.</summary>
    public int Hexes;
    public bool Raiding, Risen, Roams, RoleChosen;
    public Building Hunting;
    public Entity Ignoring;
    public Unit HitBy;
    public Point? Goal, ChaseStart;
    public override string Name => Type.Name;
  }

  public sealed class Lair : Entity
  {
    public LairType Type;
    public float SpawnIn, EventIn;
    /// <summary>Far lairs do not raid before this time.</summary>
    public float CalmUntil;
    public override string Name => Type.Name;
  }

  public enum WorkKind { KeepTier, Archers, ShopTier, Temple }

  public sealed class WorkOrder
  {
    public WorkKind Kind;
    public float Work, Progress;
  }

  public sealed class Building : Entity
  {
    public BuildingType Type;
    public bool Done, Ruin, Armed;
    public float Progress, Coffer, TaxClock, Cooldown, HurtAt = -999, BurnFor;
    public Unit BurnedBy;
    public int Training;
    public float TrainingLeft;
    public WorkOrder Order;
    /// <summary>Temples only: each level opens a god power, and each power has its own time to be ready again.</summary>
    public int TempleLevel = 1;
    public readonly float[] PowerReadyAt = new float[4];
    public override string Name => Type.Name;
    public bool Standing => Done && !Ruin && !Dead;
  }

  public sealed class Projectile
  {
    public float X, Y, Speed, Damage, Splash;
    public Entity Target, Source;
    public bool Magic, Dead;
    /// <summary>The skill it was fired with, if any: its extra effects land with it.</summary>
    public Ability Ability;
  }

  public sealed class Bounty
  {
    public int Id, Reward;
    public Kingdom Kingdom;
    /// <summary>A monster or lair. Null when the bounty is to scout a spot.</summary>
    public Entity Target;
    public float X, Y, PostedAt;
    public bool Done;
    public float AtX => Target != null ? Target.X : X;
    public float AtY => Target != null ? Target.Y : Y;
  }

  public enum EventKind { Text, Log, Toast, Sound, Puff, Burst }

  /// <summary>Something the screen or speakers should show once. The rules never read these back.</summary>
  public struct GameEvent
  {
    public EventKind Kind;
    public float X, Y, Radius;
    public string Text, Color;
    /// <summary>Who should see it. Null means everybody.</summary>
    public Kingdom For;
  }
}
