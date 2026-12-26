using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Bounties that are too much for one hero. Whoever takes one waits near the target until enough others are there, and then they all attack together.
  public sealed partial class World
  {
    /// <summary>A target this many times as strong as an average hero needs a band. The band sets out once it is BandWanted times as strong as the target,
    /// or after BandPatience seconds if it is at least BandMin times as strong. Below BandBreaks it gives up.</summary>
    const float BandFrom = 1.5f, BandWanted = 2.2f, BandMin = 1.6f, BandBreaks = .6f, BandPatience = 60;
    const float MusterDistance = 470, MusterReach = 170, BandReach = 420, NearLair = 200;

    /// <summary>How tempting the gold is before a hero's own greed: 0 up to 75 gold and 1 from 400.</summary>
    static float Pull(Bounty b) => Clamp((b.Reward - 75) / 325f, 0, 1);

    /// <summary>What a band has to beat: a lair with its guards, or a guard and those with it. 0 for anything else.</summary>
    float BandFoes(Bounty b)
    {
      if (b.Done || b.Target == null || b.Target.Dead) return 0;
      if (b.Target is Lair l) return LairStrength(l, b.Kingdom);
      return b.Target is Monster m ? GuardedBy(m, b.Kingdom) : 0;
    }

    /// <summary>The strength of the lair a monster stands guard at, with its other guards. 0 if it is away from home.</summary>
    float GuardedBy(Monster m, Kingdom k) =>
      m.Home != null && !m.Home.Dead && !m.Raiding && m.Hunting == null && !m.Home.Type.Town && m.Distance(m.Home) < m.Home.Radius + NearLair && k.Seen(m.Home.X, m.Home.Y) ? LairStrength(m.Home, k) : 0;

    bool NeedsBand(Bounty b)
    {
      if (b.Target == null || NearBuilding(b.AtX, b.AtY, NearTown)) return false;
      float sum = 0;
      int count = 0;
      foreach (var h in Heroes) if (!h.Dead && h.Kingdom == b.Kingdom) { sum += Power(h); count++; }
      return count > 1 && BandFoes(b) > BandFrom * sum / count;
    }

    /// <summary>The strength of everyone who might come along: whoever is on it, and part of the heroes who are free. The more gold, the more of them.</summary>
    float MightCome(Hero h, Bounty b)
    {
      float free = 0, sure = 0;
      foreach (var o in Heroes)
      {
        if (o.Dead || o.Kingdom != b.Kingdom) continue;
        if (o == h || GoesFor(o, b) > 0) sure += StrengthOf(o);
        else if (o.Bounty == null) free += StrengthOf(o);
      }
      return sure + free * (.4f + .5f * Pull(b));
    }

    /// <summary>Where a band gathers: on the town's side of the target, out of its guards' sight.</summary>
    Point MusterAt(Bounty b)
    {
      var keep = b.Kingdom.Keep;
      float far = Math.Max(1, keep.Distance(b.AtX, b.AtY)), off = Math.Min(MusterDistance, far * .6f);
      return new Point(b.AtX + (keep.X - b.AtX) / far * off, b.AtY + (keep.Y - b.AtY) / far * off);
    }

    void WaitForBand(Hero h, Bounty b)
    {
      var at = MusterAt(b);
      if (h.Distance(at) < MusterReach * .6f) { h.Goal = null; return; }
      float turn = h.Id * 2.4f, off = 20 + h.Id % 5 * 12; // everyone has a spot of their own
      Go(h, at.X + Maths.Cos(turn) * off, at.Y + Maths.Sin(turn) * off, GoalKind.Bounty, b.Target);
    }

    /// <summary>The strength of a bounty's heroes within reach of a spot.</summary>
    float BandAt(Bounty b, float x, float y, float reach)
    {
      float s = 0;
      foreach (var h in Heroes) if (Fit(h) && !h.Dead && GoesFor(h, b) > 0 && h.Distance(x, y) < reach) s += StrengthOf(h);
      return s;
    }

    /// <summary>The bounty a hero is after with its band, if this foe is one the band faces together: near the target once they attack, and wherever they gather before that.</summary>
    Bounty FacesWithBand(Hero h, Entity foe)
    {
      var b = h.Bounty ?? h.Following?.Bounty ?? (Follows(h) ? h.Party.Leader.Bounty : null);
      if (b == null || b.Done || b.Target == null || b.Target.Dead) return null;
      if (b.Marching) return foe.Distance(b.AtX, b.AtY) < BandReach && h.Distance(b.AtX, b.AtY) < MusterDistance + MusterReach ? b : null;
      return b.WaitingSince > 0 && h.Distance(MusterAt(b)) < MusterReach ? b : null;
    }

    /// <summary>A band stands together for as long as it can win, so nobody runs alone.</summary>
    bool BandLoses(Bounty b, Entity foe)
    {
      if (b.Marching) return BandAt(b, b.AtX, b.AtY, MusterDistance + MusterReach) < BandFoes(b) * BandBreaks;
      var at = MusterAt(b);
      return BandAt(b, at.X, at.Y, MusterReach * 1.5f) < StrengthAt(foe, b.Kingdom) * BandMin;
    }

    void UpdateMusters()
    {
      if (Tally.Ticks % 15 != 0) return;
      foreach (var b in Bounties)
      {
        if (b.Done || b.Target == null || b.Target.Dead) continue;
        if (b.Marching)
        {
          if (Time - b.MarchedAt > 5 && BandLoses(b, b.Target)) { b.Marching = false; b.WaitingSince = 0; }
          continue;
        }
        if (!NeedsBand(b)) { b.WaitingSince = 0; continue; }
        var at = MusterAt(b);
        float here = BandAt(b, at.X, at.Y, MusterReach), foes = BandFoes(b);
        if (here == 0) { b.WaitingSince = 0; continue; }
        if (b.WaitingSince == 0) b.WaitingSince = Time;
        bool late = Time - b.WaitingSince > BandPatience;
        if (here >= foes * BandWanted || late && here >= foes * BandMin) March(b, at);
        else if (late) GiveUp(b, at);
      }
    }

    void March(Bounty b, Point at)
    {
      b.Marching = true;
      b.MarchedAt = Time;
      b.WaitingSince = 0;
      int count = 0;
      foreach (var h in Heroes)
      {
        if (h.Dead || !Fit(h) || GoesFor(h, b) == 0 || h.Distance(at) >= MusterReach) continue;
        count++;
        h.ThinkIn = 0;
        if (h.Bounty == b) Say(h, count == 1 ? "That's enough of us. Go!" : "Together now!");
      }
      Log(b.Kingdom, count + " heroes attack the " + b.Target.Name + " together.");
    }

    /// <summary>Too few came, so they go home for now. More gold brings them back at once.</summary>
    void GiveUp(Bounty b, Point at)
    {
      b.WaitingSince = 0;
      foreach (var h in Heroes)
      {
        if (h.Dead || h.Bounty != b || h.Distance(at) >= MusterReach) continue;
        Shun(h, b, 60);
        h.Bounty = null;
        h.Goal = null;
        Say(h, "Too few of us came.");
      }
    }
  }
}
