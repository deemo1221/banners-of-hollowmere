using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Hits, damage, deaths and who gets paid for them.
  public sealed partial class World
  {
    const float SharedKillReach = 200;

    static float GuardAttack(Kingdom k) => 6 * (1 + .2f * (k.KeepTier - 1));

    /// <summary>A unit's damage right now, before armor. What it does with an action is its Blow.</summary>
    float DamageOf(Unit u)
    {
      float damage;
      if (u is Hero h) damage = AttackOf(h) * (1 + .06f * Drive(h)) * (h.MightFor > 0 ? 1 + h.Might : 1);
      else if (u is Monster m)
      {
        bool led = Monsters.Exists(o => o != m && !o.Dead && o.Type.Leader && o.Type.Family == m.Type.Family && o.Distance(m) < 160);
        damage = m.Type.Attack * m.Strength * (1 + .04f * (m.Level - 1)) * (led ? 1.25f : 1) * m.Perks.Attack * InTheDark(NightOf(m).Attack);
        if (m.ShockedUntil > Time) damage *= 1 - ShockCut;
        if (m.Duel != null) damage *= Maths.Pow(1.1f, Math.Min(3, m.Duel.Anger));
      }
      else if (u is Pet p) damage = p.Attack * PackSpirit(p);
      else damage = GuardAttack(u.Kingdom);
      return damage * (1 - u.Feels(EffectKind.Wither, Time)) * (1 + u.Feels(EffectKind.Fury, Time)) * (1 + Inspired(u));
    }

    /// <summary>The hero a kill belongs to: whoever made it, or the owner of the summon that did. Null if that hero has fallen.</summary>
    static Hero Credited(Entity source)
    {
      var hero = source as Hero ?? (source as Pet)?.Owner;
      return hero != null && hero.Dead ? null : hero;
    }

    static bool DealsMagic(Entity e) => e is Hero h && h.Class.Magic || e is Monster m && m.Type.Magic;

    static void Resist(Entity e, out float armor, out float magic)
    {
      switch (e)
      {
        case Hero h: armor = Math.Min(.85f, h.Class.Armor + h.Perks.Armor); magic = Math.Min(.85f, h.Class.MagicResist + h.Perks.MagicResist); break;
        case Monster m: armor = Math.Min(.85f, m.Type.Armor + m.Perks.Armor); magic = Math.Min(.85f, m.Type.MagicResist + m.Perks.MagicResist); break;
        case Pet p: armor = p.Type.Armor; magic = p.Type.MagicResist; break;
        case Lair l: armor = l.Type.Armor; magic = l.Type.MagicResist; break;
        case Building b: armor = b.Type.Key == "keep" ? .5f : .3f; magic = b.Type.Key == "keep" ? .35f : .2f; break;
        case Townsman t when t.Role == TownRole.Guard: armor = .2f + .05f * t.Kingdom.KeepTier; magic = .05f; break;
        default: armor = magic = 0; break;
      }
    }

    /// <summary>Walks into range, then strikes whenever ready.</summary>
    void Fight(Unit u, Entity foe, float speed, float dt)
    {
      if (u.Distance(foe) - foe.Radius - u.Radius > u.Range) { Step(u, foe.X, foe.Y, speed, dt); return; }
      u.Facing = foe.X < u.X ? -1 : 1;
      if (u.Cooldown > 0) return;
      u.Cooldown = TurnOf(u);
      Attack(u, foe);
    }

    void Attack(Unit u, Entity foe)
    {
      u.LastAttack = Time;
      if (u is Monster dazed && dazed.Feels(EffectKind.Blind, Time) is float blind && blind > 0 && Rng.Chance(blind)) { Float(foe.X, foe.Y - foe.Radius - 8, "miss", "#cbbbe8"); return; }
      float damage = Blow(u) * Rng.Range(.85f, 1.15f);
      if (u.Perks.Crit > 0 && Rng.Chance(u.Perks.Crit)) { damage *= 2; Float(u.X, u.Y - 30, "Critical!", "#ffe28a"); }
      if (u is Hero h)
      {
        if (foe is Monster || foe is Lair || Hostile(h.Kingdom, foe)) GainXp(h, .5f, why: "Fighting");
        if (h.Class.Key == "thief") damage *= ThiefDamage(h, foe);
        damage *= Aim(h, foe);
        h.Bold = true;
      }
      if (u is Monster m && m.Type.Behaviour == "arson" && foe is Building b && !b.Ruin) { b.BurnFor = Math.Max(b.BurnFor, Sacks(m) ? SackFire : 6); b.BurnedBy = m; }
      if (Melee(u)) { if (Hit(foe, damage, u, pierce: Pierce(u))) Landed(u, foe); return; }
      bool magic = DealsMagic(u);
      Sound(magic ? "cast" : "bow", u.X, u.Y);
      var hero = u as Hero;
      Shoot(u, foe, damage, magic, hero == null ? 0 : SplashOf(hero));
      if (hero?.Subclass?.TwoTargets == true)
      {
        var second = Nearest(Monsters, foe, 120, m => !m.Turncoat);
        if (second != null) Shoot(u, second, damage, magic, 0);
      }
    }

    /// <summary>What a plain attack does besides its damage, once it lands.</summary>
    void Landed(Entity attacker, Entity foe)
    {
      if (attacker is Hero h && !h.Dead) Follow(h, foe);
      if (!(attacker is Monster m)) return;
      switch (m.Type.Behaviour)
      {
        case "wisp": Affect(foe, EffectKind.Chill, .25f, 2.5f, m); break;
        case "web": Affect(foe, EffectKind.Chill, .45f, 3, m); break;
        case "tracker": Affect(foe, EffectKind.Rot, DamageOf(m) * .25f, 4, m); break; // bites bleed
      }
    }

    void Shoot(Unit u, Entity foe, float damage, bool magic, float splash) =>
      Projectiles.Add(new Projectile { X = u.X, Y = u.Y - 8, Target = foe, Source = u, Damage = damage, Magic = magic, Splash = splash, Speed = magic ? 280 : 360 });

    void UpdateProjectile(Projectile p, float dt)
    {
      if (p.Target.Dead) { p.Dead = true; return; }
      float dx = p.Target.X - p.X, dy = p.Target.Y - 6 - p.Y, d = MathF.Sqrt(dx * dx + dy * dy), move = p.Speed * dt;
      if (d > move + 3) { p.X += dx / d * move; p.Y += dy / d * move; return; }
      p.Dead = true;
      if (Hit(p.Target, p.Damage, p.Source)) { if (p.Ability != null) Extras((Unit)p.Source, p.Target, p.Ability); else Landed(p.Source, p.Target); }
      if (p.Splash <= 0) return;
      Puff(p.Target.X, p.Target.Y);
      float share = SplashShare(p.Source as Hero);
      foreach (var m in Monsters) if (m != p.Target && !m.Dead && !m.Turncoat && m.Distance(p.Target) < p.Splash) Hit(m, p.Damage * share, p.Source, side: true);
      if (Is(p.Source as Hero, "Stormtide")) Surge((Hero)p.Source, p.Target, p.Splash);
      if (Rivalry && p.Source.Kingdom != null) foreach (var o in RivalFighters(p.Source.Kingdom)) if (o != p.Target && o.Distance(p.Target) < p.Splash) Hit(o, p.Damage * share, p.Source);
    }

    /// <summary>
    /// Credit names the hero who gets the kill when the damage itself has no attacker. Side means it was aimed at something else, such as a splash.
    /// Magic says what kind of damage it is when that isn't what the source usually deals, and pierce is the share of the armor it ignores.
    /// False when it missed or could not hurt the target.
    /// </summary>
    bool Hit(Entity target, float damage, Entity source, Hero credit = null, bool side = false, bool? magic = null, float pierce = 0)
    {
      if (target.Dead || target is Building ruin && ruin.Ruin || target is Lair inv && inv.Type.Invulnerable || target is Unit hidden && hidden.Inside || target is Hero away && (away.Flight != null || away.StoneUntil > Time)) return false;
      var unit = target as Unit;
      float dodge = (target is Monster dodger ? dodger.Type.Dodge : 0) + (unit?.Perks.Dodge ?? 0);
      if (dodge > 0 && Rng.Chance(dodge)) { Float(target.X, target.Y - target.Radius - 8, "miss", "#cbbbe8"); return false; }
      var attacker = source as Monster;
      if (target is Hero swordsman && Parries(swordsman, source)) return false;
      if (attacker != null && target is Monster && Mad(attacker, Time) && Knows(attacker.MadBy, "Glimpse Beyond")) damage *= 1.4f;
      if (attacker != null && !attacker.Dead) MonsterXp(attacker, damage * (target is Building ? .06f : .35f));
      bool spell = magic ?? DealsMagic(source);
      Resist(target, out float armor, out float resist);
      damage *= 1 - (spell ? resist : armor) * (1 - pierce);
      if (unit != null)
      {
        damage *= (1 - unit.Feels(EffectKind.Guard, Time)) * (1 - unit.Feels(EffectKind.Shield, Time));
        damage *= 1 + unit.Feels(EffectKind.Frailty, Time);
        if (source is Hero || source is Pet) damage *= 1 + Marked(source, unit);
        if (target is Pet minion && Knows(minion.Owner, "Command the Dead")) damage *= .6f;
      }
      if (target is Hero h)
      {
        if (h.Brawling != null && attacker != null) EndBrawl(h, h.Brawling, null, true);
        damage *= 1 - (h.Subclass?.DamageCut ?? 0);
        if (h.Form == BeastForm.Bear) damage *= .7f;
        if (h.Retreating && h.Class.Range <= 40 && h.Class.Key != "thief") damage *= .65f; // melee heroes keep their guard up while falling back
        if (h.Foe == null && h.FearFor <= 0 && !h.Retreating && (attacker != null && !attacker.Dead || IsTower(source) || Hostile(h.Kingdom, source) && !source.Dead)) { if (WantsToFlee(h, source)) RunFrom(h, source); else h.Foe = source; }
        damage = Endure(h, Guarded(h, damage, source), source);
      }
      NoteDamage(target, source ?? credit, damage);
      target.Hp -= damage;
      if (target is Monster watched) Tell(watched, source ?? credit, damage);
      if (source is Hero striker && !striker.Dead && target is Monster struck) SignatureHit(striker, struck, damage, side);
      if (attacker != null && target is Monster bitten) SpreadMadness(attacker, bitten);
      if (source is Unit thirsty && !thirsty.Dead)
      {
        float steal = thirsty.Perks.LifeSteal + (thirsty is Hero reveller && reveller.BloodUntil > Time ? .5f : 0);
        if (steal > 0) thirsty.Hp = Math.Min(thirsty.MaxHp, thirsty.Hp + damage * steal);
      }
      target.Flash = .12f;
      if (target is Building b) { b.HurtAt = Time; if (attacker != null) Sound("alarm", b.X, b.Y); }
      else Sound(spell ? "zap" : "hit", target.X, target.Y);
      Float(target.X, target.Y - target.Radius - 8, MathF.Round(damage).ToString(), target is Hero || target is Pet || target is Building ? "#ff8f7a" : spell ? "#d7b8ff" : "#ffffff");
      if (target is Monster m)
      {
        m.CalmFor = 0;
        if (source is Unit u && !u.Dead) { m.HitBy = u; m.HitAt = Time; if (m.Foe == null && MayFight(m)) m.Foe = u; if (!(u is Monster)) { CallHelp(m, u); if (m.Type.Behaviour == "duelist") RiderRemembers(m, u, damage); } }
      }
      if (target is Townsman struckGuard && struckGuard.Role == TownRole.Guard && struckGuard.Foe == null && Hostile(target.Kingdom, source)) struckGuard.Foe = source;
      if (target is Lair l && source is Unit raider && !raider.Dead)
        foreach (var guard in Monsters) if (guard.Home == l && !guard.Dead && !guard.Raiding && guard.Foe == null && guard.Distance(l) < 300) guard.Foe = raider;
      if (target.Hp <= 0) Die(target, source ?? credit);
      else if (target is Hero survivor) React(survivor, damage, source);
      return true;
    }

    /// <summary>False while it flees, and while the Oathless Rider rides off to recover.</summary>
    static bool MayFight(Monster m) => m.FleeFor <= 0 && !(m.Duel?.RecoverUntil > 0);

    void CallHelp(Monster m, Unit attacker)
    {
      if (m.Scouts != null) return;
      foreach (var o in Monsters)
        if (o != m && !o.Dead && o.Foe == null && MayFight(o) && o.Scouts == null && o.Type.Family == m.Type.Family && o.Distance(m) < 120) o.Foe = attacker;
    }

    /// <summary>Side names the kingdom whose god made the kill, when nobody on the map did.</summary>
    void Die(Entity dead, Entity source, Kingdom side = null)
    {
      if (dead.Dead) return;
      if (dead is Hero deathless && deathless.DeathlessUntil > Time) { deathless.Hp = 1; return; }
      if (dead is Hero dying && Spared(dying)) return;
      var hero = Credited(source);
      bool killedByMonster = source is Monster || source is Lair || source == null && !(dead is Monster || dead is Lair);

      if (dead is Building b && GrowsByItself(b))
      {
        if (MonsterPaidFor(dead, source) is Monster paid) MonsterXp(paid, 20);
        RivalSpoils(b, hero);
        NoteDeath(b, source, false);
        b.Ruin = true; b.Done = false; b.Progress = 0; b.Hp = 1; b.Coffer = 0; b.BurnFor = 0;
        Puff(b.X, b.Y);
        Log(b.Kingdom, (b.Type.Key == "house" ? "A house was destroyed" : "The " + b.Name + " was wrecked") + ". Peasants will need to rebuild it.");
        foreach (var m in Monsters) { if (m.Foe == b) m.Foe = null; if (m.Hunting == b) m.Hunting = null; }
        return;
      }
      if (dead is Monster riser && riser.Type.RiseChance > 0 && !riser.Risen && Rng.Chance(riser.Type.RiseChance))
      {
        riser.Risen = true; riser.Hp = riser.MaxHp * .5f; riser.Foe = null; riser.FleeFor = 1.5f;
        Float(riser.X, riser.Y - riser.Radius - 10, "Reassembles!", "#e6e0cf");
        return;
      }

      if (dead is Hero saved && Use(saved, "elixir"))
      {
        saved.Hp = saved.MaxHp * .5f; saved.Foe = null;
        Float(saved.X, saved.Y - 30, "Elixir of Life!", "#ffe28a");
        Say(saved, "Not today!");
        return;
      }

      dead.Dead = true;
      NoteDeath(dead, source, source == null && side != null);
      if (dead is Hero fell) // before the killer levels up from it
      {
        fell.FellAt = Time;
        fell.Fate = source == null && side != null ? "Struck down by a god" : CauseOf(fell, source);
      }
      Puff(dead.X, dead.Y);
      Sound(dead is Building || dead is Lair ? "collapse" : dead is Hero ? "herodie" : "die", dead.X, dead.Y);
      if (killedByMonster && MonsterPaidFor(dead, source) is Monster killer) MonsterXp(killer, KillXp(dead));

      RivalSpoils(dead, hero);
      switch (dead)
      {
        case Monster m: MonsterDied(m, hero, source, side ?? source?.Kingdom); break;
        case Lair l: LairDied(l, hero, source, side ?? source?.Kingdom); break;
        case Pet p: PetFell(p); break;
        case Hero h:
          if (h.Show != null) EndShow(h);
          h.Kingdom.HeroesFallen++;
          Bury(h);
          Log(h.Kingdom, h.Name + " the " + h.Class.Name + " has fallen.");
          Toast(h.Kingdom, h.Name + " has fallen");
          if (Rivalry) PayBounties(h, hero);
          break;
        case Townsman villager when villager.Role == TownRole.Villager:
          Log(villager.Kingdom, villager.Name + " was killed in the street, and " + villager.Carrying + " gold was lost.");
          break;
        case Townsman t:
          float wait = t.Role == TownRole.Peasant ? 40 : t.Role == TownRole.Guard ? 60 : 75;
          t.Kingdom.Respawns.Add(new Respawn { Role = t.Role, Post = t.Post, In = wait });
          Log(t.Kingdom, (t.Role == TownRole.Peasant ? "Peasant " : t.Role == TownRole.Guard ? "Town guard " : "Tax collector ") + t.Name + " was killed" + (t.Carrying > 0 ? ", and " + t.Carrying + " gold was lost" : "") + ". A replacement comes in " + wait + "s.");
          break;
        case Building fallen:
          Log(fallen.Kingdom, "The " + fallen.Name + " was destroyed.");
          Toast(fallen.Kingdom, "The " + fallen.Name + " was destroyed!");
          foreach (var h in Heroes) if (h.Home == fallen) h.Home = fallen.Kingdom.Keep;
          if (Rivalry) PayBounties(fallen, hero);
          if (fallen != fallen.Kingdom.Keep) break;
          if (Kingdoms.Count > 1) Fall(fallen.Kingdom); else { fallen.Kingdom.Lost = true; EndGame(false); }
          break;
      }
    }

    /// <summary>What a monster learns from a kill. Mad monsters can kill their own.</summary>
    static float KillXp(Entity dead) => dead is Hero h ? 40 + h.Level * 10 : dead is Monster m ? 25 * (1 + .5f * (m.Level - 1)) * Math.Max(.5f, m.Threat) : dead is Pet ? 10 : 20;

    void MonsterDied(Monster m, Hero hero, Entity source, Kingdom side)
    {
      var corpse = new Corpse { X = m.X, Y = m.Y, Type = m.Type, Until = Time + CorpseLasts };
      Corpses.Add(corpse);
      Aftermath(m, corpse, source);
      if (m.Type.Leader && IsGnarling(m)) ShakeGnarlings(m);
      if (hero != null) SignatureKill(hero, m);
      float scale = 1 + .25f * (m.Level - 1), xp = m.Type.Xp * scale;
      int gold = Math.Max(1, (int)MathF.Round(m.Type.Loot * scale * m.Strength * Rng.Range(.6f, 1.4f)));
      if (hero != null)
      {
        hero.Kills++;
        BondsOverKill(hero, m);
        ShareXp(hero, m, xp);
        ShareGold(hero, m, gold);
        Float(m.X, m.Y - m.Radius - 4, "+" + gold + "g", "#ffe28a");
        if (m.Type.Spoils) PaySpoils(m, hero);
      }
      else if (!(source is Monster))
      {
        ShareXp(null, m, xp, side);
        if (source is Hero || source is Pet) ShareEvenly(m, gold, side); // the killer fell first, so its gold goes to whoever is left
      }
      PayBounties(m, hero);
    }

    void LairDied(Lair l, Hero hero, Entity source, Kingdom side)
    {
      float xp = l.Type.Town || l.Type.Outbuilding ? 60 : 220;
      int spoils = (int)MathF.Round((l.MaxHp * .12f + l.Threat * 40) * (1 + Time / 1800) * Rng.Range(.85f, 1.15f));
      if (hero != null)
      {
        var crew = CrewOf(hero, l, 220);
        int share = (int)MathF.Round(spoils * .5f / (crew.Count + 1));
        GainXp(hero, xp, why: "Lairs");
        Earn(hero, spoils - share * crew.Count, "Lairs");
        foreach (var h in crew) { Earn(h, share, "Lairs"); GainXp(h, xp * .5f, why: "Lairs"); Warm(h, hero, 4); Warm(hero, h, 4); }
        Float(l.X, l.Y - l.Radius - 10, "+" + spoils + "g spoils", "#ffe28a");
      }
      else if (!(source is Monster))
      {
        ShareXp(null, l, xp, side);
        if (source is Hero || source is Pet) ShareEvenly(l, spoils, side, "Lairs");
      }
      PayBounties(l, hero);
      if (IsVillage(l)) VillageFalls(l);
      foreach (var m in Monsters) if (m.Home == l) m.Home = null;
      Log(null, "The " + l.Name + " has been destroyed" + (hero != null ? " by " + hero.Name : "") + "!");
      if (l.Type.Outbuilding) return;
      Toast(null, l.Name + " destroyed!");
      if (!l.Type.Town && LairsLeft == 0 && !Rivalry) EndGame(true);
    }

    /// <summary>How many lairs still have to fall. Sewer grates and the outbuildings of gnarling villages don't count.</summary>
    public int LairsLeft => Lairs.FindAll(l => !l.Dead && !l.Type.Town && !l.Type.Outbuilding).Count;

    /// <summary>The other heroes on the killer's side who are close enough to share the reward.</summary>
    List<Hero> CrewOf(Hero hero, Entity dead, float reach) => Heroes.FindAll(h => h != hero && !h.Dead && !h.Inside && Friendly(h.Kingdom, hero.Kingdom) && h.Distance(dead) < reach);

    /// <summary>Heroes close enough to share a kill no living hero made, or else the nearest hero anywhere. Only those of the side that made it, if one did.</summary>
    List<Hero> Heirs(Entity dead, Kingdom side)
    {
      var near = Heroes.FindAll(h => !h.Dead && !h.Inside && Ours(h) && h.Distance(dead) < SharedKillReach);
      if (near.Count == 0 && Nearest(Heroes, dead, 1e9f, Ours) is Hero one) near.Add(one);
      return near;

      bool Ours(Hero h) => side == null || Friendly(h.Kingdom, side);
    }

    /// <summary>A monster teaches this much more than its own number says, now that fewer of them come to town.</summary>
    const float KillLessons = 1.6f;

    /// <summary>The killer's share is 1.5 times a helper's.</summary>
    void ShareXp(Hero hero, Entity dead, float xp, Kingdom side = null)
    {
      var crew = hero == null ? Heirs(dead, side) : CrewOf(hero, dead, SharedKillReach);
      if (hero == null && crew.Count == 0) return;
      string why = dead is Lair ? "Lairs" : "Kills";
      if (dead is Monster) xp *= KillLessons;
      float share = xp / ((hero != null ? 1.5f : 0) + crew.Count);
      if (hero != null) GainXp(hero, share * 1.5f, why: why);
      foreach (var h in crew) GainXp(h, share, why: why);
    }

    /// <summary>Half the gold is split evenly between everyone there. The killer keeps the other half.</summary>
    void ShareGold(Hero hero, Entity dead, int gold)
    {
      var crew = CrewOf(hero, dead, SharedKillReach);
      int n = crew.Count, pool = gold * n / (2 * (n + 1));
      Earn(hero, gold - pool, "Kills");
      for (int i = 0; i < n; i++) Earn(crew[(i + dead.Id) % n], pool / n + (i < pool % n ? 1 : 0), "Kills");
    }

    void ShareEvenly(Entity dead, int gold, Kingdom side, string why = "Kills")
    {
      var heirs = Heirs(dead, side);
      for (int i = 0; i < heirs.Count; i++) Earn(heirs[i], gold / heirs.Count + (i < gold % heirs.Count ? 1 : 0), why);
    }

    /// <summary>A bounty goes to the hero who made the kill. Otherwise the gold goes back to the treasury.</summary>
    void PayBounties(Entity target, Hero hero)
    {
      foreach (var b in Bounties)
      {
        if (b.Done || b.Target != target) continue;
        b.Done = true;
        if (hero != null && hero.Kingdom == b.Kingdom)
        {
          Earn(hero, b.Reward, "Bounties");
          NoteBounty(b, hero);
          Float(hero.X, hero.Y - 28, "+" + b.Reward + " bounty", "#e8b94a");
          Log(b.Kingdom, hero.Name + " claimed a " + b.Reward + " gold bounty.");
        }
        else
        {
          b.Kingdom.Gold += b.Reward;
          Add(b.Kingdom.Ledger.GoldIn, "Returned bounties", b.Reward);
          NoteBounty(b, null);
          Log(b.Kingdom, "Bounty of " + b.Reward + " returned to the treasury.");
        }
      }
    }

    /// <summary>The monster paid for a kill: the killer if it still lives, else the nearest of its family, else the nearest monster.</summary>
    Monster MonsterPaidFor(Entity dead, Entity source)
    {
      var m = source as Monster;
      if (m != null && !m.Dead) return m;
      return (m != null ? Nearest(Monsters, dead, 1e9f, o => o.Type.Family == m.Type.Family) : null) ?? Nearest(Monsters, dead, 1e9f);
    }
  }
}
