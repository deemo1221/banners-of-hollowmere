using System;
using System.Collections.Generic;
using System.Linq;

namespace Hollowmere.Sim
{
  // Skills: how heroes and monsters learn them, and what each kind does. Units use them by themselves.
  public sealed partial class World
  {
    /// <summary>The levels at which a skill is learned. Heroes learn the first two from their class and the rest from their subclass.</summary>
    static readonly int[] HeroSkillLevels = { 1, 5, 10, 15, 20 }, MonsterSkillLevels = { 1, 3, 5, 7 };
    const string HeroSkillColor = "#9fd4ff", MonsterSkillColor = "#ffb27a", HealColor = "#8fd06a";

    // ---------- learning ----------

    /// <summary>Learns one of the skills on offer at this level, if there are any. The caller refreshes the unit's numbers.</summary>
    void LearnAt(Unit u, int level)
    {
      var hero = u as Hero;
      int tier = Array.IndexOf(hero != null ? HeroSkillLevels : MonsterSkillLevels, level);
      if (tier < 0) return;
      Skill[][] pools;
      if (hero?.Subclass != null && tier >= 2) { pools = GameData.SubclassSkills[hero.Subclass.Name]; tier -= 2; }
      else if (!GameData.Skills.TryGetValue(hero != null ? hero.Class.Key : ((Monster)u).Type.Family, out pools)) return;
      if (tier >= pools.Length) return;
      var skill = Rng.Pick(pools[tier]);
      AddSkill(u, skill);
      if (hero == null || level == 1) return;
      Say(hero, "I have learned " + skill.Name + "!");
      Log(hero.Kingdom, hero.Name + " learned " + skill.Name + ".");
    }

    void AddSkill(Unit u, Skill skill) => u.Skills.Add(new LearnedSkill { Skill = skill, Cooldown = Rng.Range(1, 4) });

    static Perks TotalPerks(Unit u)
    {
      var total = new Perks();
      foreach (var s in u.Skills) if (s.Skill.Passive != null) total.Add(s.Skill.Passive);
      if (u is Hero h)
      {
        total.Add(h.Weapon); total.Add(h.Armor); total.Add(h.Shield);
        foreach (var r in h.Rings) total.Add(r);
        if (h.FleshOf != null) foreach (var m in h.FleshOf.Mutations) if (m.Skill.Passive != null) total.Add(m.Skill.Passive.Halved());
      }
      return total;
    }

    // ---------- afflictions, stuns and marks ----------

    /// <summary>
    /// Puts an effect on a hero, monster or summon. Each keeps its own strength and end, so a weak one neither cuts a strong one short nor drags it out.
    /// One that is both weaker and shorter than another makes no difference and is dropped.
    /// </summary>
    void Affect(Entity e, EffectKind kind, float value, float seconds, Entity source = null)
    {
      if (e.Dead || value <= 0 || !(e is Hero || e is Monster || e is Pet)) return;
      if (e is Hero hero && kind <= EffectKind.Chill && !Touches(hero, kind, value, ref seconds, source)) return;
      var effects = ((Unit)e).Effects;
      float until = Time + seconds;
      effects.RemoveAll(o => o.Until <= Time || o.Kind == kind && o.Value <= value && o.Until <= until);
      if (!effects.Exists(o => o.Kind == kind && o.Value >= value && o.Until >= until)) effects.Add(new Effect { Kind = kind, Value = value, Until = until, Source = source });
    }

    static void Cure(Unit u) => u.Effects.RemoveAll(e => e.Kind <= EffectKind.Chill);

    void Rot(Unit u, float dt)
    {
      var rot = u.Strongest(EffectKind.Rot, Time);
      if (rot.Value <= 0) return;
      u.RotOwed += rot.Value * dt;
      if (u.RotOwed < 1) return;
      float damage = MathF.Floor(u.RotOwed);
      u.RotOwed -= damage;
      NoteDamage(u, rot.Source, damage);
      if (u is Monster m) Tell(m, rot.Source, damage);
      u.Hp -= damage;
      if (Rng.Chance(.25f)) Float(u.X + Rng.Range(-4, 4), u.Y - u.Radius - 6, damage.ToString(), "#7aff5a");
      if (u.Hp <= 0) Die(u, rot.Source);
    }

    void Stun(Entity e, float seconds, Entity source = null)
    {
      if (!(e is Unit u) || e is Pet) return;
      if (e is Hero h && !Staggers(h, ref seconds, source)) return;
      u.StunnedUntil = Math.Max(u.StunnedUntil, Time + seconds);
    }

