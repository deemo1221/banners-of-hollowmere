using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The subclasses of Sellswords, Stonewardens, Deepcallers, Thieves and Sun Friars.
  public sealed partial class World
  {
    // ---------- Sellswords ----------

    static int FullMomentum(Hero h) => (int)(5 + h.Perks.Momentum);

    /// <summary>The Momentum that goes into damage and speed. A Bulwark's goes into standing firm.</summary>
    static int Drive(Hero h) => Is(h, "Bulwark") ? 0 : h.Momentum;

    void GainMomentum(Hero h)
    {
      h.CalmFor = 0;
      if (h.Momentum >= FullMomentum(h)) return;
      h.Momentum++;
      Float(h.X, h.Y - 34, "Momentum " + h.Momentum, "#ff8a5a");
    }

    void FlowingBlade(Hero h, Entity foe)
    {
      if (h.Streak % 3 == 0) GainMomentum(h);
      if (Knows(h, "Sunder")) Affect(foe, EffectKind.Frailty, Math.Min(.2f, .04f * h.Streak), 4, h);
      bool full = h.Momentum >= FullMomentum(h), storm = Knows(h, "Bladestorm");
      if (full || storm) HitAround(h, h.X, h.Y, storm ? 75 : 45, Blow(h) * (!storm ? .4f : full ? .7f : .3f), foe);
    }

    /// <summary>Only blows from arm's length can be parried.</summary>
    bool Parries(Hero h, Entity source)
    {
      if (!(source is Unit u) || u.Dead || !Melee(u) || h.StunnedUntil > Time || !Knows(h, "Parry") || !Ready(h, "Parry", 5)) return false;
      Float(h.X, h.Y - 30, "Parry!", "#ffd0c0");
      h.LastAttack = Time;
      Hit(source, DamageOf(h) * 1.2f, h);
      return true;
    }

    /// <summary>A Bulwark builds Momentum from the hits it takes.</summary>
    void TakeItIn(Hero h, Unit attacker)
    {
      h.HitsTaken++;
      if (h.HitsTaken % 3 == 0)
      {
        GainMomentum(h);
        if (Knows(h, "Bulwark Slam") && Ready(h, "Bulwark Slam", 3))
        {
          Burst(h.X, h.Y, 60, "#ffe28a");
          foreach (var o in HitAround(h, h.X, h.Y, 60, Blow(h) * .6f)) Affect(o, EffectKind.Chill, .4f, 2, h);
        }
      }
      if (h.HitsTaken % 4 != 0 || attacker == null || attacker.Dead || h.Distance(attacker) > 60 || !Knows(h, "Shove Back")) return;
      if (!(attacker is Monster big && Heavy(big))) Push(attacker, h.X, h.Y, 25);
      Stun(attacker, .8f, h);
    }

    /// <summary>The share of damage each stack of a Bulwark's Momentum takes off.</summary>
    static float Firmness(Hero h) => h.HpShare < .5f && Knows(h, "Brace") ? .08f : .04f;

    void UpdateBulwark(Hero h)
    {
      if (Knows(h, "Cover the Retreat"))
        foreach (var m in Monsters) if (m.Foe is Hero o && o != h && (o.Retreating || o.FearFor > 0) && o.Distance(h) < 120 && Friendly(o.Kingdom, h.Kingdom) && Fair(m, h)) m.Foe = h;
      if (h.Momentum < FullMomentum(h) || !Knows(h, "Break the Wave") || Running(h, "Break the Wave") || !FoesOf(h).Exists(o => o is Unit && o.Distance(h) < 60)) return;
      SetTimer(h, "Break the Wave", 12);
      int stacks = h.Momentum;
      float damage = DamageOf(h) * .4f * stacks;
      h.Momentum = 0;
      h.LastAttack = Time;
      Burst(h.X, h.Y, 90, "#ffe28a");
      Float(h.X, h.Y - 34, "Break the Wave", HeroSkillColor);
      foreach (var o in HitAround(h, h.X, h.Y, 90, damage)) if (o is Unit u && !u.Dead && !(u is Monster big && Heavy(big))) Push(u, h.X, h.Y, 40);
      Mend(h, h.MaxHp * .04f * stacks, h);
    }

    // ---------- Stonewardens ----------

    const string Shell = "Bedrock Shell";

    /// <summary>The shell lasts through the fight and for eight seconds after.</summary>
    void KeepShell(Hero h)
    {
      if (h.Foe != null) foreach (var w in h.Wards) if (w.From == Shell) w.Until = Time + 8;
    }

    bool HasShell(Hero h) => h.Wards.Exists(w => w.From == Shell && w.Until > Time);

    /// <summary>With Landslide its blows shake loose stone from the shell.</summary>
    void Landslide(Hero h, Entity foe)
    {
      if (!Knows(h, "Landslide") || !HasShell(h)) return;
      Affect(foe, EffectKind.Chill, .3f, 2, h);
      foreach (var o in HitAround(h, h.X, h.Y, 60, Blow(h) * .6f, foe)) Affect(o, EffectKind.Chill, .3f, 2, h);
    }

    void ShellBreaks(Hero h)
    {
      SetTimer(h, Shell, 3); // it takes a moment before new stone can grow
      if (!Knows(h, "Stone Splinters")) return;
      Burst(h.X, h.Y, 70, "#e8c890");
      foreach (var o in HitAround(h, h.X, h.Y, 70, DamageOf(h) * .8f)) Affect(o, EffectKind.Chill, .3f, 3, h);
    }

    /// <summary>What a Stonewarden makes of the damage it takes for someone else. Returns what gets through its own shields.</summary>
    float TakeForOthers(Hero warden, float damage, Entity source)
    {
      if (Is(warden, "Quakefist")) warden.Stored = Math.Min(3 * AttackOf(warden), warden.Stored + damage);
      float through = Absorb(warden, damage, source);
      if (Is(warden, "Mountainheart") && !Running(warden, Shell)) Shelter(warden, Shell, damage * .5f, warden.MaxHp * .25f, 8, warden);
      return through;
    }

    void TurnToStone(Hero h)
    {
      h.Hp = 1;
      h.StoneUntil = Time + 4;
      h.Foe = null; h.Goal = null; h.FearFor = 0;
      Cure(h);
      LoseTrackOf(h, 4);
      Burst(h.X, h.Y, 40, "#c8c0b0");
      Float(h.X, h.Y - 34, "Petrify", HeroSkillColor);
    }

    void Petrified(Hero h)
    {
      if (h.StoneUntil > Time) return;
      h.StoneUntil = 0;
      h.Hp = h.MaxHp * .25f;
      Puff(h.X, h.Y);
      Say(h, "Stone wakes.");
    }

    void Slam(Hero h)
    {
      bool wide = Knows(h, "Shockwave"), smash = Knows(h, "Boulder Smash");
      float damage = (Blow(h) * .6f + h.Stored * .5f) * (wide ? 1.5f : 1);
      float reach = wide ? 90 : 60;
      h.Stored = 0;
      Burst(h.X, h.Y, reach, "#e8c890");
      Sound("boom", h.X, h.Y);
      bool breaker = Knows(h, "Lairbreaker");
      int struck = 0;
      foreach (var o in FoesOf(h))
      {
        if (o.Dead || o.Distance(h) > reach + o.Radius) continue;
        var lair = o as Lair;
        if (!Hit(o, damage * (breaker && lair != null ? 2 : 1) + (smash && o == h.StreakOn ? Blow(h) * 2.5f : 0), h, side: true)) continue;
        if (wide) Affect(o, EffectKind.Chill, .3f, 3, h);
        if (breaker && lair != null) lair.SpawnIn = Math.Max(lair.SpawnIn, 6);
        if (o is Monster) struck++;
      }
      if (Knows(h, "Cracked Ground")) Leave(h, PatchKind.BrokenGround, h.X, h.Y, reach, 5);
      if (Knows(h, "Rolling Quake")) RefreshSkills(h, Math.Min(2.5f, .5f * struck));
    }

    // ---------- Deepcallers ----------

    /// <summary>How much further a Leviathan reaches with each mutation.</summary>
    const float LeviathanReach = 10;

    /// <summary>Its swings hit everything within reach.</summary>
    void Sweep(Hero h, Entity foe)
    {
      var struck = HitAround(h, h.X, h.Y, h.Range + h.Radius, Blow(h) * .35f, foe);
      if (!Knows(h, "Undertow Grip")) return;
      struck.Add(foe);
      foreach (var o in struck) { Affect(o, EffectKind.Chill, .35f, 2, h); Affect(o, EffectKind.Wither, .1f, 2, h); }
    }

    void UpdateLeviathan(Hero h)
    {
      if (h.Crusts < 3 && Knows(h, "Barnacle Crust") && Ready(h, "Barnacle Crust", 10)) h.Crusts++;
      if (h.Foe == null) return;
      if (Knows(h, "Dragged Under") && !Running(h, "Dragged Under"))
      {
        var stray = Monsters.Find(m => !m.Dead && MayFight(m) && !Mad(m, Time) && m.Foe is Hero o && o != h && m.Distance(h) - m.Radius - h.Radius <= h.Range);
        if (stray != null) { SetTimer(h, "Dragged Under", 3); Drag(stray, h); Float(stray.X, stray.Y - stray.Radius - 12, "Dragged under!", "#7ac8b8"); }
      }
      if (!Knows(h, "Kraken Arms") || Running(h, "Kraken Arms")) return;
      for (int arm = 0; arm < 2; arm++)
      {
        var shooter = Nearest(Monsters, h, 200, m => m.Range > 40 && !m.Turncoat && m.Distance(h) > 50);
        if (shooter == null) break;
        SetTimer(h, "Kraken Arms", 10);
        Puff(shooter.X, shooter.Y);
        Drag(shooter, h);
        Float(shooter.X, shooter.Y - shooter.Radius - 12, "Kraken Arms", "#7ac8b8");
      }
    }

    /// <summary>Gives a hero a mutation that wears off again. False if it has two of those or none is left to give.</summary>
    bool Lend(Hero giver, Hero h, float seconds)
    {
      if (Lent(h).Count >= 2) return false;
      var fresh = new List<Mutation>();
      foreach (var m in GameData.Mutations.Values) if (!Has(h, m)) fresh.Add(m);
      if (fresh.Count == 0) return false;
      Grow(h, PickGift(giver, h, fresh), seconds);
      SharedFlesh(giver, h);
      return true;
    }

    void Grow(Hero h, Mutation gift, float seconds)
    {
      var growth = new Growth { Mutation = gift, Learned = new LearnedSkill { Skill = gift.Strong, Cooldown = Rng.Range(1, 4) }, Until = Time + seconds };
      h.Growths.Add(growth);
      h.Skills.Add(growth.Learned);
      Reshape(h);
      Burst(h.X, h.Y, 24, "#7ac8b8");
      Float(h.X, h.Y - 36, gift.Name, "#7ac8b8");
    }

    const string DesperateGrowth = "Desperate Growth";
    static Mutation Husk => GameData.OwnMutations["husk"];

    /// <summary>A badly hurt Deepcaller grows a husk with a shield. It comes on top of the two mutations that others can lend.</summary>
    void GrowHusk(Hero h)
    {
      const float seconds = 30;
      if (!Ready(h, DesperateGrowth, 60)) return;
      Grow(h, Husk, seconds);
      Say(h, Husk.Says);
      Shelter(h, DesperateGrowth, h.MaxHp * .15f, h.MaxHp * .15f, seconds, h);
      Mend(h, h.MaxHp * .1f, h);
    }

    /// <summary>The temporary mutations others gave a hero, which take up its room for more.</summary>
    static List<Growth> Lent(Hero h) => h.Growths.FindAll(g => g.Mutation != Husk);

    /// <summary>New numbers, but the same share of health.</summary>
    static void Reshape(Hero h)
    {
      float share = h.HpShare;
      Refresh(h);
      h.Hp = h.MaxHp * share;
    }

    Mutation PickGift(Hero giver, Hero h, List<Mutation> fresh)
    {
      if (!Knows(giver, "Tailored Gift")) return Rng.Pick(fresh);
      bool melee = h.Class.Range <= 40;
      var fitting = fresh.FindAll(m => melee ? m.Key == "shell" || m.Key == "plates" : m.Key == "arm" || m.Key == "lure");
      return Rng.Pick(fitting.Count > 0 ? fitting : fresh);
    }

    void SharedFlesh(Hero giver, Hero h) { if (Knows(giver, "Shared Flesh")) Mend(h, h.MaxHp * .12f, giver); }

    void DropGrowth(Hero h, Growth g) { h.Growths.Remove(g); h.Skills.Remove(g.Learned); Reshape(h); }

    void ShedOldGrowths(Hero h)
    {
      for (int i = h.Growths.Count - 1; i >= 0; i--) if (h.Growths[i].Until <= Time) DropGrowth(h, h.Growths[i]);
    }

    void GiftOfTheDeep(Hero maw)
    {
      if (Running(maw, "Gift of the Deep")) return;
      var near = Company(maw, 160);
      for (int left = Knows(maw, "Spawning Tide") ? 2 : 1; left > 0; left--)
      {
        Hero least = null;
        foreach (var o in near) if (Lent(o).Count < 2 && (least == null || Lent(o).Count < Lent(least).Count)) least = o;
        if (least == null) return;
        if (Lend(maw, least, 25)) SetTimer(maw, "Gift of the Deep", 5);
        near.Remove(least);
      }
    }

    /// <summary>A hero close to falling throws off a temporary mutation if an Abyssal Maw near it knows how.</summary>
    void CastOff(Hero h)
    {
      var lent = Lent(h);
      var maw = lent.Count == 0 ? null : Knower(h, "Shed Flesh", 160);
      if (maw == null || !Ready(h, "Shed Flesh", 20)) return;
      DropGrowth(h, lent[0]);
      Mend(h, h.MaxHp * .25f, maw);
      Burst(h.X, h.Y, 60, "#7ac8b8");
      foreach (var m in MonstersIn(h.X, h.Y, 60)) if (Hit(m, DamageOf(h), h, side: true)) Affect(m, EffectKind.Chill, .4f, 3, h);
    }

    /// <summary>Keeps up whose lasting mutations a hero shares.</summary>
    void ShareFlesh(Hero h)
    {
      var maw = Heroes.Find(o => o != h && !o.Dead && !o.Inside && o.Distance(h) < 160 && Friendly(o.Kingdom, h.Kingdom) && Knows(o, "One Flesh"));
      int count = maw?.Mutations.Count ?? 0;
      if (maw == h.FleshOf && count == h.FleshCount) return;
      h.FleshOf = maw;
      h.FleshCount = count;
      Reshape(h);
    }

    bool Communion(Hero h)
    {
      if (h.Foe == null) return false;
      var hurt = Company(h, 160).FindAll(o => o.HpShare < .75f && o.Mutations.Count + o.Growths.Count > 0);
      if (hurt.Count == 0) return false;
      Burst(h.X, h.Y, 160, "#7ac8b8");
      foreach (var o in hurt) Mend(o, o.MaxHp * .08f * (o.Mutations.Count + o.Growths.Count), h);
      return true;
    }

    // ---------- Thieves ----------

    const string Shadows = "From the Shadows";

    /// <summary>An Assassin vanishes whenever it turns to a new target.</summary>
    void UpdateAssassin(Hero h)
    {
      if (h.Foe == h.Stalked) return;
      h.Stalked = h.Foe;
      if (!(h.Foe is Unit) || !Ready(h, Shadows, 12)) return;
      h.HiddenUntil = Time + 3;
      h.Ambush = true;
      LoseTrackOf(h, 3);
      Puff(h.X, h.Y);
    }

    void StrikeFromHiding(Hero h, Entity foe)
    {
      h.HiddenUntil = 0;
      if (h.Bow) return;
      h.Ambush = false;
      if (h.BackstabAt == Time && Knows(h, "Death Mark")) Affect(foe, EffectKind.Frailty, .25f, 5, h);
      if (h.BackstabAt == Time && Knows(h, "Open Wounds")) Affect(foe, EffectKind.Rot, DamageOf(h) * .25f, 4, h);
    }

    void GetAway(Hero h)
    {
      if (h.BackstabAt != Time || !Knows(h, "Clean Getaway")) return;
      LoseTrackOf(h, 3);
      SetTimer(h, Shadows, 0);
      h.Stalked = null;
    }

    static bool Pinned(Unit u, float now) => u.Feels(EffectKind.Chill, now) >= 1;

    /// <summary>From nothing at 60 to 40% more at 190.</summary>
    float LongShot(Hero h, Entity foe) => 1 + .4f * (foe is Unit u && Pinned(u, Time) ? 1 : Clamp((h.Distance(foe) - 60) / 130, 0, 1));

    void BoltLands(Hero h, Entity foe)
    {
      h.Attacks++;
      if (Knows(h, "Crippling Shot")) Affect(foe, EffectKind.Chill, .5f, 4, h);
      if (h.Attacks % 3 == 0 && Knows(h, "Repeating Crossbow") && Lash(h, foe, 2, 120, Blow(h) * .6f) == 0) Hit(foe, Blow(h) * .6f, h, side: true);
      if (h.Attacks % 5 == 0 && Knows(h, "Pinned Shadow")) Affect(foe, EffectKind.Chill, 1, 1.5f, h);
      if (!(foe is Monster m) || h.Distance(m) <= 120 || !Knows(h, "Loose Purse") || Running(m, "Loose Purse")) return;
      SetTimer(m, "Loose Purse", 1e9f);
      float loot = MathF.Round(Rng.Range(3, 8));
      Earn(h, loot, "Loose purses");
      Float(m.X, m.Y - m.Radius - 20, "+" + loot + "g", "#ffe28a");
    }

    void UpdateShadowshot(Hero h)
    {
      if (h.Foe == null && !OnTheRun(h) || !Knows(h, "Decoy") || Running(h, "Decoy")) return;
      var close = Nearest(Monsters, h, 45, m => !m.Turncoat);
      if (close == null) return;
      SetTimer(h, "Decoy", 14);
      var dummy = AddPet(h, "decoy", h.X, h.Y);
      dummy.Until = Time + 3;
      foreach (var m in Monsters) if (m.Foe == h && MayFight(m) && m.Distance(h) < 200) m.Foe = dummy;
      Push(h, close.X, close.Y, 110);
      Puff(h.X, h.Y);
    }

    // ---------- Sun Friars ----------

    float RadianceReach(Hero h)
    {
      if (Dark <= 0 && Knows(h, "Daybreak")) return 140;
      return Knows(h, "Martyr's Fire") ? 90 + 60 * Clamp((1 - h.HpShare) / .7f, 0, 1) : 90;
    }

    /// <summary>Radiance, once a second. It burns undead and wraiths, and a Battle Friar's burns everything else half as much.</summary>
    void Shine(Hero h, float strength = 1, float slow = 0)
    {
      float light = DamageOf(h) * .6f * (1 + h.Perks.Radiance) * strength, reach = RadianceReach(h), burned = 0;
      bool zeal = Is(h, "Battle Friar"), brands = Knows(h, "Sunbrand");
      if (Knows(h, "Solar Flare")) light *= 1 + .1f * Math.Min(5, Monsters.FindAll(m => !m.Dead && !m.Turncoat && m.Distance(h) < reach).Count);
      if (Knows(h, "Blinding Dawn")) foreach (var m in Monsters) if (!m.Dead && !m.Turncoat && m.Distance(h) < reach) Affect(m, EffectKind.Blind, .15f, 1.2f, h);
      foreach (var m in Monsters)
      {
        if (m.Dead || m.Turncoat || !zeal && !Undead(m)) continue;
        bool branded = brands && Running(m, "Sunbrand");
        if (m.Distance(h) >= (branded ? 200 : reach)) continue;
        float before = m.Hp;
        if (!Hit(m, light * (Undead(m) ? 1 : .5f) * (branded ? 2 : 1), h, side: true)) continue;
        Link(h, m, "#ffd36a");
        burned += Math.Max(0, before - Math.Max(0, m.Hp));
        Affect(m, EffectKind.Chill, slow, 4, h);
      }
      if (zeal && burned > 0 && MostHurt(h, 140) is Hero worst) Mend(worst, burned * .25f, h);
      if (Knows(h, "Warm Glow"))
        foreach (var o in Company(h, reach))
        {
          NoteHealing(h, o, o.MaxHp * .01f);
          o.Hp = Math.Min(o.MaxHp, o.Hp + o.MaxHp * .01f);
        }
    }

    /// <summary>What a Battle Friar's mace does besides its damage.</summary>
    void MaceLands(Hero h, Entity foe)
    {
      if (Knows(h, "Sunbrand")) SetTimer(foe, "Sunbrand", 5);
      if (h.Streak > 1 || !(foe is Unit) || foe.Dead || !Knows(h, "Righteous Charge") || !Ready(h, "Righteous Charge", 6)) return;
      Burst(foe.X, foe.Y, 24, "#ffe28a");
      Stun(foe, 1, h);
      Hit(foe, Blow(h), h, side: true);
    }

    void UpdateBattleFriar(Hero h)
    {
      if (h.Foe == null || !Knows(h, "Noonday") || Nearest(Monsters, h, RadianceReach(h), m => !m.Turncoat) == null || !Ready(h, "Noonday", 8)) return;
      Burst(h.X, h.Y, RadianceReach(h), "#ffe28a");
      Float(h.X, h.Y - 34, "Noonday", HeroSkillColor);
      Shine(h, 3, .4f);
    }
  }
}
