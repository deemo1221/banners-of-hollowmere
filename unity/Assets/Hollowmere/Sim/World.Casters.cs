using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The subclasses of Hexwrights, Pathfinders, Tidecallers, Grovekeepers, Gravebinders and Voidseers.
  public sealed partial class World
  {
    // ---------- Hexwrights ----------

    const string WardRunes = "Ward Runes";

    void AddHex(Hero h, Monster m)
    {
      if (m.Dead) return;
      m.Hexes = Math.Min(3, m.Hexes + 1);
      bool circle = Is(h, "Runeward") && (Within(m, PatchKind.RuneCircle, p => p.By == h) || Within(h, PatchKind.RuneCircle, p => p.By == h));
      if (m.Hexes >= (circle ? 2 : 3)) BurstHexes(h, m);
    }

    /// <summary>The burst itself has no attacker, so it can't pile up new hexes, but the Hexwright gets the kills.</summary>
    void BurstHexes(Hero h, Monster middle)
    {
      float damage = Blow(h) * (1.2f + h.Perks.HexBlast);
      if (Is(h, "Stormcaller")) { Arc(h, middle, damage); return; }
      middle.Hexes = 0;
      bool runes = Is(h, "Runeward"), silences = Knows(h, "Rune of Silence"), jails = Knows(h, "Rune Prison");
      if (runes) damage *= .6f;
      float x = middle.X, y = middle.Y;
      Burst(x, y, 50, "#b080ff");
      Float(x, y - middle.Radius - 14, "Hex!", "#d7b8ff");
      foreach (var m in Monsters)
        if (!m.Dead && !m.Turncoat && m.Distance(x, y) < 45 + m.Radius) { Hit(m, damage, null, h); if (silences) Affect(m, EffectKind.Silence, 1, 3, h); if (jails) Affect(m, EffectKind.Chill, .6f, 4, h); }
      if (!runes) return;
      if (Knows(h, "Sigil Shield")) Shelter(h, "Sigil Shield", damage * 2, damage * 4, 8, h);
      var hurt = Company(h, 140);
      hurt.Sort((a, b) => a.HpShare != b.HpShare ? a.HpShare.CompareTo(b.HpShare) : a.Id.CompareTo(b.Id));
      for (int i = 0; i < 2 && i < hurt.Count; i++) { Shelter(hurt[i], WardRunes, damage * .5f, damage * .5f, 6, h); Burst(hurt[i].X, hurt[i].Y, 22, "#6ad8d0"); }
    }

    /// <summary>A Stormcaller's burst strikes its target and jumps on, marking each. No monster bursts more than once a second.</summary>
    void Arc(Hero h, Monster from, float damage)
    {
      if (!Ready(from, "Arc Hexes", 1)) return;
      from.Hexes = 0;
      h.Bursts++;
      bool conducts = Knows(h, "Conductor"), storm = Knows(h, "Lightning Storm");
      Bolt(from, damage);
      if (h.Bursts % 2 == 0 && !from.Dead && Knows(h, "Sky Bolt"))
      {
        Burst(from.X, from.Y, 30, "#ffffff");
        Hit(from, Blow(h) * 3, null, h);
      }
      var jumps = Monsters.FindAll(m => m != from && !m.Dead && !m.Turncoat && m.Distance(from) < (storm ? 150 : 100) + m.Radius);
      jumps.Sort((a, b) => { int near = a.Distance(from).CompareTo(b.Distance(from)); return near != 0 ? near : a.Id.CompareTo(b.Id); });
      for (int i = 0; i < (storm ? 6 : 3) && i < jumps.Count; i++)
      {
        Link(from, jumps[i], "#a0e0ff", lightning: true);
        Bolt(jumps[i], damage * .7f / 1.2f);
        AddHex(h, jumps[i]);
      }

      void Bolt(Monster m, float power)
      {
        Burst(m.X, m.Y, 16, "#a0e0ff");
        Hit(m, power * (conducts && m.Feels(EffectKind.Chill, Time) > 0 ? 1.5f : 1), null, h);
      }
    }

    void UpdateStormcaller(Hero h)
    {
      if (Knows(h, "Ride the Lightning") && !Running(h, "Ride the Lightning") && Nearest(Monsters, h, 45, m => !m.Turncoat) is Monster close)
      {
        SetTimer(h, "Ride the Lightning", 12);
        var behind = MonstersIn(h.X, h.Y, 45);
        Burst(h.X, h.Y, 45, "#a0e0ff");
        Push(h, close.X, close.Y, 110);
        Puff(h.X, h.Y);
        foreach (var m in behind) if (!m.Turncoat) AddHex(h, m);
      }
      if (!Knows(h, "Gathering Storm")) return;
      if (h.Bursts >= 10)
      {
        h.Bursts = 0;
        SetTimer(h, "Gathering Storm", 6);
        Float(h.X, h.Y - 34, "Gathering Storm", HeroSkillColor);
      }
      if (!Running(h, "Gathering Storm") || !Ready(h, "Lightning", .5f)) return;
      var marked = Monsters.FindAll(m => !m.Dead && !m.Turncoat && m.Hexes > 0 && m.Distance(h) < 260);
      if (marked.Count == 0) return;
      var struck = Rng.Pick(marked);
      Burst(struck.X, struck.Y, 24, "#a0e0ff");
      Hit(struck, DamageOf(h) * .6f, null, h);
    }

    void UpdateRuneward(Hero h)
    {
      if (h.Foe == null || h.StillFor < 3 || !Knows(h, "Rune Circle") || !Ready(h, "Rune Circle", 10)) return;
      Leave(h, PatchKind.RuneCircle, h.X, h.Y, 80, 10);
    }

    // ---------- Pathfinders ----------

    void MarkPrey(Hero h, Monster prey)
    {
      Affect(prey, EffectKind.Mark, .2f + h.Perks.Mark, 6, h);
      if (!Is(h, "Thornwarden")) return;
      Affect(prey, EffectKind.Chill, .2f, 6, h);
      if (Knows(h, "Thicket")) Affect(prey, EffectKind.Wither, .12f, 6, h);
    }

    /// <summary>How much more damage a hero or summon deals this target because of a mark. A Deadeye has a bonus of its own for its prey.</summary>
    float Marked(Entity source, Unit target)
    {
      float mark = target.Feels(EffectKind.Mark, Time);
      return source is Hero h && Is(h, "Deadeye") && h.StreakOn == target ? Math.Max(mark, h.KillOrder) : mark;
    }

    /// <summary>A hit on the same target adds to the bonus. A new target starts with half of it if the old one died.</summary>
    void TakeAim(Hero h, Entity foe, Entity before)
    {
      if (foe != before) h.KillOrder = Math.Max(.3f, before != null && before.Dead ? h.KillOrder / 2 : 0);
      else h.KillOrder = Math.Min(1, h.KillOrder + (Knows(h, "Bounty Hunter") && Bounties.Exists(b => !b.Done && b.Target == foe) ? .2f : .1f));
    }

    /// <summary>What a Deadeye's arrow does to others once it lands.</summary>
    void ArrowLands(Hero h, Entity foe)
    {
      if (Knows(h, "Ricochet")) Lash(h, foe, 1, 100, Blow(h) * .4f);
      if (!Knows(h, "Explosive Arrow") || ++h.Attacks % 4 != 0) return;
      Burst(foe.X, foe.Y, 60, "#ffb060");
      HitAround(h, foe.X, foe.Y, 60, Blow(h));
    }

    float DeadeyeAim(Hero h, Entity foe)
    {
      if (h.StillFor >= 2 && Knows(h, "Held Breath")) ShootThrough(h, foe);
      if (!(foe is Monster m) || m.HitAt >= 0 || m.Hp < m.MaxHp || !Knows(h, "First Blood")) return 1;
      Float(m.X, m.Y - m.Radius - 12, "First Blood!", "#ffe28a");
      return 2.5f;
    }

    /// <summary>The arrow also hits everything else on its way, as far as it flies.</summary>
    void ShootThrough(Hero h, Entity foe)
    {
      h.StillFor = 0;
      float d = Math.Max(1, h.Distance(foe)), dx = (foe.X - h.X) / d, dy = (foe.Y - h.Y) / d, damage = Blow(h);
      foreach (var m in Monsters)
      {
        if (m == foe || m.Dead || m.Turncoat || !OnTheWay(m, h.X, h.Y, dx, dy, h.Range + 20)) continue;
        Burst(m.X, m.Y, 14, "#f3e8d2");
        Hit(m, damage, h, side: true);
      }
    }

    static bool OnTheWay(Entity e, float x, float y, float dx, float dy, float length)
    {
      float along = (e.X - x) * dx + (e.Y - y) * dy, aside = Math.Abs((e.X - x) * dy - (e.Y - y) * dx);
      return along > 0 && along < length && aside < e.Radius + 6;
    }

    void UpdateThornwarden(Hero h)
    {
      if (!Knows(h, "Briar Patch") || Running(h, "Briar Patch") || !(Nearest(Monsters, h, 60, m => !m.Turncoat) is Monster close)) return;
      SetTimer(h, "Briar Patch", 10);
      Burst(close.X, close.Y, 40, "#7ac84a");
      Float(h.X, h.Y - 34, "Briar Patch", HeroSkillColor);
      foreach (var m in MonstersIn(close.X, close.Y, 40)) Affect(m, EffectKind.Chill, 1, 1.5f, h);
    }

    void Overgrow(Hero h, Monster dead)
    {
      Burst(dead.X, dead.Y, 70, "#7ac84a");
      foreach (var m in MonstersIn(dead.X, dead.Y, 70)) { if (m.Turncoat) continue; MarkPrey(h, m); Affect(m, EffectKind.Chill, .4f, 3, h); }
    }

    // ---------- Tidecallers ----------

    /// <summary>Low tide drags what a Stormtide's splash hit toward the target. High tide throws it back.</summary>
    void Surge(Hero h, Entity target, float splash)
    {
      bool both = h.BothTidesUntil > Time, high = HighTide(h);
      foreach (var m in MonstersIn(target.X, target.Y, splash))
      {
        if (m.Turncoat || Heavy(m)) continue;
        if (both || !high) Pull(m, target.X, target.Y, 12);
        if (both || high) Push(m, h.X, h.Y, 12);
      }
    }

    /// <summary>How far a hero's shots splash, and the share of the damage that does.</summary>
    static float SplashOf(Hero h) => h.Class.Splash * (h.Subclass?.Splash ?? 1) * (Knows(h, "Tsunami") ? 4 / 3f : 1);
    static float SplashShare(Hero h) => Knows(h, "Tsunami") ? .75f : .5f;

    void DrowningGrip(Hero h, Monster m)
    {
      if (!Knows(h, "Drowning Grip") || Running(m, "Drowning Grip") || ++m.Grips < 3) return;
      m.Grips = 0;
      SetTimer(m, "Drowning Grip", 8);
      Affect(m, EffectKind.Chill, 1, 1.5f, h);
      Float(m.X, m.Y - m.Radius - 12, "Held!", "#8ad0ff");
    }

    /// <summary>Both subclasses do something each time the tide turns.</summary>
    void WatchTheTide(Hero h)
    {
      bool high = HighTide(h);
      if (high == h.WasHigh) return;
      h.WasHigh = high;
      if (Is(h, "Moonwell")) { FillPool(h, high); return; }
      if (h.Foe == null || !Knows(h, "Turning Tide")) return;
      Burst(h.X, h.Y, 90, "#5ab8d8");
      HitAround(h, h.X, h.Y, 90, DamageOf(h) * .8f);
    }

    void FillPool(Hero h, bool high)
    {
      var hurt = MostHurt(h, 200);
      if (hurt == null && h.Foe == null) return;
      bool well = Knows(h, "Ever-full Well");
      var mine = Patches.FindAll(p => p.By == h && (p.Kind == PatchKind.HighPool || p.Kind == PatchKind.LowPool));
      if (mine.Count >= 3) Patches.Remove(mine[0]);
      var at = hurt ?? h;
      Leave(h, high ? PatchKind.HighPool : PatchKind.LowPool, at.X, at.Y, Dark >= .5f && Knows(h, "Moonlit Night") ? 120 : 60, well ? 16 : 8);
    }

    // ---------- Grovekeepers ----------

    /// <summary>What a summon's owner adds to its blows.</summary>
    float PackSpirit(Pet p)
    {
      var h = p.Owner;
      if (!Is(h, "Packcaller")) return Knows(h, "Command the Dead") ? 1.6f : 1;
      float fury = Math.Max(0, h.Feels(EffectKind.Fury, Time) - p.Feels(EffectKind.Fury, Time)); // its own fury counts in DamageOf
      return h.Perks.Attack * (1 + fury) * (h.Form == BeastForm.Bear ? 1.3f : 1);
    }

    /// <summary>The nearest beast takes half of the blow. Returns the other half.</summary>
    float BeastSteps(Hero h, float damage, Entity source)
    {
      var beast = Nearest(Pets, h, 60, p => p.Owner == h);
      if (beast == null) return damage;
      damage /= 2;
      NoteDamage(beast, source, damage);
      beast.Hp -= damage;
      beast.Flash = .12f;
      if (beast.Hp <= 0) Die(beast, source);
      return damage;
    }

    /// <summary>A Wildshaper's change of form is an attack.</summary>
    void ChangeStrikes(Hero h)
    {
      if (h.Form == BeastForm.Panther)
      {
        if (!(h.Foe is Unit foe) || foe.Dead || h.Distance(foe) > 200 || !Ready(h, "Panther leap", 8)) return;
        float d = Math.Max(1, h.Distance(foe)), gap = Math.Min(d, foe.Radius + h.Radius + 4);
        h.X = foe.X + (h.X - foe.X) / d * gap; h.Y = foe.Y + (h.Y - foe.Y) / d * gap;
        h.LastAttack = Time;
        Burst(foe.X, foe.Y, 24, "#c8a070");
        bool pounces = Knows(h, "Pounce");
        if (Hit(foe, DamageOf(h) * (pounces ? 2 : 1.5f), h) && pounces) Stun(foe, 1, h);
      }
      else if (h.Form == BeastForm.Bear && Ready(h, "Bear roar", 8))
      {
        Burst(h.X, h.Y, 80, "#c8a070");
        foreach (var m in MonstersIn(h.X, h.Y, 80)) if (!m.Turncoat) Drag(m, h, 8);
      }
    }

    bool TurnsStag(Hero h)
    {
      if (h.HpShare >= .25f || !Knows(h, "Third Skin") || !Ready(h, "Third Skin", 60)) return false;
      h.Form = BeastForm.Stag;
      h.Foe = null; h.Goal = null; h.FearFor = 0;
      Refresh(h);
      Puff(h.X, h.Y);
      Float(h.X, h.Y - 30, "Third Skin", HeroSkillColor);
      return true;
    }

    void RunAsStag(Hero h, float dt)
    {
      h.Foe = null;
      h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * .04f * dt);
      if (h.HpShare >= .5f) { h.Form = BeastForm.None; h.FormIn = 1; Refresh(h); Puff(h.X, h.Y); return; }
      var threat = Nearest(Monsters, h, 250, m => !m.Turncoat);
      var keep = h.Kingdom.Keep;
      if (threat != null) { var away = AwayFrom(h, threat, 200); Step(h, away.X, away.Y, h.Speed, dt); }
      else if (h.Distance(keep) > keep.Radius + 40) Step(h, keep.X, keep.Y, h.Speed, dt);
    }

    // ---------- Gravebinders ----------

    const string Vow = "Death Knight Vow";

    void PetKilled(Pet p)
    {
      p.Kills++;
      if (p.Type.Key == "alpha") foreach (var o in Pets) if (o.Owner == p.Owner && !o.Dead) o.Hp = Math.Min(o.MaxHp, o.Hp + o.MaxHp * .1f);
      if (p.Type.Key != "skel" || p.Kills < 3 || !Is(p.Owner, "Bonecaller")) return;
      Shape(p, Rng.Chance(.5f) ? "skelarch" : "boneknight");
      Burst(p.X, p.Y, 24, "#9aff9a");
    }

    void PetFell(Pet p)
    {
      if (p.Type.Key != "decoy" && !p.Owner.Dead && Knows(p.Owner, "Spirit Swarm")) FreeSpirit(p);
      if (p.Type.Key == "deathknight") SetTimer(p.Owner, Vow, 15);
      if (p.Type.Key != "decoy" && Is(p.Owner, "Bonecaller") && !p.Owner.Dead && p.Owner.Distance(p) < 120 && Knows(p.Owner, "Bone Armor"))
        Shelter(p.Owner, "Bone Armor", p.Owner.MaxHp * .06f, p.Owner.MaxHp * .18f, 20, p.Owner);
    }

    /// <summary>The spirit of a fallen beast strikes back, and another beast answers sooner.</summary>
    void FreeSpirit(Pet p)
    {
      Burst(p.X, p.Y, 40, "#9aff9a");
      Lash(p.Owner, p, 5, 100, Blow(p.Owner) * 1.3f);
      p.Owner.SummonIn = Math.Max(0, p.Owner.SummonIn - 10);
    }

    /// <summary>Every third bolt is a spear. Returns how much harder it hits.</summary>
    float BoneSpear(Hero h, Entity foe)
    {
      if (!Knows(h, "Bone Spear") || ++h.Attacks % 3 != 0) return 1;
      ShootThrough(h, foe);
      return 2;
    }

    /// <summary>The first bone knight is raised to a Death Knight. After it falls it comes back by itself.</summary>
    void UpdateBonecaller(Hero h)
    {
      if (!Knows(h, Vow) || Running(h, Vow) || PetsOf(h, "deathknight") > 0) return;
      if (h.Timers != null && h.Timers.ContainsKey(Vow)) { AddPet(h, "deathknight", h.X + 18, h.Y); return; }
      var knight = Pets.Find(p => p.Owner == h && !p.Dead && p.Type.Key == "boneknight");
      if (knight != null) Shape(knight, "deathknight");
    }

    /// <summary>A Death Knight pulls foes onto itself.</summary>
    void Provoke(Pet p)
    {
      if (p.Foe == null || p.Distance(p.Foe) > 90 || !Ready(p, "Challenge", 8)) return;
      Burst(p.X, p.Y, 90, "#9aff9a");
      foreach (var m in MonstersIn(p.X, p.Y, 90)) if (MayFight(m) && !Mad(m, Time)) m.Foe = p;
    }

    static readonly EffectKind[] Afflictions = { EffectKind.Rot, EffectKind.Wither, EffectKind.Frailty, EffectKind.Chill };

    /// <summary>When a rotting monster dies its plague jumps to whoever stands near, and stays in the corpse for a while.</summary>
    void PlagueJumps(Monster m, Corpse corpse)
    {
      var rot = m.Strongest(EffectKind.Rot, Time);
      if (!(rot.Source is Hero h) || !Is(h, "Plaguebringer")) return;
      foreach (var o in Monsters) if (o != m && !o.Dead && !o.Turncoat && o.Distance(m) < 90) Affect(o, EffectKind.Rot, rot.Value, 5, h);
      if (Knows(h, "Contagion")) { corpse.Rot = rot.Value; corpse.RotBy = h; corpse.RotUntil = Time + 10; }
    }

    /// <summary>Once a second: rot spreads between the living, from corpses, and into lairs. Wounds with three afflictions burst.</summary>
    void SpreadPlague()
    {
      foreach (var c in Corpses) if (c.RotUntil > Time) foreach (var m in MonstersIn(c.X, c.Y, 40)) if (!m.Turncoat) Affect(m, EffectKind.Rot, c.Rot, 5, c.RotBy);
      foreach (var m in Monsters.ToArray())
      {
        if (m.Dead || m.Effects.Count == 0) continue;
        var rot = m.Strongest(EffectKind.Rot, Time);
        if (!(rot.Source is Hero h) || h.Dead || !Is(h, "Plaguebringer")) continue;
        if (Rng.Chance(.15f) && Nearest(Monsters, m, 60, o => !o.Turncoat && o.Feels(EffectKind.Rot, Time) <= 0) is Monster next)
        {
          Affect(next, EffectKind.Rot, rot.Value, 5, h);
          Float(next.X, next.Y - next.Radius - 10, "Infected", "#7aff5a");
        }
        if (Knows(h, "Carrier") && m.Home != null && !m.Home.Dead && !m.Home.Type.Invulnerable && (m.FleeFor > 0 || m.Foe == null) && m.Distance(m.Home) < m.Home.Radius + 40 && Ready(m.Home, "Carrier", 30)) Sicken(m.Home, h);
        if (Knows(h, "Festering Wounds") && Array.FindAll(Afflictions, k => m.Feels(k, Time) > 0).Length >= 3 && Ready(m, "Festering Wounds", 6))
        {
          Burst(m.X, m.Y, 50, "#7aff5a");
          HitAround(h, m.X, m.Y, 50, DamageOf(h));
        }
      }
      foreach (var l in Lairs.ToArray())
      {
        if (l.Dead || !(l.SickBy is Hero by) || l.SickUntil <= Time) continue;
        float damage = l.MaxHp * .01f;
        NoteDamage(l, by, damage);
        l.Hp -= damage;
        Float(l.X, l.Y - l.Radius, MathF.Round(damage).ToString(), "#7aff5a");
        if (l.Hp <= 0) Die(l, by);
      }
    }

    void Sicken(Lair l, Hero by)
    {
      l.SickBy = by;
      l.SickUntil = Time + 4.5f; // this second and the next four
      Float(l.X, l.Y - l.Radius - 12, "Infected", "#7aff5a");
    }

    // ---------- Voidseers ----------

    /// <summary>The madness of an Outer Herald's victims can pass to whoever they strike.</summary>
    void SpreadMadness(Monster from, Monster to)
    {
      var h = from.MadBy;
      if (to.Dead || from.Turncoat || !Mad(from, Time) || Mad(to, Time) || h == null || h.Dead || !Is(h, "Outer Herald") || !Rng.Chance(.25f)) return;
      if (Monsters.FindAll(m => !m.Dead && m.MadBy == h && Mad(m, Time)).Count < 4) Madden(to, 3, h);
    }

    void OpenRift(Hero h, Monster at)
    {
      Burst(at.X, at.Y, 60, "#ff5aff");
      Float(at.X, at.Y - at.Radius - 14, "Feeding Rift", HeroSkillColor);
      foreach (var m in MonstersIn(at.X, at.Y, 60)) if (!m.Turncoat) Pull(m, at.X, at.Y, 40);
      HitAround(h, at.X, at.Y, 60, DamageOf(h) * .6f);
    }

    /// <summary>Makes a monster a Mindwarden's bodyguard. Leaders resist half the time, as they do madness.</summary>
    void Turn(Hero h, Monster m)
    {
      int most = Knows(h, "Two Puppets") ? 2 : 1;
      if (m.Dead || m.Turncoat || Heavy(m) || Monsters.FindAll(o => !o.Dead && o.Turncoat && o.MadBy == h).Count >= most || m.Type.Leader && Rng.Chance(.5f)) return;
      m.Turncoat = true;
      m.MadBy = h;
      m.MadUntil = Time + 8;
      m.Foe = null; m.Goal = null; m.ThinkIn = 0; m.FleeFor = 0;
      foreach (var o in Heroes) if (o.Foe == m) o.Foe = null;
      Float(m.X, m.Y - m.Radius - 10, "Turncoat!", "#b488ff");
      if (Knows(h, "Mass Calm")) foreach (var o in Company(h, 180)) Mend(o, o.MaxHp * .1f, h);
    }

    void ComeToSenses(Monster m)
    {
      m.MadUntil = 0;
      m.Foe = null;
      if (m.Turncoat)
      {
        m.Goal = null;
        if (Knows(m.MadBy, "Two Puppets")) Stun(m, 2, m.MadBy);
      }
      m.Turncoat = false;
      m.MadBy = null;
    }

    /// <summary>It stays by the most hurt hero around its master and fights whatever attacks them.</summary>
    void TurncoatThinks(Monster m)
    {
      var ward = MostHurt(m.MadBy, 220) ?? m.MadBy;
      if (ward.Dead) { m.Foe = Nearest(Monsters, m, 220); return; }
      m.Foe = Nearest(Monsters, ward, 200, o => o != m && !o.Turncoat && o.Foe == ward) ?? Nearest(Monsters, ward, 120, o => o != m && !o.Turncoat);
      m.Goal = new Point(ward.X + 20, ward.Y);
    }
  }
}
