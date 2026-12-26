using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // God powers: spells the player casts through a temple, for gold.
  public sealed partial class World
  {
    /// <summary>Powers that have been cast and are still falling or lasting.</summary>
    public readonly List<PowerAtWork> PowersAtWork = new List<PowerAtWork>();
    const float ClickReach = 24;

    public static bool IsTemple(Building b) => b.Type.Faith != null && b.Type.Hero != null;
    public static int TempleUpgradeCost(int level) => level < GameData.TempleCost.Length ? GameData.TempleCost[level] : 0;

    // ---------- the player's side ----------

    void UpgradeTemple(Kingdom k, Building b)
    {
      if (b == null || !IsTemple(b) || !b.Standing || b.TempleLevel >= 3) return;
      int level = b.TempleLevel + 1;
      if (b.Order != null) { Toast(k, "Peasants are already working on this temple."); return; }
      if (k.KeepTier < level) { Toast(k, "Upgrade the Crown Keep to tier " + level + " first."); return; }
      if (k.Gold < TempleUpgradeCost(level)) { Toast(k, "Not enough gold to raise the temple."); return; }
      k.Gold -= TempleUpgradeCost(level);
      b.Order = new WorkOrder { Kind = WorkKind.Temple, Work = GameData.TempleWork[level] };
      Log(k, "Peasants begin work: level " + level + " " + b.Name + ".");
    }

    /// <summary>Why the power cannot be cast right now, or null if it can.</summary>
    public string PowerProblem(Building temple, PowerType power)
    {
      if (temple.Type.Key != power.Temple || !temple.Standing) return "The temple is not standing.";
      if (temple.TempleLevel < power.Level) return "Needs temple level " + power.Level + ".";
      float wait = temple.PowerReadyAt[power.Level] - Time;
      if (wait > 0) return "Ready in " + MathF.Ceiling(wait) + "s.";
      return temple.Kingdom.Gold < power.Cost ? "Not enough gold." : null;
    }

    /// <summary>The kingdom's temple that can cast this power soonest, or null if none has the level for it.</summary>
    public Building TempleFor(Kingdom k, PowerType power)
    {
      Building best = null;
      foreach (var b in Buildings)
        if (b.Kingdom == k && b.Type.Key == power.Temple && b.Standing && b.TempleLevel >= power.Level && (best == null || b.PowerReadyAt[power.Level] < best.PowerReadyAt[power.Level])) best = b;
      return best;
    }

    void CastPower(Kingdom k, Building temple, string key, float x, float y)
    {
      if (temple == null || key == null || !GameData.Powers.TryGetValue(key, out var power)) return;
      if (!(x >= 0 && y >= 0 && x <= Map.Width && y <= Map.Height)) return;
      string problem = PowerProblem(temple, power);
      if (problem != null) { Toast(k, problem); return; }
      Unit target = null;
      var at = new Townsman { X = x, Y = y }; // only a spot to measure from
      if (power.Target == PowerTarget.Hero)
      {
        target = Nearest(Heroes, at, ClickReach, h => !h.Inside && Friendly(h.Kingdom, k));
        if (target == null) { Toast(k, "Click on a hero."); return; }
      }
      else if (power.Target == PowerTarget.Monster)
      {
        target = Nearest(Monsters, at, ClickReach, m => k.Seen(m.X, m.Y));
        if (target == null) { Toast(k, "Click on a monster you can see."); return; }
      }
      else if (!power.ReachesFog && !k.Seen(x, y)) { Toast(k, "That land is unexplored."); return; }
      if (target != null) { x = target.X; y = target.Y; }
      k.Gold -= power.Cost;
      temple.PowerReadyAt[power.Level] = Time + power.Every;
      Log(k, "The " + temple.Name + " casts " + power.Name + ".");
      Float(x, y - 30, power.Name, power.Color);
      Sound("power", x, y);
      if (power.Delay > 0) PowersAtWork.Add(new PowerAtWork { Type = power, Kingdom = k, X = x, Y = y, StartsAt = Time + power.Delay, EndsAt = Time + power.Delay });
      else Land(power, k, x, y, target);
    }

    // ---------- what they do ----------

    /// <summary>Powers grow with the monsters.</summary>
    float PowerStrength => 1 + Time / 1200;

    List<Monster> MonstersIn(float x, float y, float reach) => Monsters.FindAll(m => !m.Dead && m.Distance(x, y) < reach + m.Radius);
    List<Hero> HeroesIn(Kingdom k, float x, float y, float reach) => Heroes.FindAll(h => !h.Dead && !h.Inside && Friendly(h.Kingdom, k) && h.Distance(x, y) < reach + h.Radius);

    void Land(PowerType power, Kingdom k, float x, float y, Unit target = null)
    {
      Burst(x, y, power.Radius, power.Color, power.Key);
      var monsters = MonstersIn(x, y, power.Radius);
      var heroes = HeroesIn(k, x, y, power.Radius);
      switch (power.Key)
      {
        case "dawnsmercy": foreach (var h in heroes) { Thank(h); Mend(h, h.MaxHp * .3f); } break;
        case "blindingnoon": foreach (var m in monsters) { Smite(m, Undead(m) ? 220 : 100, k); Affect(m, EffectKind.Chill, .5f, 5); } break;
        case "solarlance": foreach (var m in monsters) Smite(m, Undead(m) ? 600 : 400, k); break;

        case "moonlitpath": k.Reveal(x, y, 13, Time); break;
        case "undertow":
          foreach (var m in monsters) { m.X += (x - m.X) * .7f; m.Y += (y - m.Y) * .7f; Affect(m, EffectKind.Chill, .5f, 6, null); }
          break;
        case "hightide": Linger(12); break;

        case "starsight": k.Reveal(x, y, 11, Time); foreach (var m in monsters) Affect(m, EffectKind.Mark, .25f, 12); break;
        case "fallingstar": Sound("boom", x, y); foreach (var m in monsters) { Smite(m, 320, k); Affect(m, EffectKind.Chill, .4f, 4); } break;
        case "constellation": foreach (var h in heroes) Inspire(h, .6f, 20); break;

        case "stoneskin":
          foreach (var h in heroes) { Thank(h); Affect(h, EffectKind.Shield, .3f, 10); }
          break;
        case "tremor": foreach (var m in monsters) { Smite(m, 150, k); Affect(m, EffectKind.Chill, .5f, 5); } break;
        case "mountainsmend":
          foreach (var b in Buildings)
          {
            if (b.Dead || b.Kingdom != k || b.Distance(x, y) > power.Radius + b.Radius || !b.Done && !b.Ruin) continue;
            if (b.Ruin) { b.Ruin = false; b.Done = true; b.Progress = 1; }
            b.Hp = b.MaxHp; b.BurnFor = 0;
            Puff(b.X, b.Y);
          }
          break;

        case "bloom": foreach (var h in heroes) { Thank(h); Mend(h, h.MaxHp * .25f); Cure(h); } break;
        case "graspingroots": foreach (var m in monsters) { Smite(m, 80, k); Affect(m, EffectKind.Chill, .6f, 8); } break;
        case "thornstorm": Linger(12); break;

        case "gravewhisper": foreach (var m in monsters) if (!m.Type.Leader || Rng.Chance(.5f)) Frighten(m, 6); break;
        case "soulharvest": foreach (var m in monsters) if (m.HpShare < .35f) Hurt(m, m.Hp + 1, k); else Smite(m, 90, k); break;
        case "deathless": foreach (var h in heroes) { Thank(h); h.DeathlessUntil = Time + 12; Float(h.X, h.Y - 30, "Deathless", power.Color); } break;

        case "brinesurge": foreach (var m in monsters) { Push(m, x, y, 70); Smite(m, 30, k); } break;
        case "deephunger":
          Monster strongest = null;
          foreach (var m in monsters) if (strongest == null || m.Threat * m.Hp > strongest.Threat * strongest.Hp) strongest = m;
          if (strongest == null) break;
          Burst(strongest.X, strongest.Y, 30, power.Color);
          Hurt(strongest, strongest.MaxHp * .4f, k);
          Stun(strongest, 3);
          break;
        case "drowningdream": foreach (var m in monsters) { Smite(m, 120, k); Affect(m, EffectKind.Chill, .6f, 10); Affect(m, EffectKind.Mark, .6f, 10); Float(m.X, m.Y - m.Radius - 10, "Dreaming", power.Color); } break;

        case "whispers": for (int i = 0; i < monsters.Count && i < 5; i++) Madden(monsters[i], 6); break;
        case "unmaking": Hurt((Monster)target, target.Hp * .5f, k); break;
        case "stareater": Linger(7); break;

        case "royaldecree": foreach (var h in heroes) { h.FearFor = 0; h.RunsHome = false; Inspire(h, .2f, 10); } break;
        case "kingsbargain": var lucky = (Hero)target; Thank(lucky, 3); GainXp(lucky, XpNeeded(lucky) - lucky.Xp + 1, true, "God powers"); break;
        case "masqueofblood": foreach (var h in heroes) { Thank(h); h.BloodUntil = Time + 20; } break;
        default: throw new InvalidOperationException("Nobody has written what the power " + power.Key + " does.");
      }

      void Linger(float seconds) => PowersAtWork.Add(new PowerAtWork { Type = power, Kingdom = k, X = x, Y = y, StartsAt = Time, EndsAt = Time + seconds, NextTick = Time + 1 });
    }

    void Inspire(Hero h, float attack, float seconds)
    {
      Thank(h);
      Affect(h, EffectKind.Fury, attack, seconds);
    }

    /// <summary>What a power does once a second while it lasts.</summary>
    void TickPower(PowerAtWork p)
    {
      foreach (var m in MonstersIn(p.X, p.Y, p.Type.Radius))
        switch (p.Type.Key)
        {
          case "hightide": Smite(m, 40, p.Kingdom); break;
          case "thornstorm": Affect(m, EffectKind.Chill, .4f, 1.5f, null); Smite(m, 45, p.Kingdom); break;
          case "stareater":
            float pull = Math.Min(1, 40 / Math.Max(1, m.Distance(p.X, p.Y)));
            m.X += (p.X - m.X) * pull; m.Y += (p.Y - m.Y) * pull;
            Smite(m, 55, p.Kingdom);
            break;
        }
      if (p.Type.Key == "hightide") foreach (var h in HeroesIn(p.Kingdom, p.X, p.Y, p.Type.Radius)) { Thank(h, 1 / 6f); h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * .05f); }
    }

    void UpdatePowers()
    {
      for (int i = PowersAtWork.Count - 1; i >= 0; i--)
      {
        var p = PowersAtWork[i];
        if (p.NextTick > 0) { if (Time >= p.NextTick) { p.NextTick++; TickPower(p); } }
        else if (Time >= p.StartsAt) Land(p.Type, p.Kingdom, p.X, p.Y);
        if (Time >= p.EndsAt) PowersAtWork.RemoveAt(i);
      }
    }

    void Smite(Monster m, float damage, Kingdom by) => Hurt(m, damage * PowerStrength, by);

    /// <summary>Damage from a god: armor does not help, and no hero gets the kill.</summary>
    void Hurt(Monster m, float damage, Kingdom by)
    {
      if (m.Dead) return;
      damage = MathF.Round(damage);
      by.Ledger.GodPowerDamage += Math.Min(damage, m.Hp);
      m.Hp -= damage;
      m.Flash = .15f; m.CalmFor = 0; m.HitAt = Time;
      Float(m.X + Rng.Range(-4, 4), m.Y - m.Radius - 8, damage.ToString(), "#ffe9a8");
      if (m.Hp <= 0) Die(m, null, by);
    }
  }
}
