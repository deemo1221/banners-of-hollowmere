using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The wilds: ruins, shrines, libraries, hoards and hamlets, the bands that wander between them, and which monsters are enemies.
  public sealed partial class World
  {
    const float PlaceFromKeep = 750, PlaceGap = 280, HamletGap = 700, PlaceFromLair = 220, HoardWakes = 170, ShrineRest = 120, ShrineLoyalty = .05f;
    const float HamletClear = 260, HamletPaysWithin = 420, HamletCalm = 150;
    public const int HamletPay = 200;
    const int BandsMost = 14, BandsAtStart = 12;
    const float BeastTooClose = 200, BeastAvoid = 320, VillageTooClose = 420, VillageAvoid = 600, BandChase = 420;

    public readonly List<Place> Places = new List<Place>();
    float placesIn, bandsIn = -1;

    // ---------- places ----------

    void ScatterPlaces()
    {
      int more = Kingdoms.Count - 1, hamlets = (Rng.Chance(.5f) ? 3 : 4) + more, others = 12 + Rng.Below(5) + 3 * more;
      for (int tries = 0; tries < 800 && Places.Count < hamlets; tries++)
      {
        var keep = Kingdoms[Places.Count % Kingdoms.Count].Keep;
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(900, 1700), x = keep.X + Maths.Cos(a) * d, y = keep.Y + Maths.Sin(a) * d * .8f;
        if (!PlaceFits(x, y, HamletGap)) continue;
        var hamlet = AddPlace("hamlet", x, y);
        hamlet.Held = true;
        SendPack(hamlet, (int)MathF.Round(Rng.Range(2, 3) + d / 900), false);
      }
      float total = 0;
      foreach (var t in GameData.Places.Values) total += t.Weight;
      for (int tries = 0; tries < 3000 && Places.Count < hamlets + others; tries++)
      {
        float x = Rng.Range(140, Map.Width - 140), y = Rng.Range(140, Map.Height - 140);
        if (!PlaceFits(x, y, PlaceGap)) continue;
        float roll = Rng.Range(0, total);
        string key = null;
        foreach (var t in GameData.Places.Values) if (t.Weight > 0) { key = t.Key; if ((roll -= t.Weight) <= 0) break; }
        AddPlace(key, x, y);
      }
    }

    bool PlaceFits(float x, float y, float gap) =>
      !Kingdoms.Exists(k => k.Keep.Distance(x, y) < PlaceFromKeep) && x > 140 && y > 140 && x < Map.Width - 140 && y < Map.Height - 140 && !Lairs.Exists(l => l.Distance(x, y) < l.Radius + PlaceFromLair) && !Places.Exists(p => p.Distance(x, y) < p.Radius + gap);

    Place AddPlace(string key, float x, float y)
    {
      var t = GameData.Places[key];
      var p = new Place { Id = nextId++, Type = t, X = x, Y = y, Radius = t.Radius };
      Places.Add(p);
      return p;
    }

    /// <summary>A band of the region's monsters that stays around a place. The strong ones only come later in the game.</summary>
    List<Monster> SendPack(Place p, int count, bool strong)
    {
      var band = new Band { X = p.X, Y = p.Y, Place = p, Size = count };
      var pack = new List<Monster>();
      string kind = RoamingKind(strong && Time >= 600);
      for (int i = 0; i < count; i++)
      {
        var m = Hatch(kind, p.X, p.Y, Rng.Range(20, 70), Region.Power, 1);
        m.Band = band;
        pack.Add(m);
      }
      return pack;
    }

    static bool Guards(Monster m, Place p) => !m.Dead && m.Band?.Place == p;

    float ThreatNear(Entity e, float reach)
    {
      float s = 0;
      foreach (var m in Monsters) if (!m.Dead && m.Distance(e) < reach) s += m.Threat * m.HpShare;
      return s;
    }

    void UpdatePlaces(float dt)
    {
      if ((placesIn -= dt) > 0) return;
      placesIn = .5f;
      foreach (var p in Places)
      {
        if (p.Type.Key == "hamlet") { UpdateHamlet(p); continue; }
        if (p.Type.Key != "hoard" || p.Woken || p.Used) continue;
        var h = Nearest(Heroes, p, HoardWakes, o => !o.Inside);
        if (h == null) continue;
        p.Woken = true;
        foreach (var m in SendPack(p, (int)MathF.Round(Rng.Range(2, 3.4f)), true)) m.Foe = h;
        Log(h.Kingdom, "Guardians rise from the " + p.Name + " as " + h.Name + " comes near!");
        Float(p.X, p.Y - 40, "Guardians!", "#ff9a7a");
      }
    }

    /// <summary>Freed when no monster is left and a hero is close. Monsters can overrun it again.</summary>
    void UpdateHamlet(Place p)
    {
      if (p.Held)
      {
        if (Monsters.Exists(m => !m.Dead && m.Distance(p) < HamletClear)) return;
        var saviours = Heroes.FindAll(h => !h.Dead && !h.Inside && h.Distance(p) < HamletPaysWithin);
        if (saviours.Count == 0) return;
        p.Held = false;
        p.TimesFreed++;
        p.FreedAt = Time;
        p.RetakenAt = Time + Rng.Range(300, 480);
        int each = (int)MathF.Round(HamletPay / (float)saviours.Count);
        foreach (var h in saviours)
        {
          Earn(h, each, "Freed hamlets");
          Float(h.X, h.Y - 34, "+" + each + " reward", "#ffe28a");
          Say(h, Rng.Pick(FreedLines));
        }
        Float(p.X, p.Y - 50, "Freed!", "#9aff9a");
        Log(null, string.Join(", ", saviours.ConvertAll(h => h.Name)) + " freed a hamlet in the wilds and split " + HamletPay + " gold from the villagers.");
        return;
      }
      var squatters = Monsters.FindAll(m => !m.Dead && m.Band != null && m.Distance(p) < 150);
      if (squatters.Count >= 2 && Time > p.FreedAt + HamletCalm && !Heroes.Exists(h => !h.Dead && !h.Inside && h.Distance(p) < 300)) foreach (var m in squatters) m.Band.Place = p;
      else if (Time > p.RetakenAt && !Heroes.Exists(h => !h.Dead && h.Distance(p) < 700)) SendPack(p, 2 + Rng.Below(3), true);
      else return;
      p.Held = true;
      foreach (var k in Kingdoms) if (k.Seen(p.X, p.Y)) Log(k, "Monsters have overrun a hamlet in the wilds. Its villagers will pay whoever frees it again.");
    }
    static readonly string[] FreedLines = { "The village is safe!", "Glad to help.", "Pay up, friends." };

    // ---------- heroes at places ----------

    /// <summary>The known place most worth a trip, nearer ones first. Two heroes never go for the same one, except to free a hamlet.</summary>
    Place BestPlace(Hero h)
    {
      Place best = null;
      float bestScore = 0, pow = Courage(h);
      foreach (var p in Places)
      {
        float d = h.Distance(p), worth;
        if (!h.Kingdom.Seen(p.X, p.Y) || d > 500 + h.Level * 100) continue;
        string key = p.Type.Key;
        if (key == "hamlet")
        {
          if (!p.Held || ThreatNear(p, HamletClear) > pow * 1.1f) continue;
          worth = HamletPay;
        }
        else
        {
          if (p.Used || Heroes.Exists(o => o != h && !o.Dead && o.Goal?.About == p)) continue;
          if (key == "shrine" && (p.ReadyAt > Time || h.HpShare > .75f) || key == "hoard" && p.Woken && ThreatNear(p, 200) > pow * 1.1f) continue;
          worth = key == "shrine" ? 140 : key == "hoard" ? 220 : key == "library" ? 150 : 110;
        }
        float score = worth / (250 + d);
        if (score > bestScore) { bestScore = score; best = p; }
      }
      return best;
    }

    void Visit(Hero h, Place p)
    {
      if (h.Distance(p) > p.Radius + 50 || p.Used) return;
      switch (p.Type.Key)
      {
        case "shrine":
          if (p.ReadyAt > Time) return;
          h.Hp = h.MaxHp;
          ChangeLoyalty(h, ShrineLoyalty);
          p.ReadyAt = Time + ShrineRest;
          Burst(p.X, p.Y, 40, "#8fe0ff");
          Float(h.X, h.Y - 34, "Blessed", "#8fe0ff");
          Log(h.Kingdom, h.Name + " prayed at a wayside shrine and was healed.");
          return;
        case "library":
          p.Used = true;
          float xp = MathF.Round(XpNeeded(h) * Rng.Range(.4f, .6f));
          Float(h.X, h.Y - 34, "+" + MathF.Round(xp * 1.15f) + " xp", "#c8b8ff");
          GainXp(h, xp, why: "Libraries");
          Log(h.Kingdom, h.Name + " studied the old books of a sunken library.");
          Say(h, "So that is how it is done.");
          return;
        case "ruin":
        case "hoard":
          bool hoard = p.Type.Key == "hoard";
          var guardian = hoard ? Nearest(Monsters, h, 1e9f, m => Guards(m, p)) : null;
          if (guardian != null) { h.Foe = guardian; return; }
          p.Used = true;
          float gold = MathF.Round((hoard ? Rng.Range(150, 300) : Rng.Range(60, 150)) * (1 + Time / 1800));
          Earn(h, gold, "Ruins and hoards");
          Float(h.X, h.Y - 34, "+" + gold + "g", "#ffe28a");
          Log(h.Kingdom, h.Name + " found " + gold + " gold in " + (hoard ? "a barrow hoard." : "an old ruin."));
          Say(h, Rng.Pick(TreasureLines));
          return;
      }
    }
    static readonly string[] TreasureLines = { "Treasure!", "Finders keepers.", "Look at this!" };

    // ---------- wandering bands ----------

    /// <summary>A kind of monster to roam the wilds: any lair's, more often one from this region. Leaders never do, and early on only the weakest two of a kind.</summary>
    string RoamingKind(bool anyStrength)
    {
      float total = 0;
      foreach (var pair in GameData.BandKinds) total += Weight(pair.Key, pair.Value);
      float roll = Rng.Range(0, total);
      LairType lair = null;
      foreach (var pair in GameData.BandKinds) { lair = GameData.Lairs[pair.Key]; if ((roll -= Weight(pair.Key, pair.Value)) <= 0) break; }
      var kinds = new List<SpawnChance>();
      foreach (var c in lair.Monsters) if (!GameData.Monsters[c.Monster].Leader) kinds.Add(c);
      while (!anyStrength && kinds.Count > 2)
      {
        int strongest = 0;
        for (int i = 1; i < kinds.Count; i++) if (GameData.Monsters[kinds[i].Monster].Threat > GameData.Monsters[kinds[strongest].Monster].Threat) strongest = i;
        kinds.RemoveAt(strongest);
      }
      return PickMonster(kinds);

      float Weight(string key, float weight) => weight + Array.FindAll(Region.Lairs, l => l == key).Length + Array.FindAll(Region.FarLairs, l => l == key).Length;
    }

    /// <summary>Somewhere in the wilds away from lairs, towns and heroes.</summary>
    Point? WildSpot()
    {
      var keep = Rng.Pick(Kingdoms).Keep;
      for (int i = 0; i < 60; i++)
      {
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(800, 1600), x = keep.X + Maths.Cos(a) * d, y = keep.Y + Maths.Sin(a) * d;
        if (x < 80 || y < 80 || x > Map.Width - 80 || y > Map.Height - 80) continue;
        if (Lairs.Exists(l => !l.Dead && l.Distance(x, y) < l.Radius + 320) || Buildings.Exists(b => !b.Dead && b.Distance(x, y) < 650) || Heroes.Exists(h => !h.Dead && h.Distance(x, y) < 260)) continue;
        return new Point(x, y);
      }
      return null;
    }

    void SendBand(string kind, int count, Point to)
    {
      var band = new Band { X = to.X, Y = to.Y, Size = count };
      var from = Time > 60 ? EdgeBeyond(to) : to;
      for (int i = 0; i < count; i++)
      {
        var m = Hatch(kind, from.X + Rng.Range(-18, 18), from.Y + Rng.Range(-18, 18), 0, Region.Power, 1);
        m.Band = band;
        m.Goal = to;
      }
    }

    /// <summary>The map's edge behind a spot, seen from the middle. New bands walk in from there.</summary>
    static Point EdgeBeyond(Point p)
    {
      float dx = p.X - Map.Width / 2, dy = p.Y - Map.Height / 2;
      float reach = Math.Min((Map.Width / 2 - 50) / Math.Max(1, Math.Abs(dx)), (Map.Height / 2 - 50) / Math.Max(1, Math.Abs(dy)));
      return new Point(Map.Width / 2 + dx * reach, Map.Height / 2 + dy * reach);
    }

    int HighestKeep()
    {
      int tier = 1;
      foreach (var k in Kingdoms) tier = Math.Max(tier, k.KeepTier);
      return tier;
    }

    void UpdateBands(float dt)
    {
      if (bandsIn < 0)
      {
        bandsIn = Rng.Range(15, 25);
        for (int i = 0; i < BandsAtStart; i++) SendRandomBand();
      }
      if ((bandsIn -= dt * (1 + Dark)) > 0) return;
      bandsIn = Rng.Range(22, 38);
      int roaming = 0;
      foreach (var m in Monsters) if (!m.Dead && m.Band != null && m.Band.Place == null) roaming++;
      if (roaming < BandsMost + 2 * (HighestKeep() - 1) + Math.Min(4, (int)(Time / 600))) SendRandomBand();
    }

    void SendRandomBand()
    {
      var to = WildSpot();
      if (to == null) return;
      float roll = Rng.Value();
      SendBand(RoamingKind(Time >= 900), roll < .35f ? 1 : roll < .8f ? 2 : 3, to.Value);
    }

    /// <summary>The first living member leads: it drifts from spot to spot, clear of towns, lairs, big beasts and gnarling villages. The rest follow.</summary>
    void Wander(Monster m)
    {
      var band = m.Band;
      if (band.Place != null)
      {
        if (m.Goal != null && m.Distance(m.Goal.Value) >= 10) return;
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(25, 110);
        m.Goal = new Point(band.Place.X + Maths.Cos(a) * d, band.Place.Y + Maths.Sin(a) * d * .8f);
        return;
      }
      var leader = Monsters.Find(o => !o.Dead && o.Band == band);
      if (leader != m) { Trail(m, leader, 24, 18); return; }
      if (!IsGnarling(m) && VillageNear(m.X, m.Y, VillageTooClose) is Lair village) { Settle(m, AwayFrom(m, village, 320)); return; }
      if (!IsBigBeast(m) && Nearest(Monsters, m, BeastTooClose, o => o.Band != band && IsBigBeast(o)) is Monster beast) { Settle(m, AwayFrom(m, beast, 260)); return; }
      if (m.Goal != null && m.Distance(m.Goal.Value) > 10) return;
      for (int i = 0; i < 10; i++)
      {
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(150, 400), x = Map.ClampX(m.X + Maths.Cos(a) * d, 60), y = Map.ClampY(m.Y + Maths.Sin(a) * d, 60);
        if (Buildings.Exists(b => !b.Dead && b.Distance(x, y) < 600) || Lairs.Exists(l => !l.Dead && l.Distance(x, y) < l.Radius + 200)) continue;
        if (!IsBigBeast(m) && Monsters.Exists(o => !o.Dead && o.Band != band && IsBigBeast(o) && o.Distance(x, y) < BeastAvoid)) continue;
        if (!IsGnarling(m) && VillageNear(x, y, VillageAvoid) != null) continue;
        Settle(m, new Point(x, y));
        return;
      }
      m.Goal = new Point(m.X + Rng.Range(-60, 60), m.Y + Rng.Range(-60, 60));
    }

    /// <summary>The band heads for new ground.</summary>
    static void Settle(Monster m, Point p) { m.Goal = p; m.Band.X = p.X; m.Band.Y = p.Y; }

    static Point AwayFrom(Monster m, Entity e, float distance)
    {
      float a = Maths.Atan2(m.Y - e.Y, m.X - e.X);
      return new Point(Map.ClampX(m.X + Maths.Cos(a) * distance, 60), Map.ClampY(m.Y + Maths.Sin(a) * distance, 60));
    }

    /// <summary>A gnarling village or one of its outbuildings within reach.</summary>
    Lair VillageNear(float x, float y, float reach) => Lairs.Find(l => !l.Dead && (IsVillage(l) || l.Type.Outbuilding) && l.Distance(x, y) < l.Radius + reach);

    /// <summary>Wanderers don't chase far from their ground, never go for buildings, and leave gnarling villages alone. True if it turned back.</summary>
    bool BandTurnsBack(Monster m)
    {
      if (m.Foe is Building || m.Distance(m.Band.X, m.Band.Y) > BandChase && !NextTo(m, m.Foe)) { GiveUp(m, new Point(m.Band.X, m.Band.Y)); return true; }
      if (IsGnarling(m) || !(m.Foe is Monster) || !(VillageNear(m.X, m.Y, VillageTooClose) is Lair village)) return false;
      var away = AwayFrom(m, village, 320);
      m.Band.X = away.X; m.Band.Y = away.Y;
      GiveUp(m, away);
      return true;
    }

    static bool NextTo(Monster m, Entity e) => m.Distance(e) < m.Radius + e.Radius + 20;

    // ---------- feuds ----------

    /// <summary>Gnarlings and every other kind of monster are enemies. Town vermin and the War Leader's army stay out of it.</summary>
    static bool AreFeuding(Monster a, Monster b) => a != b && IsGnarling(a) != IsGnarling(b) && Feuds(a) && Feuds(b);
    static bool Feuds(Monster m) => !m.Dead && m.Home?.Type.Town != true && m.Warband?.Leader.Type != WarLeaderType;

    /// <summary>The nearest monster it would fight. Gnarlings at home only defend the ground around their village.</summary>
    Monster Rival(Monster m, float reach)
    {
      if (m.Raiding || !Feuds(m)) return null;
      return Nearest(Monsters, m, reach, o => AreFeuding(m, o) && !(KeepsHome(m) && o.Distance(m.Home) > HomeFeudReach) && !(m.Scouts != null && IsBigBeast(o))
        && !(m.Band != null && !IsGnarling(m) && VillageNear(o.X, o.Y, VillageTooClose) != null));
    }
  }
}
