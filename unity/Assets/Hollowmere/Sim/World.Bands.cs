using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The bands that lairs send into the wilds. How many and how strong follows from the lair's role, so a new kind of lair only has to name one.
  public sealed partial class World
  {
    /// <summary>Every is the seconds between a lair's bands. Party is how many of them take a party of heroes: in the first ten minutes, to minute 15, and after that. Visits is how many head for the town instead.</summary>
    sealed class BandHabits { public float Every, Visits; public float[] Party; }
    static readonly Dictionary<LairRole, BandHabits> Bands = new Dictionary<LairRole, BandHabits>
    {
      [LairRole.MajorFoe] = new BandHabits { Every = 480, Party = new[] { 0f, 0, 0 } },
      [LairRole.Harasser] = new BandHabits { Every = 150, Party = new[] { .5f, .75f, .75f } },
      [LairRole.Roamer] = new BandHabits { Every = 75, Party = new[] { 0f, .5f, .75f }, Visits = .06f },
    };
    const int BandsOfOneLair = 3, FewLairs = 4, LargestBand = 10;
    const float EarlyBands = 600, LeveledBands = 900, PartyMost = 4, FirstBandVisit = 180;

    void SendBands(Lair l, float dt)
    {
      if (!Bands.TryGetValue(l.Type.Role, out var habits)) return;
      if (l.BandIn == 0) { l.BandIn = BandGap(l, habits) * Rng.Range(.2f, 1); return; }
      if ((l.BandIn -= dt) > 0) return;
      l.BandIn = BandGap(l, habits);
      var roaming = new HashSet<Band>();
      foreach (var m in Monsters) if (!m.Dead && m.Band?.From == l) roaming.Add(m.Band);
      if (roaming.Count >= BandsOfOneLair) return;
      bool party = Rng.Chance(habits.Party[Time < EarlyBands ? 0 : Time < LeveledBands ? 1 : 2]);
      SendBandFrom(l, party, Time >= FirstBandVisit && Rng.Chance(habits.Visits));
    }

    /// <summary>Harassers hold back in the first ten minutes. When few lairs are left, those send twice as many so heroes don't run out of fights.</summary>
    float BandGap(Lair l, BandHabits habits)
    {
      float gap = habits.Every * Rng.Range(.7f, 1.3f);
      if (l.Type.Role == LairRole.MajorFoe) return gap;
      if (l.Type.Role == LairRole.Harasser && Time < EarlyBands) return gap * 2;
      return Time >= EarlyBands && LairsLeft < FewLairs ? gap / 2 : gap;
    }

    void SendBandFrom(Lair l, bool party, bool visits)
    {
      // small bands stay easy so that new heroes always find something they can beat
      int level = party ? Math.Min(SpawnLevelMax, BirthLevel() + (Time >= LeveledBands ? 2 : 0)) : Math.Min(3, BirthLevel());
      float target = party ? Rng.Range(1.5f, Time < EarlyBands ? 2.5f : PartyMost) : Rng.Range(.5f, 1), sent = 0;
      var spot = visits ? null : BandGround(l, party);
      if (spot == null && !visits) return;
      var band = spot == null ? null : new Band { X = spot.Value.X, Y = spot.Value.Y, From = l };
      int count = 0;
      while (count < LargestBand)
      {
        string kind = BandKind(l, ref level);
        float heroes = GameData.Monsters[kind].HeroesNeeded;
        if (count > 0 && sent + heroes / 2 > target) break;
        var m = Hatch(kind, l.X, l.Y, l.Radius + 8, Region.Power, level);
        sent += heroes;
        count++;
        if (band == null) { m.Home = l; Raid(m); }
        else { m.Band = band; m.Goal = spot; band.Size = count; }
      }
    }

    /// <summary>A kind from this lair in the form it has at that level. Where that form is a leader or takes more than a party of heroes, a younger one goes instead.</summary>
    string BandKind(Lair l, ref int level)
    {
      var t = GameData.Monsters[AtAge(PickMonster(BreedOf(l)), level)];
      while (t.EvolvesTo != null && level >= t.EvolveLevel)
      {
        var next = GameData.Monsters[t.EvolvesTo];
        if (next.Leader || next.HeroesNeeded > PartyMost) { level = t.EvolveLevel - 1; break; }
        t = next;
      }
      return t.Key;
    }

    /// <summary>Somewhere between the lair and the nearest town. Small bands come closer to it than those that take a party.</summary>
    Point? BandGround(Lair l, bool party)
    {
      var keep = NearestRealm(l.X, l.Y).Keep;
      for (int i = 0; i < 30; i++)
      {
        float along = party ? Rng.Range(.15f, .55f) : Rng.Range(.35f, .75f), a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(0, 350);
        float x = Map.ClampX(l.X + (keep.X - l.X) * along + Maths.Cos(a) * d, 80), y = Map.ClampY(l.Y + (keep.Y - l.Y) * along + Maths.Sin(a) * d, 80);
        if (!Buildings.Exists(b => !b.Dead && b.Distance(x, y) < (party ? 600 : 420))) return new Point(x, y);
      }
      return null;
    }
  }
}
