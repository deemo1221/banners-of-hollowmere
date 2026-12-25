using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The Fallen Star, who drops onto the enemy's back row and shines for a while. Its key in GameData is still "star", after the Starseer it took over from.
  public sealed partial class World
  {
    const string FallingStar = "Falling Star";
    const float LeapEvery = 12;

    bool Shining(Hero h) => h.ShineUntil > Time;

    static float LeapReach(Hero h) => Knows(h, "Long Fall") ? 320 : 260;

    /// <summary>Makes it shine this many seconds longer than now.</summary>
    void Blaze(Hero h, float seconds) { h.ShineUntil = Math.Max(h.ShineUntil, Time + seconds); h.Lit = true; }

    void UpdateStar(Hero h)
    {
      if (h.Lit && !Shining(h)) GoDim(h);
      if (h.Flight != null || Running(h, FallingStar)) return;
      if (OnTheRun(h)) LeapToSafety(h);
      else if (h.Foe != null) TryToLeap(h);
    }

    // ---------- the leap ----------

    void TryToLeap(Hero h)
    {
      bool second = Running(h, "Second Fall");
      if (Knows(h, "Come to My Light"))
      {
        var falling = Nearest(Heroes, h, LeapReach(h), o => !o.Inside && o.HpShare < .3f && o.Distance(h) > 50 && Friendly(o.Kingdom, h.Kingdom) && Nearest(Monsters, o, 80, m => !m.Turncoat) != null);
        if (falling != null) { Leap(h, falling, true, second); return; }
      }
      // it lets someone else draw their attention first
      if (!second && Time - h.FightFrom < 3 && !(h.Foe is Unit busy && busy.Foe is Unit other && other != h)) return;
      var target = LeapTarget(h);
      if (target != null) Leap(h, target, true, second);
    }

    /// <summary>On the run it doesn't drop onto an enemy. It leaps to the nearest friend with no monster around, and lands without a blow or a shine.</summary>
    void LeapToSafety(Hero h)
    {
      if (Nearest(Monsters, h, 45, m => !m.Turncoat) == null) return;
      var friend = Nearest(Heroes, h, LeapReach(h), o => !o.Inside && o.Distance(h) > 90 && Friendly(o.Kingdom, h.Kingdom) && Nearest(Monsters, o, 90, m => !m.Turncoat) == null);
      if (friend == null) return;
      SetTimer(h, FallingStar, LeapEvery);
      Leap(h, friend, false);
    }

    /// <summary>Healers first, then archers and casters, then whoever it is fighting. Two Fallen Stars don't pick the same one from the back row.</summary>
    Unit LeapTarget(Hero h)
    {
      Unit best = null;
      float bestValue = float.MaxValue, reach = LeapReach(h);
      foreach (var e in FoesOf(h))
      {
        if (!(e is Unit u) || u.Inside || u.Distance(h) - u.Radius > reach || !h.Kingdom.Seen(u.X, u.Y)) continue;
        int row = !(u is Monster m) ? u.Range > 40 ? 1 : 2 : m.Type.Heal > 0 ? 0 : InBackRow(m.Type) ? 1 : 2;
        if (row == 2 && u != h.Foe || row < 2 && Heroes.Exists(o => o != h && !o.Dead && o.Class == h.Class && (o.Foe == u || o.Flight?.To == u))) continue;
        float value = row * 1000 + u.Distance(h);
        if (value < bestValue) { bestValue = value; best = u; }
      }
      return best;
    }

    void Leap(Hero h, Unit to, bool strikes, bool second = false)
    {
      if (strikes) SetTimer(h, FallingStar, LeapEvery);
      if (second) SetTimer(h, "Second Fall", 0);
      h.Flight = new Flight { To = to, FromX = h.X, FromY = h.Y, X = to.X, Y = to.Y, LeftAt = Time, LandsAt = Time + .25f + h.Distance(to) / 700, Strikes = strikes, Second = second };
      LoseTrackOf(h, .5f);
      Puff(h.X, h.Y);
      Sound("cast", h.X, h.Y);
    }

    void Fly(Hero h)
    {
      var f = h.Flight;
      if (!f.To.Dead && !f.To.Inside) { f.X = f.To.X; f.Y = f.To.Y; }
      float share = Clamp((Time - f.LeftAt) / (f.LandsAt - f.LeftAt), 0, 1);
      float dx = f.X - f.FromX, dy = f.Y - f.FromY, d = Math.Max(1, MathF.Sqrt(dx * dx + dy * dy)), way = Math.Max(0, d - f.To.Radius - h.Radius - 2);
      h.X = Map.ClampX(f.FromX + dx / d * way * share, 10);
      h.Y = Map.ClampY(f.FromY + dy / d * way * share, 10);
      h.Facing = dx < 0 ? -1 : 1;
      if (share < 1) return;
      h.Flight = null;
      if (f.Strikes) TouchDown(h, f, d); else Puff(h.X, h.Y);
    }

    void TouchDown(Hero h, Flight f, float flown)
    {
      float bonus = h.LandingBonus, radius = bonus >= 1 && Knows(h, "Blaze of Glory") ? 90 : 45, stun = flown > 200 && Knows(h, "Long Fall") ? 2 : 1;
      h.LandingBonus = 0;
      h.LastAttack = Time;
      Burst(f.X, f.Y, radius, "#fff0b0");
      Sound("boom", f.X, f.Y);
      if (bonus > 0) Float(h.X, h.Y - 34, "+" + MathF.Round(bonus * 100) + "%", "#ffe28a");
      if (Knows(h, "Ember Trail")) BurnTheWay(h, f, flown);
      bool dazzles = Knows(h, "Dazzle");
      foreach (var o in HitAround(h, f.X, f.Y, radius, DamageOf(h) * 1.8f * (1 + bonus), magic: true))
      {
        if (o == f.To) Stun(o, stun, h); else Affect(o, EffectKind.Chill, .4f, 3, h);
        if (dazzles) Affect(o, EffectKind.Blind, .25f, 4, h);
      }
      if (Knows(h, "Crater")) Leave(h, PatchKind.Crater, f.X, f.Y, 45, 4);
      if (Knows(h, "Gentle Landing")) foreach (var o in Company(h, 100)) Shelter(o, "Gentle Landing", o.MaxHp * .1f, o.MaxHp * .1f, 6, h);
      bool guard = Is(h, "Evening Guard");
      if (guard) Provoke(h, 100);
      h.ShineAdded = 0;
      Blaze(h, guard ? 8 : 5);
      if (!f.To.Dead && !(f.To is Hero friend && Friendly(friend.Kingdom, h.Kingdom))) h.Foe = f.To;
      else if (f.To.Dead && !f.Second && Knows(h, "Second Fall")) { SetTimer(h, "Second Fall", 3); SetTimer(h, FallingStar, 0); }
    }

    void BurnTheWay(Hero h, Flight f, float flown)
    {
      float dx = (f.X - f.FromX) / flown, dy = (f.Y - f.FromY) / flown;
      foreach (var m in Monsters)
      {
        if (m == f.To || m.Dead || m.Turncoat || !OnTheWay(m, f.FromX, f.FromY, dx, dy, flown)) continue;
        if (Hit(m, DamageOf(h) * .6f, h, side: true, magic: true)) Affect(m, EffectKind.Rot, DamageOf(h) * .3f, 3, h);
      }
    }

    // ---------- the shine ----------

    void StokeLanding(Hero h, int hits) => h.LandingBonus = Math.Min(1, h.LandingBonus + .1f * hits);

    void FeedTheFire(Hero h)
    {
      if (!Shining(h) || h.ShineAdded >= 6 || !Knows(h, "Feed the Fire")) return;
      h.ShineAdded += 1.5f;
      h.ShineUntil += 1.5f;
    }

    void GoDim(Hero h)
    {
      h.Lit = false;
      if (Knows(h, "Dying Light"))
      {
        Burst(h.X, h.Y, 80, "#8898c8");
        foreach (var m in MonstersIn(h.X, h.Y, 80)) Affect(m, EffectKind.Chill, .4f, 3, h);
      }
      var friend = Nearest(Heroes, h, 500, o => !o.Inside && Friendly(o.Kingdom, h.Kingdom));
      if (friend == null || h.Distance(friend) < 90) return;
      if (h.Foe != null && h.Distance(friend) < LeapReach(h) && Knows(h, "Rise Again")) Leap(h, friend, false);
      else h.HomewardUntil = Time + 5;
    }

    /// <summary>Waits for its moment to leap, and cuts its way back to the others once it is dim.</summary>
    bool StarMoves(Hero h, float dt)
    {
      if (h.Flight != null) return true;
      if (h.HomewardUntil > Time && !Shining(h))
      {
        var friend = Nearest(Heroes, h, 500, o => !o.Inside && Friendly(o.Kingdom, h.Kingdom));
        if (friend == null || h.Distance(friend) < 70) { h.HomewardUntil = 0; return false; }
        if (InReach(h, h.Foe, 0) && h.Cooldown <= 0) return false;
        Step(h, friend.X, friend.Y, h.Speed, dt);
        return true;
      }
      return !Running(h, FallingStar) && Time - h.FightFrom < 3 && h.Foe is Monster && h.Distance(h.Foe) is float gap && gap > 110 && gap < LeapReach(h);
    }

    // ---------- skills ----------

    bool ThrowShard(Hero h)
    {
      var target = Nearest(Monsters, h, 160, m => !m.Turncoat && InBackRow(m.Type));
      if (target == null || h.Foe == null) return false;
      Burst(target.X, target.Y, 18, "#fff0b0");
      if (Hit(target, Blow(h) * 1.8f, h, magic: true)) Affect(target, EffectKind.Silence, 1, 2, h);
      return true;
    }

    bool BurnBright(Hero h)
    {
      if (Shining(h) || h.HpShare < .25f || h.Foe == null || Nearest(Monsters, h, 60, m => !m.Turncoat) == null) return false;
      h.Hp -= h.MaxHp * .1f;
      Blaze(h, 3);
      Burst(h.X, h.Y, 40, "#fff0b0");
      return true;
    }

    bool ShockWave(Hero h, string color)
    {
      if (h.Foe == null || h.Distance(h.Foe) > 60 + h.Foe.Radius) return false;
      h.LastAttack = Time;
      Burst(h.X, h.Y, 60, color);
      HitAround(h, h.X, h.Y, 60, Blow(h) * 1.6f);
      if (Shining(h)) StokeLanding(h, 3);
      return true;
    }

    bool Skyfall(Hero h)
    {
      if (h.Foe == null) return false;
      var targets = Monsters.FindAll(m => !m.Dead && !m.Turncoat && InBackRow(m.Type) && m.Distance(h) < 200);
      if (targets.Count == 0) return false;
      for (int i = 0; i < 3; i++)
      {
        var m = targets[i % targets.Count];
        if (m.Dead) continue;
        Burst(m.X, m.Y, 24, "#fff0b0");
        Hit(m, Blow(h) * 1.2f, h, magic: true);
      }
      return true;
    }

    /// <summary>It waits for the last action it can take while it shines.</summary>
    bool Supernova(Hero h)
    {
      if (!Shining(h) || h.ShineUntil - Time > TurnOf(h) || Nearest(Monsters, h, 90, m => !m.Turncoat) == null) return false;
      h.LastAttack = Time;
      Burst(h.X, h.Y, 90, "#ffffff");
      Sound("boom", h.X, h.Y);
      HitAround(h, h.X, h.Y, 90, Blow(h) * 3.5f, magic: true);
      h.ShineUntil = Time;
      return true;
    }

    bool RingBell(Hero h, string color)
    {
      if (h.Foe == null || Nearest(Monsters, h, 120, m => m.Foe != h && !m.Turncoat) == null) return false;
      Burst(h.X, h.Y, 120, color);
      Provoke(h, 120);
      return true;
    }

    bool SingVesper(Hero h, string color)
    {
      var near = Company(h, 120);
      if (!near.Exists(o => o.HpShare < .75f)) return false;
      Burst(h.X, h.Y, 120, color);
      foreach (var o in near) { Mend(o, o.MaxHp * .08f, h); FreeFromSlows(o); o.FearFor = 0; }
      return true;
    }

    bool PlantStar(Hero h)
    {
      if (h.Foe == null || h.Distance(h.Foe) > 100) return false;
      Leave(h, PatchKind.NorthStar, h.X, h.Y, 100, 8);
      Burst(h.X, h.Y, 100, "#fff0b0");
      return true;
    }
  }
}
