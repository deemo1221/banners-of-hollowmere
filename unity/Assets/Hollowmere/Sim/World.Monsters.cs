using System;

namespace Hollowmere.Sim
{
  // Lairs, what they send, and how monsters behave.
  public sealed partial class World
  {
    const int MaxMonsterLevel = 8, SpawnLevelMax = 5, LairGuards = 2;
    static readonly MonsterType Warchief = GameData.Monsters["chief"];

    Lair AddLair(string key, float x, float y)
    {
      var t = GameData.Lairs[key];
      var l = new Lair { Id = nextId++, Type = t, X = x, Y = y, Radius = t.Radius, MaxHp = t.Hp, Hp = t.Hp, SpawnIn = Rng.Range(3, 18), EventIn = t.Town ? Rng.Range(40, 60) : Rng.Range(FirstEvent(key), FirstEvent(key) + 60) };
      Lairs.Add(l);
      for (int i = 0; i < (t.Town ? 1 : 2); i++) SpawnMonster(l);
      return l;
    }

    static float FirstEvent(string lair) => lair == "warren" || lair == "nest" ? 200 : lair == "rift" ? 220 : lair == "cairn" || lair == "spire" ? 260 : 240;

    Monster SpawnMonster(Lair l, string kind = null)
    {
      if (kind == null)
      {
        float total = 0;
        foreach (var c in l.Type.Monsters) total += c.Weight;
        float roll = Rng.Range(0, total);
        foreach (var c in l.Type.Monsters) { kind = c.Monster; if ((roll -= c.Weight) <= 0) break; }
      }
      float a = Rng.Range(0, MathF.PI * 2);
      var m = new Monster { Id = nextId++, Type = GameData.Monsters[kind], Home = l, Strength = (1 + Time / 1200) * (l.Type.Town ? 1 : Region.Power), X = l.X + MathF.Cos(a) * (l.Radius + 8), Y = l.Y + MathF.Sin(a) * (l.Radius + 8) };
      m.Level = Math.Min(SpawnLevelMax, 1 + (int)(Time / 480 + Rng.Value()));
      for (int level = 1; level <= m.Level; level++) LearnAt(m, level);
      Refresh(m);
      m.Hp = m.MaxHp;
      Monsters.Add(m);
      return m;
    }

    /// <summary>Monsters gain health and damage at the same rate as heroes. Threat follows their real strength.</summary>
    static void Refresh(Monster m)
    {
      var t = m.Type;
      var p = m.Perks = TotalPerks(m);
      float hp = 1 + .08f * (m.Level - 1), attack = 1 + .04f * (m.Level - 1);
      m.MaxHp = t.Hp * m.Strength * hp * p.Hp;
      m.Radius = t.Radius; m.Range = t.Range + p.Range; m.AttackEvery = t.Cooldown * p.Interval; m.Speed = t.Speed * p.Speed;
      m.Threat = t.Threat * MathF.Sqrt(hp * attack) * (1 + (m.Strength - 1) * .5f);
    }

    static void Become(Monster m, MonsterType type)
    {
      float share = m.HpShare;
      m.Type = type;
      Refresh(m);
      m.Hp = m.MaxHp * Math.Max(share, .8f);
    }

    void MonsterXp(Monster m, float amount)
    {
      if (m.Dead || m.Level >= MaxMonsterLevel) return;
      m.Xp += amount;
      while (m.Xp >= 30 * m.Level && m.Level < MaxMonsterLevel)
      {
        m.Xp -= 30 * m.Level++;
        float before = m.MaxHp;
        LearnAt(m, m.Level);
        Refresh(m);
        m.Hp += m.MaxHp - before;
        Float(m.X, m.Y - m.Radius - 14, "Level " + m.Level, "#ff9a6a");
      }
    }

    // ---------- lairs ----------

