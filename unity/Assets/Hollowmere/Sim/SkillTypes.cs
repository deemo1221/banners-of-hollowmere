// The shapes of the skill, mutation, pet and god power tables in GameData.g.cs.
namespace Hollowmere.Sim
{
  /// <summary>Lasting changes to a unit's numbers. Skills, mutations and gear all give these, and a unit's own Perks is all of them together.</summary>
  public sealed class Perks
  {
    // these multiply
    public float Attack = 1, Hp = 1, Speed = 1, Heal = 1;
    /// <summary>Time between attacks.</summary>
    public float Interval = 1;
    // these add up
    public float FlatAttack, FlatHp, Range, Armor, MagicResist, Dodge, LifeSteal, Crit, Regen, Nerve, Vision;
    public int MainStat, Con, Dex, AllStats;
    /// <summary>These strengthen a class's own signature.</summary>
    public float Backstab, Momentum, HexBlast, Mark, Radiance, Tide, Guard, Madness, Summons, Affliction, BeastForm;
    /// <summary>Health that each hit of a Tidecaller restores at high tide, on top of its share of the damage.</summary>
    public float TideHeal;
    /// <summary>A ring that blasts the wearer's target.</summary>
    public ItemType Blast;

    public void Add(Perks p)
    {
      Attack *= p.Attack; Hp *= p.Hp; Speed *= p.Speed; Heal *= p.Heal; Interval *= p.Interval;
      FlatAttack += p.FlatAttack; FlatHp += p.FlatHp; Range += p.Range; Armor += p.Armor; MagicResist += p.MagicResist; Dodge += p.Dodge; LifeSteal += p.LifeSteal; Crit += p.Crit;
      Regen += p.Regen; Nerve += p.Nerve; Vision += p.Vision;
      MainStat += p.MainStat; Con += p.Con; Dex += p.Dex; AllStats += p.AllStats;
      Backstab += p.Backstab; Momentum += p.Momentum; HexBlast += p.HexBlast; Mark += p.Mark; Radiance += p.Radiance; Tide += p.Tide; Guard += p.Guard;
      Madness += p.Madness; Summons += p.Summons; Affliction += p.Affliction; BeastForm += p.BeastForm; TideHeal += p.TideHeal;
      Blast = p.Blast ?? Blast;
    }

    /// <summary>Half of what these numbers add. The ring's blast is not shared.</summary>
    public Perks Halved() => new Perks
    {
      Attack = Half(Attack), Hp = Half(Hp), Speed = Half(Speed), Heal = Half(Heal), Interval = Half(Interval),
      FlatAttack = FlatAttack / 2, FlatHp = FlatHp / 2, Range = Range / 2, Armor = Armor / 2, MagicResist = MagicResist / 2, Dodge = Dodge / 2, LifeSteal = LifeSteal / 2, Crit = Crit / 2, Regen = Regen / 2, Nerve = Nerve / 2
    };
    static float Half(float factor) => 1 + (factor - 1) / 2;

    public void Add(ItemType i)
    {
      if (i == null) return;
      FlatAttack += i.Attack; FlatHp += i.Hp; Speed *= i.Speed;
      Armor += i.Armor; MagicResist += i.MagicResist; Dodge += i.Dodge; Crit += i.Crit; Regen += i.Regen; LifeSteal += i.LifeSteal;
      MainStat += i.MainStat; Con += i.Con; Dex += i.Dex; AllStats += i.AllStats;
      if (i.BlastEvery > 0) Blast = i;
    }
  }

  /// <summary>Something a hero or monster learned: either a passive or an ability it uses by itself.</summary>
  public sealed class Skill
  {
    public string Name, Description, Color;
    /// <summary>What is drawn when it is used, by the browser game's names, such as "slash" or "cloud". Null leaves it to the kind of ability, see MapView.Skills.cs.</summary>
    public string Picture;
    public float PictureSize = 1;
    public Perks Passive;
    public Ability Ability;
  }

  public enum AbilityKind
  {
    /// <summary>One hard hit.</summary>
    Strike,
    /// <summary>Hits everything around the unit, or around its foe.</summary>
    Area,
    /// <summary>Puts afflictions on everything around the foe.</summary>
    Curse,
    /// <summary>Shots at several foes at once.</summary>
    Volley,
    HealSelf, Shield,
    /// <summary>Friends nearby hit harder or take less damage.</summary>
    Buff,
    HealGroup,
    /// <summary>Fully heals a friend about to fall.</summary>
    Save,
    /// <summary>Monsters nearby turn on this unit.</summary>
    Taunt,
    /// <summary>Jumps away from a foe that gets close.</summary>
    Leap,
    /// <summary>Has rules of its own, found by the skill's name in World.TrySpecial.</summary>
    Special
  }

  public sealed class Ability
  {
    public AbilityKind Kind;
    /// <summary>What it costs. A unit that can't hold this much pays with all its mana when full. A hero's emergency skills, which wait for low health, are free. A utility skill works between actions. Every other skill takes one.</summary>
    public float Mana;
    public bool Utility;
    public bool AtFoe;
    /// <summary>Seconds between uses. Power is a multiple of the unit's own damage.</summary>
    public float Every, Radius, Power, Stun, Lasts, DamageCut, AttackUp, HealAmount;
    /// <summary>HealSelf and Shield wait until health is below this share. Heals is a share of full health.</summary>
    public float Below, Heals;
    public int Shots;
    public float Rot, Wither, Frailty, Chill;
    /// <summary>Extra effects on whatever a strike, area or volley hits.</summary>
    public float KnockBack, Slow, EffectLasts, Bleed, Expose, Daze, Fear;
    /// <summary>Extra damage to foes below 30% health.</summary>
    public float Finisher;

    public Ability Copy() => (Ability)MemberwiseClone();
  }

  /// <summary>A lasting change the Deepcallers' god makes to a hero's body.</summary>
  public sealed class Mutation
  {
    public string Key, Name, Says;
    /// <summary>Strong is what an Abyssal Maw gives its allies.</summary>
    public Skill Skill, Strong;
  }

  /// <summary>A beast or skeleton that fights beside the hero who called it.</summary>
  public sealed class PetType
  {
    public string Key, Name;
    public float Hp, HpPerLevel, Attack, AttackPerLevel, Cooldown, Speed, Range, Radius, Armor, MagicResist, SpriteSize;
  }

  public enum PowerTarget { Ground, Hero, Monster }

  /// <summary>A spell the player casts through a temple.</summary>
  public sealed class PowerType
  {
    public string Key, Name, Description, Temple, Color;
    /// <summary>The temple level it needs.</summary>
    public int Level, Cost;
    public float Every, Radius, Delay;
    public PowerTarget Target;
    public bool ReachesFog;
  }
}
