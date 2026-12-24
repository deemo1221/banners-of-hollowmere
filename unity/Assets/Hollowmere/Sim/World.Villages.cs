using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Gnarling villages: how they grow, their outbuildings, scouts and warbands, and the War Leader who unites them.
  public sealed partial class World
  {
    const float TowerReach = 175, TowerCover = TowerReach + 40, VillageGuarded = 320, HomeGroundReach = 260, HomeFeudReach = HomeGroundReach + 120;
    const float RebuildWait = 155, LullLasts = 150, ShockLasts = 15, ShockReach = 300, ShockCut = .3f, SlipAwayOver = 20;
    /// <summary>A warband sets out when it is this strong next to all your defenders, breaks when only this share is left, and breaks when the defenders around it are this many times stronger.</summary>
    const float DaresAt = .7f, BreaksAt = .5f, OutmatchedAt = 2;
    const int CrowdStart = 4, StaysHome = 2, TourRounds = 3, ArmyLeast = 6;
    static readonly MonsterType WarLeaderType = GameData.Monsters["warlord"];
    static readonly string[] StartTowers = { "gtower", "gtower" };
    /// <summary>Where outbuildings stand around the Warchief's seat.</summary>
    static readonly float[,] Slots = { { -1, -.55f }, { 1, -.5f }, { -1.15f, .55f }, { 1.1f, .6f }, { 0, -1.05f }, { -.45f, 1.05f }, { .5f, 1.1f }, { -1.6f, 0 }, { 1.6f, -.05f }, { 0, 1.35f } };

    static bool IsGnarling(Monster m) => m.Type.Family == "gnar";
    static bool IsTower(Entity e) => e is Lair l && !l.Dead && l.Type.Key == "gtower";
    static bool IsVillage(Lair l) => l.Size > 0;
    /// <summary>Gnarlings that belong at their village: not raiding, marching or scouting.</summary>
    static bool KeepsHome(Monster m) => m.Home != null && m.Home.Size > 0 && !m.Raiding && m.Warband == null && m.Scouts == null;
    /// <summary>Everyone at home in a lair, ready for whatever it plans.</summary>
    static bool AtLair(Monster m, Lair l) => m.Home == l && !m.Dead && !m.Raiding && m.Warband == null && m.Scouts == null && m.Type != WarLeaderType;
    static int CapOf(Lair l) => l.Type.Key == "hgrave" ? 2 + l.Buried.Count / 5 : l.Size > 0 ? GameData.Villages[l.Size - 1].Cap : l.Type.Cap;
    static SpawnChance[] BreedOf(Lair l) => l.Size > 0 ? GameData.Villages[l.Size - 1].Monsters : l.Type.Monsters;
    List<Lair> Outbuildings(Lair l) => Lairs.FindAll(o => o.Parent == l && !o.Dead);
    bool KnownTo(Lair l) => Kingdoms.Exists(k => k.Seen(l.X, l.Y));

    // ---------- growing ----------

    void FoundVillage(Lair l)
    {
      SetSize(l, 1);
      foreach (var t in StartTowers) AddOutbuilding(l, t);
      foreach (var t in GameData.Villages[0].Adds) AddOutbuilding(l, t);
      l.GrowIn = Rng.Range(150, 200);
      l.RebuildIn = 150;
      l.ScoutsIn = Rng.Range(240, 330);
    }

    static void SetSize(Lair l, int size)
    {
      var v = GameData.Villages[size - 1];
      float share = l.HpShare;
      l.Size = size;
      l.MaxHp = v.Hp;
      l.Hp = Math.Min(l.MaxHp, l.MaxHp * share + (size > 1 ? 200 : 0));
      l.Radius = 26 + size * 4;
      l.Threat = 1.6f + .5f * (size - 1);
    }

    void AddOutbuilding(Lair l, string type)
    {
      var standing = Outbuildings(l);
      int slot = 0;
      while (slot < Slots.GetLength(0) && standing.Exists(o => o.Slot == slot)) slot++;
      if (slot == Slots.GetLength(0)) return;
      float reach = 60 + l.Size * 9;
      var b = NewLair(GameData.Lairs[type], Map.ClampX(l.X + Slots[slot, 0] * reach, 40), Map.ClampY(l.Y + Slots[slot, 1] * reach * .75f, 40));
      b.Parent = l;
      b.Slot = slot;
      b.ActIn = Rng.Range(0, 3);
    }

    void Grow(Lair l, float dt)
    {
      if (l.Size >= GameData.Villages.Length || (l.GrowIn -= dt * Difficulty * .5f) > 0) return;
      string old = l.Name;
      SetSize(l, l.Size + 1);
      l.GrowIn = Rng.Range(150, 200) * (l.Size > 1 ? 2 : 1);
      var v = GameData.Villages[l.Size - 1];
      foreach (var t in v.Adds) AddOutbuilding(l, t);
      for (int i = 0; i < 2; i++) SpawnMonster(l);
      if (!KnownTo(l)) { Log(null, "Drums echo from the wilds: a goblin settlement has grown larger."); return; }
      Log(null, "The " + old + " is rebuilt as a " + l.Name + " and the goblins raise new buildings. The camp is now a " + v.Name + ".");
      Toast(null, "The " + old + " is now a " + l.Name + "!");
    }

    /// <summary>Puts back one lost outbuilding every few minutes. The wait starts when one is lost.</summary>
    void Rebuild(Lair l, float dt)
    {
      string missing = MissingFrom(l);
      if (missing == null) { l.RebuildIn = RebuildWait; return; }
      if ((l.RebuildIn -= dt) > 0) return;
      l.RebuildIn = RebuildWait;
      AddOutbuilding(l, missing);
      if (KnownTo(l)) Log(null, "The goblins rebuild a " + GameData.Lairs[missing].Name + ".");
    }

    string MissingFrom(Lair l)
    {
      var have = Outbuildings(l).ConvertAll(o => o.Type.Key);
      var want = new List<string>(StartTowers);
      for (int i = 0; i < l.Size; i++) want.AddRange(GameData.Villages[i].Adds);
      return want.Find(t => !have.Remove(t));
    }

    /// <summary>Each outbuilding raises the level new gnarlings hatch at. The two towers every village starts with do not.</summary>
    int VillageLevel(Lair l)
    {
      var standing = Outbuildings(l);
      int towers = standing.FindAll(IsTower).Count;
      return 1 + (int)((standing.Count - Math.Min(StartTowers.Length, towers)) * .4f + Rng.Value());
    }

    void UpdateOutbuilding(Lair o, float dt)
    {
      var village = o.Parent;
      if ((o.ActIn -= dt * (o.Type.Key == "ghut" ? Lull(village) : 1)) > 0) return;
      switch (o.Type.Key)
      {
        case "ghut":
          o.ActIn = Rng.Range(40, 60) / Difficulty;
          int home = 0, huts = 0;
          foreach (var m in Monsters) if (m.Home == village && !m.Dead && !m.Raiding) home++;
          foreach (var b in Lairs) if (b.Parent == village && !b.Dead && b.Type == o.Type) huts++;
          if (home >= CapOf(village) + 2 * huts) return;
          var young = SpawnMonster(village);
          young.X = o.X + Rng.Range(-8, 8); young.Y = o.Y + o.Radius + 4;
          return;
        case "gtower":
          var target = Nearest(Heroes, o, TowerReach, h => !h.Inside);
          o.ActIn = target == null ? .5f : 1.7f;
          if (target == null) return;
          Projectiles.Add(new Projectile { X = o.X, Y = o.Y - 26, Target = target, Source = o, Damage = 8 + 3 * village.Size, Speed = 340 });
          Sound("bow", o.X, o.Y);
          return;
        case "gtotem":
          o.ActIn = 1;
          foreach (var m in Monsters)
          {
            if (m.Dead || !IsGnarling(m) || m.Distance(o) >= 130) continue;
            m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * .02f);
            if (m.BuffUntil < Time + .5f) { m.BuffUntil = Time + 1.2f; m.BuffAttack = .15f; m.BuffCut = 0; }
          }
          return;
      }
    }

    void VillageFalls(Lair l)
    {
      var left = Outbuildings(l);
      foreach (var o in left) { o.Dead = true; Puff(o.X, o.Y); PayBounties(o, null); }
      if (left.Count > 0) Log(null, "With the Warchief's seat fallen, the goblins abandon their huts, towers and totems.");
      foreach (var m in Monsters)
        if (m.Scouts?.Home == l) { m.Scouts = null; m.Home = null; m.Roams = true; m.Band = new Band { X = m.X, Y = m.Y }; } // out on their own now
    }

    // ---------- the village's plans ----------

    void UpdateVillage(Lair l, float dt)
    {
      Grow(l, dt);
      Rebuild(l, dt);
      if ((l.ScoutsIn -= dt * Lull(l)) <= 0)
      {
        l.ScoutsIn = Rng.Range(150, 240);
        if (!Monsters.Exists(m => !m.Dead && m.Scouts?.Home == l)) SendScouts(l);
      }
      if (l.Warband != null) WatchWarband(l, dt);
      else l.WeighIn -= dt;
    }

    /// <summary>A Warchief rises among enough goblins, and marches once the village is full and his band is strong enough for your defenders.</summary>
    void PlanWarband(Lair l, List<Monster> home, string where)
    {
      var chief = home.Find(m => m.Type.Leader);
      if (chief == null)
      {
        l.EventIn = 1;
        if (home.Count < 4) return;
        chief = Strongest(home);
        Become(chief, Warchief);
        l.EventIn = Rng.Range(60, 90) / Difficulty;
        Log(null, "A Gnarling Warchief rises at " + where + " and starts gathering a warband.");
        if (KnownTo(l)) Toast(null, "A Gnarling Warchief is gathering a warband!");
        return;
      }
      l.EventIn = 1;
      if (l.Warband != null || Time < 300 || l.RegroupUntil > Time || home.Count < Math.Min(l.Type.Cap, 5 + (int)(Time / 500))) return;
      float war = 0;
      foreach (var m in home) war += FullMight(m);
      if (war >= DefenceNear(null) * DaresAt)
      {
        l.Warband = new Warband { Leader = chief };
        March(l, home);
        Announce(null, "A gnarling warband of " + home.Count + " marches out of " + where + "!", "A gnarling warband marches on Hollowmere!");
      }
      else if (l.WeighIn <= 0)
      {
        l.WeighIn = Rng.Range(80, 120);
        Log(null, "Gnarling scouts from " + where + " size up your defenders and decide to wait.");
      }
    }

    static Monster Strongest(List<Monster> home)
    {
      var best = home[0];
      foreach (var m in home) if (m.Level > best.Level) best = m;
      return best;
    }

    void March(Lair l, List<Monster> members)
    {
      var w = l.Warband;
      w.Members.Clear();
      w.Members.AddRange(members);
      w.Size = members.Count;
      foreach (var m in members) { Raid(m); m.Warband = w; }
      StartLull(l, true);
    }

    /// <summary>Health times damage per second, as if it were unhurt.</summary>
    float FullMight(Unit u) => u.MaxHp * DamageOf(u) / u.AttackEvery;

    /// <summary>The fighting strength of every hero and guard, or of those close to someone.</summary>
    float DefenceNear(Entity e)
    {
      float s = 0;
      foreach (var h in Heroes) if (!h.Dead && (e == null || h.Distance(e) < 260)) s += FullMight(h);
      foreach (var t in Townsfolk) if (!t.Dead && t.Role == TownRole.Guard && (e == null || t.Distance(e) < 260)) s += FullMight(t);
      return s;
    }

    void WatchWarband(Lair l, float dt)
    {
      var w = l.Warband;
      var alive = w.Members.FindAll(m => !m.Dead);
      if (w.Leader.Dead) { LosesLeader(l, alive); return; }
      if (alive.Count <= (int)MathF.Ceiling(w.Size * BreaksAt)) { Rout(l, alive, "loses " + (w.Size - alive.Count) + " of " + w.Size + " warriors"); return; }
      if ((w.CheckIn -= dt) > 0) return;
      w.CheckIn = 1;
      float war = 0;
      foreach (var m in alive) war += FullMight(m);
      if (DefenceNear(w.Leader) > war * OutmatchedAt) Rout(l, alive, "sees your defenders massing");
    }

    /// <summary>A beaten warband runs for home. Those in a fight break away a moment later.</summary>
    void Rout(Lair l, List<Monster> alive, string why)
    {
      foreach (var m in alive)
      {
        m.Raiding = false; m.Warband = null; m.Goal = null; m.Hunting = null;
        if (m.Foe is Unit foe && !foe.Dead) m.LeavesAt = Time + Rng.Range(1, 3); else { m.Foe = null; m.FleeFor = 14; }
        if (m.Tour != null) { m.Tour.Phase = TourPhase.Resting; m.Tour.RestFor = Rng.Range(70, 100); }
      }
      EndWarband(l);
      Log(null, "The gnarling warband " + why + " and flees back to its warren!");
      Toast(null, "The gnarling warband is routed!");
    }

    /// <summary>Without their leader the warriors fight on for a while and slip away one by one.</summary>
    void LosesLeader(Lair l, List<Monster> alive)
    {
      string leader = l.Warband.Leader.Type == WarLeaderType ? "War Leader" : "Warchief";
      for (int i = alive.Count - 1; i > 0; i--) { int j = Rng.Below(i + 1); (alive[i], alive[j]) = (alive[j], alive[i]); }
      for (int i = 0; i < alive.Count; i++)
      {
        var m = alive[i];
        m.Warband = null; m.Goal = null; m.Hunting = null;
        m.LeavesAt = Time + SlipAwayOver * (i + 1) / alive.Count;
      }
      EndWarband(l);
      if (alive.Count == 0) { Log(null, "The goblin " + leader + " is dead, and his whole warband with him!"); return; }
      Log(null, "The goblin " + leader + " is dead! His warriors fight on, weakened, and will slip away over the next " + SlipAwayOver + " seconds. Cut them down!");
      Toast(null, "The " + leader + " has fallen! His goblins waver");
    }

    void EndWarband(Lair l)
    {
      bool army = l.Warband.Leader.Type == WarLeaderType;
      l.Warband = null;
      l.RegroupUntil = Time + Rng.Range(70, 100);
      foreach (var v in Lairs) if (v == l || army && IsVillage(v)) StartLull(v, false);
    }

    void SlipAway(Monster m)
    {
      m.LeavesAt = 0;
      m.Raiding = false; m.Goal = null; m.Foe = null;
      m.FleeFor = 14;
      if (Rng.Chance(.5f)) Float(m.X, m.Y - m.Radius - 12, "Falls back!", "#d8d2c4");
    }

    /// <summary>A fallen leader shakes every gnarling near him, and his own band wherever it is.</summary>
    void ShakeGnarlings(Monster leader)
    {
      foreach (var m in Monsters)
      {
        if (m == leader || m.Dead || !IsGnarling(m) || m.Warband?.Leader != leader && m.Distance(leader) >= ShockReach) continue;
        m.ShockedUntil = Time + ShockLasts;
        if (Rng.Chance(.4f)) Float(m.X, m.Y - m.Radius - 12, "Shaken!", "#d8d2c4");
      }
    }

    // ---------- quiet after a raid ----------

    bool InLull(Lair l) => IsVillage(l) && (l.Warband != null || l.LullUntil > Time || Monsters.Exists(m => !m.Dead && m.Raiding && m.Type == WarLeaderType));
    /// <summary>How fast a village breeds: slowly while its warriors are away and for a while after they are beaten, so you have time to strike back.</summary>
    float Lull(Lair l) => InLull(l) ? Math.Min(.35f, .8f / Difficulty) : 1;

    void StartLull(Lair l, bool tell)
    {
      if (tell && l.LullUntil <= Time && KnownTo(l)) Log(null, "With its warriors away, the " + l.Name + " is thinly held. Now is the time to strike it.");
      l.LullUntil = Math.Max(l.LullUntil, Time + LullLasts);
    }

    // ---------- scouts ----------

    /// <summary>Bog hulks, trolls and the Cairnback. Scouts and wandering bands keep clear of these.</summary>
    static bool IsBigBeast(Monster m) => m.Type.Family == "hulk" || m.Type.Behaviour == "troll" || m.Type.Behaviour == "colossus";

    void SendScouts(Lair l)
    {
      var party = new ScoutParty { Home = l, Until = Time + Rng.Range(150, 220) };
      int count = Rng.Chance(.5f) ? 5 : 6;
      for (int i = 0; i < count; i++)
      {
        var m = Hatch(PickMonster(GameData.Villages[0].Monsters), l.X, l.Y, l.Radius + 8, Region.Power * .78f, 1);
        m.Home = l;
        m.Scouts = party;
        party.Leader = party.Leader ?? m;
      }
      if (KnownTo(l)) Log(null, "A gnarling scout band sets out from the " + l.Name + " to hunt wandering monsters.");
    }

    /// <summary>Comes before a scout's usual thoughts. True means it has decided.</summary>
    bool ScoutThinks(Monster m, float notice)
    {
      var party = m.Scouts;
      if (m.Foe is Monster big && IsBigBeast(big) || Nearest(Monsters, m, 170, IsBigBeast) != null)
      {
        if (m.Foe is Monster) m.Foe = null;
        m.FleeFor = 2.5f;
        return true;
      }
      if (m.Foe != null) return true;
      var band = Monsters.FindAll(o => !o.Dead && o.Scouts == party);
      if (party.Leader.Dead) party.Leader = band[0];
      if (Time > party.Until || band.Count == 1)
      {
        m.Goal = new Point(party.Home.X, party.Home.Y);
        if (m.Distance(party.Home) < party.Home.Radius + 40) { m.Scouts = null; m.Goal = null; }
        return true;
      }
      if (Nearest(Heroes, m, notice, h => Fair(m, h)) != null && Rng.Chance(.8f)) return false;
      var prey = Nearest(Monsters, m, 260, o => AreFeuding(m, o) && !IsBigBeast(o));
      if (prey == null) return false;
      foreach (var o in band) if (o.Foe == null) o.Foe = prey;
      return true;
    }

    /// <summary>The leader heads for a wandering monster somewhere around the village, or just around. The rest follow.</summary>
    void ScoutMoves(Monster m)
    {
      var party = m.Scouts;
      if (party.Leader != m) { Trail(m, party.Leader, 26, 20); return; }
      if (party.Next == null || m.Distance(party.Next.Value) <= 30 || party.Prey != null && party.Prey.Dead)
      {
        var l = party.Home;
        var prey = Monsters.FindAll(o => !o.Dead && o.Band != null && !IsGnarling(o) && !IsBigBeast(o) && o.Distance(l) < 1500);
        party.Prey = prey.Count > 0 ? Rng.Pick(prey) : null;
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(500, 1200);
        party.Next = party.Prey != null ? new Point(party.Prey.X, party.Prey.Y) : new Point(Map.ClampX(l.X + Maths.Cos(a) * d, 60), Map.ClampY(l.Y + Maths.Sin(a) * d, 60));
      }
      m.Goal = party.Next;
    }

    /// <summary>Walks beside a leader, at its own spot so a group does not pile up.</summary>
    static void Trail(Monster m, Monster leader, float across, float down) =>
      m.Goal = new Point(leader.X + Maths.Cos(m.Id * 2.399f) * across, leader.Y + Maths.Sin(m.Id * 2.399f) * down);

    // ---------- how gnarlings fight ----------

    /// <summary>At first only four gnarlings go for the same target. One more joins every three seconds.</summary>
    bool HasRoom(Entity target, Monster forWhom)
    {
      int on = 0;
      foreach (var m in Monsters) if (!m.Dead && m != forWhom && m.Foe == target && IsGnarling(m)) on++;
      if (on == 0) target.CrowdedSince = Time;
      return on < CrowdStart + (int)((Time - target.CrowdedSince) / 3);
    }

    /// <summary>The target if there is room around it, else the nearest other one with room, else null: it waits for a gap.</summary>
    Entity WithRoom(Monster m, Entity target, float reach)
    {
      if (HasRoom(target, m)) return target;
      if (target is Building) return Nearest(Buildings, m, 260, b => !b.Ruin && b != target && HasRoom(b, m));
      return Closer(m, Nearest(Heroes, m, reach, h => Fair(m, h) && h != target && HasRoom(h, m)), Nearest(Townsfolk, m, reach, t => t != target && HasRoom(t, m)));
    }

    /// <summary>A goblin on its own does not start a fight with a hero. A group piles in together.</summary>
    Entity GnarlingTarget(Monster m, Entity target, float notice)
    {
      if (m.Type.Behaviour == "pack")
      {
        var pack = Monsters.FindAll(o => !o.Dead && IsGnarling(o) && o.Distance(m) < 220);
        if (pack.Count < 3 && !m.Raiding && target is Hero && !pack.Exists(o => o.Type.Leader) && Refuge(m) != null) { m.FleeFor = 2.5f; return null; }
        if (!(target is Building))
          foreach (var o in pack)
          {
            if (o == m || o.Foe != null || o.FleeFor > 0 || o.Distance(target) >= 160 || target is Unit u && !Fair(o, u)) continue;
            if (!HasRoom(target, o)) break;
            o.Foe = target;
          }
      }
      return target is Building && m.Warband == null && m.LeavesAt == 0 ? target : WithRoom(m, target, notice);
    }

    /// <summary>A hero or guard stands close to the heart of the village.</summary>
    bool Threatened(Lair l) =>
      Heroes.Exists(h => !h.Dead && !h.Inside && h.Distance(l) < l.Radius + VillageGuarded) || Townsfolk.Exists(t => !t.Dead && t.Role == TownRole.Guard && t.Distance(l) < l.Radius + VillageGuarded);

    /// <summary>When the village is threatened its goblins gather around the Warchief. True if this one has its orders.</summary>
    bool GathersAroundChief(Monster m)
    {
      if (!KeepsHome(m) || !Threatened(m.Home)) return false;
      var chief = Monsters.Find(o => AtLair(o, m.Home) && o.Type.Leader);
      if (chief == null) return false;
      float a = m.Id * 2.399f, d = 45 + m.Id % 5 * 16;
      m.Goal = chief == m ? (Point?)null : new Point(chief.X + Maths.Cos(a) * d, chief.Y + Maths.Sin(a) * d * .8f);
      return true;
    }

    /// <summary>Warriors keep to a rough spot around their leader: some scout ahead, some trail behind.</summary>
    Point MarchSpot(Monster m)
    {
      var leader = m.Warband.Leader;
      float x = leader.Foe?.X ?? leader.Goal?.X ?? leader.X + 1, y = leader.Foe?.Y ?? leader.Goal?.Y ?? leader.Y;
      float dx = x - leader.X, dy = y - leader.Y, d = Math.Max(1, MathF.Sqrt(dx * dx + dy * dy));
      if (m.MarchPlaceUntil < Time)
      {
        m.MarchPlaceUntil = Time + Rng.Range(3, 7);
        int part = m.Id % 5; // one in five goes ahead and one in five trails
        m.MarchAhead = part == 0 ? Rng.Range(90, 200) : part == 1 ? -Rng.Range(130, 260) : -Rng.Range(10, 150);
        m.MarchAside = part == 0 ? Rng.Range(-160, 160) : part == 1 ? Rng.Range(-110, 110) : Rng.Range(-130, 130);
      }
      return new Point(leader.X + dx / d * m.MarchAhead - dy / d * m.MarchAside, leader.Y + dy / d * m.MarchAhead + dx / d * m.MarchAside);
    }

    // ---------- the War Leader ----------

    Monster FindWarLeader() => Monsters.Find(m => !m.Dead && m.Type == WarLeaderType);

    /// <summary>A Warchief who won all his levels in battle can become the War Leader. There is only ever one.</summary>
    bool MayLeadAll(Monster m) => m.KillLevel >= m.Type.EvolveLevel && KeepsHome(m) && m.Home.CalmUntil <= Time && FindWarLeader() == null;

    /// <summary>He walks to every village in turn, takes all but two of its goblins, and marches when his army is strong enough or after three rounds.</summary>
    void UpdateWarLeader(float dt)
    {
      var w = FindWarLeader();
      if (w == null) return;
      if (w.Tour == null)
      {
        w.Tour = new Tour();
        w.Warband = new Warband { Leader = w };
        Announce(null, "A Goblin War Leader has risen! He will march to every goblin village and gather one great army.", "A Goblin War Leader has risen!");
      }
      var tour = w.Tour;
      if (w.Home == null || w.Home.Dead) w.Home = Nearest(Lairs, w, 1e9f, IsVillage);
      if (w.Home == null || tour.Phase == TourPhase.Marching) return;
      if (tour.Phase == TourPhase.Resting)
      {
        if ((tour.RestFor -= dt) > 0) return;
        tour.Phase = TourPhase.Visiting;
        tour.Stops = null;
      }
      w.Warband = w.Warband ?? new Warband { Leader = w };
      if (tour.Stops == null)
      {
        tour.Stops = Lairs.FindAll(l => !l.Dead && IsVillage(l) && l.CalmUntil <= Time);
        tour.Stops.Sort((a, b) => { int near = a.Distance(w).CompareTo(b.Distance(w)); return near != 0 ? near : a.Id.CompareTo(b.Id); });
      }
      tour.Stops.RemoveAll(l => l.Dead);
      if (tour.Stops.Count > 0)
      {
        var stop = tour.Stops[0];
        if (w.Distance(stop) >= stop.Radius + 90) return;
        tour.Stops.RemoveAt(0);
        var home = Monsters.FindAll(m => AtLair(m, stop) && IsGnarling(m));
        home.Sort((a, b) => { int near = a.Distance(stop).CompareTo(b.Distance(stop)); return near != 0 ? near : a.Id.CompareTo(b.Id); });
        for (int i = StaysHome; i < home.Count; i++) { home[i].Warband = w.Warband; home[i].Goal = null; }
        if (home.Count > StaysHome && KnownTo(stop)) Log(null, "The Goblin War Leader takes " + (home.Count - StaysHome) + " goblins from the " + GameData.Villages[stop.Size - 1].Name + " into his army.");
        return;
      }
      tour.Done++;
      var army = Monsters.FindAll(m => !m.Dead && m.Warband == w.Warband);
      float war = 0;
      foreach (var m in army) war += FullMight(m);
      if (army.Count > ArmyLeast && Time > 300 && w.Home.Warband == null && (war >= DefenceNear(null) * DaresAt || tour.Done >= TourRounds))
      {
        tour.Phase = TourPhase.Marching;
        tour.Done = 0;
        w.Home.Warband = w.Warband;
        March(w.Home, army);
        foreach (var l in Lairs) if (IsVillage(l) && l != w.Home) StartLull(l, true);
        Announce(null, "The Goblin War Leader marches on Hollowmere with an army of " + army.Count + "!", "The Goblin War Leader marches with his army!");
        return;
      }
      tour.Phase = TourPhase.Resting;
      tour.RestFor = Rng.Range(30, 45);
    }

    /// <summary>Between marches he walks to the next village, or waits around his own.</summary>
    void WarLeaderMoves(Monster w)
    {
      var stop = w.Tour?.Phase == TourPhase.Visiting && w.Tour.Stops != null && w.Tour.Stops.Count > 0 ? w.Tour.Stops[0] : null;
      if (stop != null) { w.Goal = new Point(stop.X + Maths.Cos(w.Id) * (stop.Radius + 30), stop.Y + Maths.Sin(w.Id) * (stop.Radius + 30) * .7f); return; }
      if (w.Goal != null && w.Distance(w.Goal.Value) >= 10 || w.Home == null) return;
      float a = Rng.Range(0, MathF.PI * 2);
      w.Goal = new Point(w.Home.X + Maths.Cos(a) * Rng.Range(60, 140), w.Home.Y + Maths.Sin(a) * Rng.Range(60, 140));
    }
  }
}