    void UpdateLair(Lair l, float dt)
    {
      l.Flash -= dt;
      var home = Monsters.FindAll(m => m.Home == l && !m.Dead && !m.Raiding);
      if ((l.SpawnIn -= dt) <= 0)
      {
        l.SpawnIn = l.Type.SpawnEvery * (Rng.Chance(.2f) ? Rng.Range(.3f, .6f) : Rng.Range(.7f, 1.7f)) / Difficulty;
        if (home.Count < l.Type.Cap) SpawnMonster(l);
      }
      if (l.CalmUntil > Time) { l.EventIn = Math.Max(l.EventIn, 5); return; }
      if (l.CalmUntil > 0 && !farLairsWoke) { farLairsWoke = true; Announce("Ten minutes in: the far lairs stir and will now raid your town too.", "The far lairs stir!"); }
      if ((l.EventIn -= dt) <= 0) LairEvent(l, home);
    }

    /// <summary>What each kind of lair does when its timer runs out.</summary>
    void LairEvent(Lair l, System.Collections.Generic.List<Monster> home)
    {
      string where = Kingdoms.Exists(k => k.Seen(l.X, l.Y)) ? "the " + l.Name : "a hidden lair";
      switch (l.Type.Key)
      {
        case "warren":
          var chief = home.Find(m => m.Type.Leader);
          l.EventIn = 5;
          if (chief == null)
          {
            if (home.Count < 4) return;
            chief = home[0];
            foreach (var m in home) if (m.Level > chief.Level) chief = m;
            Become(chief, Warchief);
            l.EventIn = Rng.Range(60, 90) / Difficulty;
            Announce("A Gnarling Warchief rises at " + where + " and starts gathering a warband.", "A Gnarling Warchief is gathering a warband!");
            return;
          }
          if (Time < 300 || home.Count < Math.Min(l.Type.Cap, 5 + (int)(Time / 500))) return;
          foreach (var m in home) Raid(m);
          l.EventIn = Rng.Range(150, 220);
          Announce("A gnarling warband of " + home.Count + " marches out of " + where + "!", "A gnarling warband marches on Hollowmere!");
          return;
        case "mire":
        case "den":
          l.EventIn = Rng.Range(130, 170) / Difficulty;
          var hungry = home.Find(m => m.Hunting == null);
          var house = Nearest(Buildings, l, 1e9f, b => b.Type.Key == "house" && !b.Ruin);
          if (hungry == null || house == null) return;
          hungry.Hunting = house;
          Announce("A hungry " + hungry.Name + " lumbers out of " + where + " toward your houses.", "A hungry " + hungry.Name + " is coming for your houses!");
          return;
        case "cairn":
        case "spire":
          l.EventIn = Rng.Range(120, 160) / Difficulty;
          if (home.Count == 0) return;
          foreach (var m in home) m.HauntFor = 35;
          if (l.Type.Key == "cairn") Announce("An ash storm howls out of " + where + ". Its wraiths are hunting your heroes.", "Ash storm! Wraiths are hunting your heroes!");
          else Announce("A blizzard howls out of " + where + ". Its wisps are hunting your heroes.", "Blizzard! Rime wisps are hunting your heroes!");
          return;
        case "rift":
          if (home.Count < 3) { l.EventIn = 5; return; }
          l.EventIn = Rng.Range(150, 190) / Difficulty;
          if (Time > 360 && !home.Exists(m => m.Type.Leader)) Become(home[0], GameData.Monsters["fiend"]);
          foreach (var m in home) Raid(m);
          Announce("The ground erupts: " + home.Count + " imps pour out toward your town!", "An Ember Rift erupts! Imps pour toward Hollowmere!");
          return;
        case "nest":
          l.EventIn = Rng.Range(150, 190) / Difficulty;
          if (home.Count == 0) return;
          if (Time > 400 && !home.Exists(m => m.Type.Leader)) Become(home[0], GameData.Monsters["mother"]);
          for (int i = 0; i < home.Count; i += 2) home[i].HauntFor = 30;
          Announce("A spider hunting party creeps out of " + where + " after your heroes.", "Spiders are hunting your heroes!");
          return;
        case "grate":
          if (home.Count < l.Type.Cap) { l.EventIn = 5; return; }
          l.EventIn = Rng.Range(40, 60);
          foreach (var m in home) Raid(m);
          Log(null, "Rats boil out of a sewer grate!");
          return;
      }
    }