    static float AfflictionPower(Unit u) => 1 + u.Perks.Affliction + (Is(u as Hero, "Plaguebringer") ? .3f : 0);

    // ---------- who counts as what ----------

    List<Entity> FoesOf(Unit u)
    {
      var list = new List<Entity>();
      if (u is Monster)
      {
        foreach (var h in Heroes) if (!h.Dead && !h.Inside) list.Add(h);
        foreach (var t in Townsfolk) if (!t.Dead) list.Add(t);
        foreach (var p in Pets) if (!p.Dead) list.Add(p);
        foreach (var b in Buildings) if (!b.Dead && !b.Ruin) list.Add(b);
        if (u.Foe is Monster rival && !rival.Dead) list.Add(rival);
        return list;
      }
      foreach (var m in Monsters) if (!m.Dead && !m.Turncoat) list.Add(m);
      foreach (var l in Lairs) if (!l.Dead && !l.Type.Invulnerable) list.Add(l);
      if (Rivalry) { list.AddRange(RivalFighters(u.Kingdom)); if (u.Foe is Building b && !b.Dead) list.Add(b); }
      return list;
    }

    /// <summary>The unit itself and everyone on its side.</summary>
    List<Unit> FriendsOf(Unit u)
    {
      var list = new List<Unit>();
      if (u is Monster) { foreach (var m in Monsters) if (!m.Dead && !AreFeuding((Monster)u, m)) list.Add(m); return list; }
      foreach (var h in Heroes) if (!h.Dead && !h.Inside && Friendly(h.Kingdom, u.Kingdom)) list.Add(h);
      foreach (var p in Pets) if (!p.Dead && Friendly(p.Kingdom, u.Kingdom)) list.Add(p);
      return list;
    }

    static bool InReach(Unit u, Entity foe, float extra) => foe != null && !foe.Dead && u.Distance(foe) - foe.Radius - u.Radius <= u.Range + extra;

    // ---------- using skills ----------

    /// <summary>
    /// Free skills come first, then the one that costs the most mana. On the run a hero uses nothing but the skills that leap away from an enemy. The others don't recharge meanwhile.
    /// </summary>
    void UseSkills(Unit u, float dt, bool onTheRun = false)
    {
      foreach (var s in u.Skills) if (Usable(s)) s.Cooldown -= dt;
      var ready = u.Skills.FindAll(s => Usable(s) && Ready(s));
      if (ready.Count == 0) return;
      foreach (var s in ready.OrderByDescending(s => s.Skill.Ability.Mana <= 0 ? float.MaxValue : s.Skill.Ability.Mana)) // of two that cost the same, the one learned first
      {
        if (u.Dead) return;
        var a = s.Skill.Ability;
        if (!Ready(s) || !a.Utility && SavesMana(u, PriceOf(u, a))) continue;
        var use = Picture(u, s.Skill);
        if (!Try(u, s.Skill)) { s.Cooldown = u.Foe != null && !a.Utility ? .1f : .5f; continue; }
        s.Cooldown = a.Every;
        u.Mana = Math.Max(0, u.Mana - PriceOf(u, a));
        if (a.Utility) u.UtilityAgainAt = Time + UtilityEvery; else u.Cooldown = TurnOf(u);
        if (a.Kind == AbilityKind.Leap) { use.ToX = u.X; use.ToY = u.Y; }
        if (a.Kind != AbilityKind.Special) Events.Add(use); // those bring their own
        Float(u.X, u.Y - u.Radius - 26, s.Skill.Name, u is Hero ? HeroSkillColor : MonsterSkillColor);
      }

      bool Usable(LearnedSkill s) => s.Skill.Ability != null && (!onTheRun || s.Skill.Ability.Kind == AbilityKind.Leap);
      bool Ready(LearnedSkill s) => s.Cooldown <= 0 && Affords(u, s.Skill.Ability) && (s.Skill.Ability.Utility ? u.UtilityAgainAt <= Time : u.Cooldown <= 0);
    }

    /// <summary>For the screen: where a skill is used and where it works, from before it moves or kills anyone.</summary>
    static GameEvent Picture(Unit u, Skill skill)
    {
      var a = skill.Ability;
      bool far = u.Foe != null && (a.AtFoe || a.Kind == AbilityKind.Strike || a.Kind == AbilityKind.Curse || a.Kind == AbilityKind.Volley);
      var at = far ? u.Foe : u;
      return new GameEvent { Kind = EventKind.Cast, X = u.X, Y = u.Y, ToX = at.X, ToY = at.Y, Radius = a.Radius > 0 ? a.Radius : 24, Color = skill.Color ?? (u is Hero ? HeroSkillColor : MonsterSkillColor), Skill = skill };
    }

