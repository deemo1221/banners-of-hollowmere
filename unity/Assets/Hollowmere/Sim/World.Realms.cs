using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Several kingdoms on one map: where they start, who is on whose side, and what rivals do to each other.
  public sealed partial class World
  {
    const float LairFromKeep = .85f, KeepOval = .34f, TowerCoversOwn = 190;

    public bool Rivalry => Setup.Mode == MatchMode.Rivals;

    /// <summary>On the same side. Allied kingdoms share what they see, heal each other's heroes and never fight.</summary>
    public bool Friendly(Kingdom a, Kingdom b) => a == b || a != null && b != null && !Rivalry;

    /// <summary>Belongs to a kingdom this one is at war with.</summary>
    public bool Hostile(Kingdom k, Entity e) => Rivalry && e?.Kingdom != null && e.Kingdom != k;

    /// <summary>Did this player win? Only means something once the game is over.</summary>
    public bool WonBy(Kingdom k) => Rivalry ? Over && !k.Lost : Won;

    // ---------- where everyone starts ----------

    /// <summary>One Keep stands in the middle. More stand in an oval around it, evenly spread.</summary>
    static Point KeepSpot(int player, int players)
    {
      if (players == 1) return new Point(Map.Width / 2, Map.Height / 2);
      float a = MathF.PI * 2 * player / players + (players == 2 ? MathF.PI : MathF.PI * 1.25f), reach = players == 2 ? .23f : KeepOval;
      return new Point(Map.Width * (.5f + Maths.Cos(a) * reach), Map.Height * (.5f + Maths.Sin(a) * reach));
    }

    /// <summary>With several kingdoms each gets its share of the nearer lairs around its own Keep. The far ones go wherever there is room. Three players or more get a second set of near lairs.</summary>
    void PlaceLairsForAll()
    {
      int sets = (Kingdoms.Count + 1) / 2, turn = 0;
      for (int set = 0; set < sets; set++)
        foreach (var key in Region.Lairs)
        {
          var keep = Kingdoms[turn++ % Kingdoms.Count].Keep;
          var type = GameData.Lairs[key];
          Settle(key, 0, () => Around(keep, type.RingMin, type.RingMax), type.RingMin * LairFromKeep);
        }
      foreach (var key in Region.FarLairs) Settle(key, FarLairsCalm, () => new Point(Rng.Range(150, Map.Width - 150), Rng.Range(150, Map.Height - 150)), 1100);

      Point Around(Entity keep, float min, float max)
      {
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(min, max);
        return new Point(keep.X + Maths.Cos(a) * d, keep.Y + Maths.Sin(a) * d);
      }

      void Settle(string key, float calm, Func<Point> pick, float fromKeeps)
      {
        for (int tries = 0; tries < 4000; tries++)
        {
          float shrink = Math.Max(.5f, 1 - tries / 2000f);
          var p = pick();
          if (p.X < 150 || p.Y < 150 || p.X > Map.Width - 150 || p.Y > Map.Height - 150) continue;
          if (Lairs.Exists(l => l.Distance(p) < 480 * shrink) || Kingdoms.Exists(k => k.Keep.Distance(p) < fromKeeps * Math.Max(.75f, shrink))) continue;
          AddLair(key, p.X, p.Y).CalmUntil = calm;
          return;
        }
      }
    }

    /// <summary>The living kingdom whose Keep is closest.</summary>
    Kingdom NearestRealm(float x, float y)
    {
      Kingdom best = null;
      foreach (var k in Kingdoms) if (best == null || !k.Lost && (best.Lost || k.Keep.Distance(x, y) < best.Keep.Distance(x, y))) best = k;
      return best;
    }

    // ---------- comparing two PCs ----------

    /// <summary>A number that is the same on every PC as long as they all play the same game.</summary>
    public uint Fingerprint()
    {
      uint hash = 2166136261;
      Mix(Time); Mix(nextId); Mix(Rng.State);
      foreach (var k in Kingdoms) { Mix(k.Gold); Mix(k.KeepTier); }
      foreach (var b in Buildings) One(b);
      foreach (var h in Heroes) { One(h); Mix(h.Gold); }
      foreach (var t in Townsfolk) One(t);
      foreach (var p in Pets) One(p);
      foreach (var m in Monsters) One(m);
      foreach (var l in Lairs) One(l);
      return hash;

      void One(Entity e) { Mix(e.Id); Mix(e.X); Mix(e.Y); Mix(e.Hp); }
      void Mix(double v) { long bits = BitConverter.DoubleToInt64Bits(v); hash = (hash ^ (uint)bits) * 16777619; hash = (hash ^ (uint)(bits >> 32)) * 16777619; }
    }

    // ---------- rivals ----------

    static bool Fights(Unit u) => u is Hero || u is Pet || u is Townsman t && t.Role == TownRole.Guard;

    /// <summary>The nearest hero, summon or guard of another kingdom. Always null unless the players are rivals.</summary>
    Unit NearestRival(Kingdom k, Entity from, float reach, Predicate<Unit> ok = null)
    {
      if (!Rivalry) return null;
      Unit best = null;
      foreach (var h in Heroes) Consider(h);
      foreach (var t in Townsfolk) Consider(t);
      foreach (var p in Pets) Consider(p);
      return best;

      void Consider(Unit u)
      {
        if (u.Kingdom == k || u.Dead || u.Inside || !Fights(u) || !k.Seen(u.X, u.Y)) return;
        float d = u.Distance(from) - u.Radius;
        if (d < reach && (ok == null || ok(u))) { reach = d; best = u; }
      }
    }

    /// <summary>Every hero, summon and guard at war with this kingdom who can be hit.</summary>
    List<Unit> RivalFighters(Kingdom k)
    {
      var list = new List<Unit>();
      foreach (var h in Heroes) if (Hostile(k, h) && !h.Dead && !h.Inside) list.Add(h);
      foreach (var t in Townsfolk) if (Hostile(k, t) && !t.Dead && Fights(t)) list.Add(t);
      foreach (var p in Pets) if (Hostile(k, p) && !p.Dead) list.Add(p);
      return list;
    }

    /// <summary>Whichever is closer, the monster or the nearest rival within reach.</summary>
    Unit OrRival(Monster m, Kingdom k, Entity from, float reach, Predicate<Unit> ok = null) => !Rivalry ? m : (Unit)NearestRival(k, from, m == null ? reach : m.Distance(from) - m.Radius, ok) ?? m;

    static float FighterStrength(Unit u) =>
      u is Hero h ? StrengthOf(h) : .045f * MathF.Sqrt(u.MaxHp * (u is Pet p ? p.Attack : GuardAttack(u.Kingdom)) / u.AttackEvery) * u.HpShare;

    /// <summary>Everyone and everything of that kingdom who would fight back around there.</summary>
    float RivalStrength(Kingdom rival, Entity at, float reach)
    {
      float s = 0;
      foreach (var h in Heroes) Add(h);
      foreach (var t in Townsfolk) Add(t);
      foreach (var p in Pets) Add(p);
      foreach (var b in Buildings) if (b.Kingdom == rival && b.Armed && b.Standing && b.Distance(at) < TowerCoversOwn + reach) s += b.HpShare;
      return s;

      void Add(Unit u) { if (u.Kingdom == rival && !u.Dead && !u.Inside && Fights(u) && u.Distance(at) < reach) s += u == at ? FighterStrength(u) : .85f * FighterStrength(u); }
    }

    /// <summary>How strong something is that a hero may fight, with what stands around it.</summary>
    float StrengthAt(Entity e, Kingdom k) => e is Monster m ? GroupThreat(m, k) : e is Lair l ? LairStrength(l, k) : RivalStrength(e.Kingdom, e, e is Building ? 200 : 150);

    /// <summary>What a player at war may put a bounty on: heroes, and buildings that don't grow back by themselves.</summary>
    public bool RivalTarget(Kingdom k, Entity e) => Hostile(k, e) && (e is Hero || e is Building b && !GrowsByItself(b));

    /// <summary>A hero who beats a rival's hero takes half their purse. Pulling down a building pays what was in its coffer.</summary>
    void RivalSpoils(Entity dead, Hero hero)
    {
      if (hero == null || !Hostile(hero.Kingdom, dead)) return;
      float gold = 0;
      if (dead is Hero h) { gold = MathF.Floor(h.Gold / 2); hero.Kills++; }
      else if (dead is Building b) gold = MathF.Floor(b.Coffer);
      ShareXp(hero, dead, dead is Building ? 60 : KillXp(dead));
      if (gold < 1) return;
      Earn(hero, gold, "Rivals");
      Float(dead.X, dead.Y - dead.Radius - 4, "+" + gold + "g", "#ffe28a");
    }

    /// <summary>When a Keep falls among several kingdoms, that realm is over: its people scatter and its town crumbles.</summary>
    void Fall(Kingdom k)
    {
      if (k.Lost) return;
      k.Lost = true;
      foreach (var b in Buildings) if (b.Kingdom == k) { b.Dead = true; Puff(b.X, b.Y); }
      foreach (var h in Heroes) if (h.Kingdom == k && !h.Dead) { h.Dead = h.Lost = true; h.FellAt = Time; h.Fate = "Lost with the Crown Keep"; }
      foreach (var t in Townsfolk) if (t.Kingdom == k) t.Dead = true;
      foreach (var b in Bounties) if (b.Kingdom == k) b.Done = true;
      foreach (var b in Bounties.ToArray()) if (!b.Done && b.Target?.Kingdom == k) PayBounties(b.Target, null);
      Log(null, "The Keep of " + k.Name + " has fallen, and the realm with it!");
      Toast(null, k.Name + " has fallen!");
      Sound("collapse", k.Keep.X, k.Keep.Y);
      int standing = Kingdoms.FindAll(o => !o.Lost).Count;
      if (standing == 0) EndGame(false); else if (Rivalry && standing == 1) EndGame(true);
    }
  }
}