    static void Raid(Monster m) { m.Raiding = true; m.Goal = null; }

    // ---------- one monster ----------

    void UpdateMonster(Monster m, float dt)
    {
      var t = m.Type;
      m.Moving = false;
      m.Cooldown -= dt; m.ThinkIn -= dt; m.Flash -= dt;
      if (m.HauntFor > 0) m.HauntFor -= dt;
      Rot(m, dt);
      if (m.Dead) return;
      if (m.MadUntil > 0 && !Mad(m, Time)) { m.MadUntil = 0; m.Foe = null; }
      if (m.StunnedUntil > Time) return;
      if (m.Foe != null && (m.Foe.Dead || m.Foe is Building b && b.Ruin || m.Foe is Unit u && u.Inside || m.Distance(m.Foe) > (m.HauntFor > 0 ? 850 : 380))) m.Foe = null;
      if (m.Foe is Monster kin && !Mad(m, Time) && !Mad(kin, Time)) m.Foe = null; // the madness has passed, so they make up
      m.CalmFor = m.Foe != null ? 0 : m.CalmFor + dt;

      // a monster that has chased too far gives up and ignores that foe for a while. Raiders and hunters never do
      if (m.Foe is Unit && !m.Raiding && m.Hunting == null && m.HauntFor <= 0)
      {
        if (m.ChaseStart == null) m.ChaseStart = new Point(m.X, m.Y);
        if (m.LeashLength == 0) m.LeashLength = t.Leash * Rng.Range(.65f, 1.35f);
        if (m.Distance(m.ChaseStart.Value) > m.LeashLength) { m.Ignoring = m.Foe; m.IgnoreUntil = Time + Rng.Range(4, 7); m.Goal = m.ChaseStart; m.Foe = null; m.ChaseStart = null; }
      }
      else if (m.Foe == null) m.ChaseStart = null;

      bool inCombat = m.Foe != null || Time - m.HitAt < 5;
      if (t.Regen > 0) m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * t.Regen * (inCombat ? t.RegenInCombat : 1) * dt);
      if (m.Perks.Regen > 0) m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * m.Perks.Regen * (inCombat && t.RegenInCombat > 0 ? t.RegenInCombat : 1) * dt);
      if (t.EvolvesTo != null && t.EvolvesTo != "warlord" && m.Level >= t.EvolveLevel && m.CalmFor > 20)
      {
        string old = m.Name;
        Become(m, GameData.Monsters[t.EvolvesTo]);
        Float(m.X, m.Y - m.Radius - 16, old + " becomes a " + m.Name + "!", "#ff9a6a");
        t = m.Type;
      }
      if (t.Heal > 0 && (m.HealIn -= dt) <= 0) { m.HealIn = 2.5f; HealFamily(m); }