    /// <summary>Uses the skill if this is the moment for it. False if it is not.</summary>
    bool Try(Unit u, Skill skill)
    {
      var a = skill.Ability;
      var foe = u.Foe;
      string color = skill.Color ?? (u is Hero ? HeroSkillColor : MonsterSkillColor);
      switch (a.Kind)
      {
        case AbilityKind.Strike:
          if (!InReach(u, foe, 10)) return false;
          u.LastAttack = Time;
          Burst(foe.X, foe.Y, 18, color);
          if (Hit(foe, Blow(u) * a.Power * Finishing(a, foe), u)) Extras(u, foe, a);
          return true;

        case AbilityKind.Area:
          if (!InReach(u, foe, a.AtFoe ? 40 : a.Radius)) return false;
          UseArea(u, a.AtFoe ? foe : u, a);
          return true;

        case AbilityKind.Curse:
        {
          if (!InReach(u, foe, 40)) return false;
          Burst(foe.X, foe.Y, a.Radius, color);
          float power = AfflictionPower(u), damage = DamageOf(u);
          var cursed = new List<Unit>(Monsters);
          if (Rivalry && u.Kingdom != null) cursed.AddRange(RivalFighters(u.Kingdom));
          foreach (var m in cursed)
          {
            if (m.Dead || m.Distance(foe) > a.Radius + m.Radius) continue;
            if (a.Rot > 0) Affect(m, EffectKind.Rot, damage * a.Rot * power, a.Lasts, u);
            if (a.Wither > 0) Affect(m, EffectKind.Wither, Math.Min(.6f, a.Wither * power), a.Lasts, u);
            if (a.Frailty > 0) Affect(m, EffectKind.Frailty, Math.Min(.6f, a.Frailty * power), a.Lasts, u);
            if (a.Chill > 0) Affect(m, EffectKind.Chill, Math.Min(.6f, a.Chill * power), a.Lasts, u);
          }
          return true;
        }

        case AbilityKind.Volley:
        {
          if (!InReach(u, foe, 60)) return false;
          var targets = FoesOf(u).FindAll(o => !(o is Building) && o.Distance(u) < u.Range + 90);
          if (targets.Count == 0) return false;
          targets.Sort((p, q) => { int near = p.Distance(u).CompareTo(q.Distance(u)); return near != 0 ? near : p.Id.CompareTo(q.Id); });
          float damage = Blow(u) * a.Power;
          for (int i = 0; i < targets.Count && i < a.Shots; i++)
            Projectiles.Add(new Projectile { X = u.X, Y = u.Y - 8, Target = targets[i], Source = u, Damage = damage, Magic = DealsMagic(u), Speed = 380, Ability = a });
          Sound("bow", u.X, u.Y);
          return true;
        }

        case AbilityKind.HealSelf:
          if (u.HpShare > a.Below) return false;
          Mend(u, u.MaxHp * a.Heals, u);
          return true;

        case AbilityKind.Shield:
          if (u.HpShare > a.Below) return false;
          Affect(u, EffectKind.Shield, a.DamageCut, a.Lasts, u);
          Burst(u.X, u.Y, 22, color);
          return true;

        case AbilityKind.Buff:
          if (foe == null) return false;
          Burst(u.X, u.Y, a.Radius, color);
          foreach (var o in FriendsOf(u)) if (o.Distance(u) < a.Radius) { Affect(o, EffectKind.Fury, a.AttackUp, a.Lasts, u); Affect(o, EffectKind.Guard, a.DamageCut, a.Lasts, u); }
          return true;

        case AbilityKind.HealGroup:
        {
          var hurt = FriendsOf(u).FindAll(o => o.Distance(u) < a.Radius && o.HpShare < .75f);
          if (hurt.Count == 0) return false;
          Burst(u.X, u.Y, a.Radius, color);
          float amount = MathF.Round(a.HealAmount * u.Perks.Heal * (1 + .06f * (LevelOf(u) - 1)));
          foreach (var o in hurt) Mend(o, amount, u);
          return true;
        }

        case AbilityKind.Save:
        {
          var falling = FriendsOf(u).Find(o => !(o is Pet) && o.Distance(u) < 220 && o.HpShare < .25f); // too precious for a summon
          if (falling == null) return false;
          NoteHealing(u, falling, falling.MaxHp);
          falling.Hp = falling.MaxHp;
          Burst(falling.X, falling.Y, 30, color);
          if (falling != u) Link(u, falling, color);
          Float(falling.X, falling.Y - 26, "Saved!", "#ffe28a");
          return true;
        }

        case AbilityKind.Taunt:
          if (foe == null) return false;
          Burst(u.X, u.Y, a.Radius, color);
          foreach (var m in Monsters) if (!m.Dead && MayFight(m) && m.Distance(u) < a.Radius) m.Foe = u;
          return true;

        case AbilityKind.Leap:
        {
          var close = FoesOf(u).Find(o => o is Unit && o.Distance(u) < 45);
          if (close == null) return false;
          Puff(u.X, u.Y);
          Push(u, close.X, close.Y, 110);
          Burst(u.X, u.Y, 18, color);
          return true;
        }

        case AbilityKind.Special: return u is Hero hero && TrySpecial(hero, skill.Name, color);
      }
      return false;

      void UseArea(Unit user, Entity middle, Ability area)
      {
        float x = middle.X, y = middle.Y, damage = Blow(user) * area.Power;
        user.LastAttack = Time;
        Burst(x, y, area.Radius, color);
        foreach (var o in FoesOf(user))
        {
          if (o.Distance(x, y) > area.Radius + o.Radius) continue;
          if (damage <= 0 || Hit(o, damage * Finishing(area, o), user)) Extras(user, o, area);
        }
      }
    }