      if (m.FleeFor > 0)
      {
        m.FleeFor -= dt;
        if (m.Home != null) Step(m, m.Home.X, m.Home.Y, m.Speed, dt);
        return;
      }
      if (m.ThinkIn <= 0) { m.ThinkIn = Rng.Range(.4f, .8f); Think(m); }
      UseSkills(m, dt);
      if (m.Dead) return;
      if (m.Foe != null && m.Foe.Dead) m.Foe = null;
      if (m.Foe != null)
      {
        // web spinners back away from melee heroes while they shoot
        if (t.Behaviour == "web" && m.Foe is Hero near && near.Range < 40 && m.Distance(near) < m.Range * .6f)
        {
          float d = Math.Max(1, m.Distance(near));
          Step(m, m.X + (m.X - near.X) / d * 40, m.Y + (m.Y - near.Y) / d * 40, m.Speed * .8f, dt);
          if (m.Cooldown <= 0) { m.Cooldown = m.AttackEvery; Attack(m, near); }
        }
        else Fight(m, m.Foe, m.Speed, dt);
      }
      else if (m.Goal != null && m.Distance(m.Goal.Value) > 6) Step(m, m.Goal.Value.X, m.Goal.Value.Y, m.Speed * (m.Raiding || m.Hunting != null ? 1 : .55f), dt);
    }

    // ---------- losing heart ----------

    /// <summary>Below this morale a monster falls back. Behaviours without a number never do: undead and trolls fight to the end.</summary>
    static float Nerve(MonsterType t)
    {
      switch (t.Behaviour)
      {
        case "swarm": case "arson": return .45f;
        case "pack": case "ambush": case "web": case "stalker": return .3f;
        case "kite": case "wisp": return .25f;
        default: return 0;
      }
    }

    float Might(Unit u) => u.Hp * DamageOf(u) / u.AttackEvery;

    /// <summary>High when the monster is healthy and its family outweighs the heroes and guards around it.</summary>
    float Morale(Monster m)
    {
      float ours = Might(m), theirs = 0, leader = 0;
      foreach (var o in Monsters)
      {
        if (o == m || o.Dead || o.Type.Family != m.Type.Family) continue;
        float d = o.Distance(m);
        if (d < 140) ours += Might(o);
        if (d < 160 && o.Type.Leader) leader = .1f;
      }
      foreach (var h in Heroes) if (!h.Dead && !h.Inside && h.Distance(m) < 140) theirs += Might(h);
      foreach (var t in Townsfolk) if (!t.Dead && t.Role == TownRole.Guard && t.Distance(m) < 140) theirs += Might(t);
      return m.HpShare * (.5f + ours / Math.Max(1, ours + theirs)) + leader;
    }

    /// <summary>A shaken monster runs for its lair for a few seconds, then may fight again. Goblin raiders never break.</summary>
    bool FallsBack(Monster m)
    {
      float nerve = Nerve(m.Type);
      if (nerve == 0 || m.Home == null || m.SteadyUntil > Time || Mad(m, Time) || m.Raiding && m.Type.Family == "gnar" || Morale(m) >= nerve) return false;
      Scare(m, m.Type.Behaviour == "ambush" ? 6 : Rng.Range(3, 6));
      m.SteadyUntil = Time + m.FleeFor + 6;
      m.Hunting = null;
      if (m.Type.Leader || Rng.Chance(.25f)) Float(m.X, m.Y - m.Radius - 12, "Falls back!", "#d8d2c4");
      return true;
    }

    void HealFamily(Monster m)
    {
      Monster worst = null;
      float lowest = .85f;
      foreach (var o in Monsters) if (!o.Dead && o.Type.Family == m.Type.Family && o.Distance(m) < 130 && o.HpShare < lowest) { lowest = o.HpShare; worst = o; }
      if (worst == null) return;
      worst.Hp = Math.Min(worst.MaxHp, worst.Hp + m.Type.Heal * m.Strength * (1 + .08f * (m.Level - 1)));
      Float(worst.X, worst.Y - worst.Radius - 10, "+", "#9fe07a");
      MonsterXp(m, 2);
    }

    bool Fair(Monster m, Unit u) => !u.Dead && !u.Inside && !(m.Ignoring == u && m.IgnoreUntil > Time);

    Unit NearestPerson(Monster m, float reach)
    {
      Unit hero = Nearest(Heroes, m, reach, h => Fair(m, h)), other = Nearest(Townsfolk, m, reach * .8f, t => Fair(m, t)), pet = Nearest(Pets, m, reach * .8f, p => Fair(m, p));
      return Closer(m, hero, Closer(m, other, pet));
    }

    static Unit Closer(Monster m, Unit a, Unit b) => a == null ? b : b == null || a.Distance(m) <= b.Distance(m) ? a : b;

    Hero WeakestHero(Monster m, float reach)
    {
      Hero best = null;
      foreach (var h in Heroes) if (Fair(m, h) && h.Distance(m) < reach && (best == null || h.Hp < best.Hp)) best = h;
      return best;
    }

    void Think(Monster m)
    {
      string ai = m.Type.Behaviour;
      if (Mad(m, Time))
      {
        if (!(m.Foe is Monster)) m.Foe = Nearest(Monsters, m, 220);
        return;
      }
      bool town = m.Home?.Type.Town == true;
      float notice = (m.Raiding || town ? 190 : 140) * (ai == "ambush" ? .8f : 1);

      // someone hitting it matters more than a wall
      if (m.Foe is Building && m.HitBy != null && Fair(m, m.HitBy) && Time - m.HitAt < 1.5f && m.HitBy.Distance(m) < 260 && Rng.Chance(.6f)) m.Foe = m.HitBy;
      if (m.Foe != null) { if (m.Foe is Unit) FallsBack(m); return; }
      if (m.HauntFor > 0)
      {
        m.Foe = WeakestHero(m, 800);
        if (m.Foe != null) return;
      }
      if (m.Hunting != null)
      {
        if (m.Hunting.Dead || m.Hunting.Ruin) m.Hunting = null;
        else
        {
          m.Foe = Nearest(Heroes, m, notice, h => Fair(m, h));
          if (m.Foe == null && m.Distance(m.Hunting) < m.Hunting.Radius + 40) m.Foe = m.Hunting;
          m.Goal = new Point(m.Hunting.X, m.Hunting.Y);
          return;
        }
      }

      Entity target = null;
      if (ai == "arson") target = (Entity)NearestPerson(m, 60) ?? Nearest(Buildings, m, notice * 1.6f, b => b.Standing && b.BurnFor <= 0);
      else if (ai == "relentless") target = (Entity)NearestPerson(m, 60) ?? Nearest(Buildings, m, notice * 1.4f, b => !b.Ruin);
      else if (ai == "kite") target = WeakestHero(m, notice * 1.3f);
      else if (ai == "web") target = Nearest(Heroes, m, notice * 1.3f, h => Fair(m, h) && h.Suffers(AfflictionKind.Chill, Time) <= 0);
      target = target ?? (Entity)NearestPerson(m, notice) ?? Nearest(Buildings, m, m.Raiding || town ? 230 : 110, b => !b.Ruin);
      bool homebody = (ai == "ambush" || ai == "troll") && !m.Roams && !m.Raiding && m.Home != null;
      if (target != null && homebody && target.Distance(m.Home) > (ai == "troll" ? 380 : 280)) target = null;
      if (target != null) { m.Foe = target; return; }

      if (m.Raiding || m.Home == null)
      {
        m.Raiding = true;
        var next = Nearest(Buildings, m, 1e9f, b => !b.Ruin);
        if (next != null) m.Goal = new Point(next.X, next.Y);
        return;
      }
      if (!m.RoleChosen)
      {
        // each lair keeps a few monsters close. The rest may roam far into the wilds
        m.RoleChosen = true;
        int guards = 0;
        foreach (var o in Monsters) if (o != m && !o.Dead && o.Home == m.Home && !o.Raiding && !o.Roams) guards++;
        m.Roams = !town && guards >= LairGuards && !Rng.Chance(.25f);
      }
      if (m.Goal != null && m.Distance(m.Goal.Value) >= 8) return;
      float a = Rng.Range(0, MathF.PI * 2), d = m.Roams ? Rng.Range(150, 950) : town ? Rng.Range(20, 90) : homebody ? Rng.Range(10, 110) : Rng.Range(30, 200);
      float x = Map.ClampX(m.Home.X + MathF.Cos(a) * d, 40), y = Map.ClampY(m.Home.Y + MathF.Sin(a) * d, 40);
      if (m.Roams && NearBuilding(x, y, 420)) return; // roamers keep clear of the town
      m.Goal = new Point(x, y);
    }
  }
}