    static float Finishing(Ability a, Entity foe) => a.Finisher > 0 && foe.HpShare < .3f ? 1 + a.Finisher : 1;

    static int LevelOf(Unit u) => u is Hero h ? h.Level : u is Monster m ? m.Level : 1;

    /// <summary>What a skill does to a foe besides its damage.</summary>
    void Extras(Unit u, Entity foe, Ability a)
    {
      if (foe.Dead || !(foe is Unit target)) return;
      if (a.Stun > 0) Stun(target, a.Stun, u);
      if (a.KnockBack > 0 && !(target is Hero sturdy && Unshaken(sturdy))) Push(target, u.X, u.Y, a.KnockBack);
      if (a.Slow > 0) Affect(target, EffectKind.Chill, a.Slow, Lasts(4), u);
      if (a.Bleed > 0) Affect(target, EffectKind.Rot, DamageOf(u) * a.Bleed * (1 + u.Perks.Affliction), Lasts(5), u);
      if (a.Expose > 0) Affect(target, EffectKind.Frailty, a.Expose, Lasts(5), u);
      if (a.Daze > 0) target.Cooldown = Math.Max(target.Cooldown, 0) + a.Daze;
      if (a.Fear <= 0) return;
      if (target is Monster m && !m.Type.Leader) Frighten(m, a.Fear);
      else if (target is Hero h && h.FearFor <= 0 && Nerve(h) < 1 && !Steady(h)) { h.FearX = u.X; h.FearY = u.Y; h.FearFor = a.Fear; h.Foe = null; }

      float Lasts(float usual) => a.EffectLasts > 0 ? a.EffectLasts : usual;
    }

    /// <summary>It drops everything and runs for its lair or its band's ground. One with neither only loses its foe.</summary>
    static void Flee(Monster m, float seconds) { m.Foe = null; m.Goal = null; if (Refuge(m) != null) m.FleeFor = seconds; }

    /// <summary>Fear drives a monster even from its own lair when there are foes about.</summary>
    static void Frighten(Monster m, float seconds) { Flee(m, seconds); m.Frightened = m.FleeFor > 0; m.Cornered = false; }

    /// <summary>Moves a unit straight away from a spot.</summary>
    static void Push(Unit u, float fromX, float fromY, float distance)
    {
      float dx = u.X - fromX, dy = u.Y - fromY, d = MathF.Sqrt(dx * dx + dy * dy);
      if (d < 1) { dx = 1; dy = 0; d = 1; }
      u.X = Map.ClampX(u.X + dx / d * distance, 20);
      u.Y = Map.ClampY(u.Y + dy / d * distance, 20);
    }

    void Mend(Unit u, float amount, Unit healer = null)
    {
      NoteHealing(healer, u, amount);
      if (u is Hero healed && healer is Hero by) Soothe(by, healed, amount);
      u.Hp = Math.Min(u.MaxHp, u.Hp + amount);
      Float(u.X, u.Y - 22, "+" + MathF.Round(amount), HealColor);
    }
  }
}
