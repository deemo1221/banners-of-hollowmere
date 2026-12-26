using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Lairs, what they send, and how monsters behave.
  public sealed partial class World
  {
    const int MaxMonsterLevel = 8, SpawnLevelMax = 7, LairGuards = 2;
    static readonly MonsterType Warchief = GameData.Monsters["chief"];

    Lair NewLair(LairType t, float x, float y)
    {
      var l = new Lair { Id = nextId++, Type = t, X = x, Y = y, Radius = t.Radius, MaxHp = t.Hp, Hp = t.Hp, Threat = t.Threat };
      Lairs.Add(l);
      return l;
    }

    Lair AddLair(string key, float x, float y)
    {
      var t = GameData.Lairs[key];
      var l = NewLair(t, x, y);
      l.SpawnIn = Rng.Range(3, 18);
      l.EventIn = t.Town ? Rng.Range(40, 60) : FirstVisit(key);
      if (key == "warren") FoundVillage(l);
      for (int i = 0; i < (t.Town ? 1 : 2); i++) SpawnMonster(l);
      return l;
    }

    /// <summary>Hulks and trolls take a party of heroes, so none comes to town before there can be one.</summary>
    float FirstVisit(string lair) => lair == "mire" || lair == "den" ? Rng.Range(540, 900) : Rng.Range(200, 320);
    /// <summary>Lairs that trouble you between the town attacks each keep their own uneven time, and send no more as the game goes on.</summary>
    float NextVisit() => QuietRegion ? Rng.Range(480, 1200) : Rng.Range(240, 660);

    /// <summary>Monsters are born at level 1 or 2 in the first ten minutes, 3 or 4 in the next ten and 5 to 7 after that. One in four is two or three levels ahead, though never those a game starts with, and late in the game some lag behind.</summary>
    int BirthLevel()
    {
      float at = GrowthTime / 60;
      int level = at < 10 ? 1 + (int)(at / 10 + Rng.Value()) : at < 20 ? 3 + (int)((at - 10) / 10 + Rng.Value()) : 5 + Math.Min(2, (int)((at - 20) * .12f + Rng.Value()));
      if (Time > 0 && Rng.Chance(.25f)) level += 2 + Rng.Below(2);
      else if (at >= 20 && Rng.Chance(.15f)) level -= 2;
      return Math.Min(SpawnLevelMax, level);
    }

    /// <summary>A Brute, Sharpeye or Elder Hexer is a sign of a high level: below it, the goblin it evolves from comes instead.</summary>
    static string AtAge(string kind, int level)
    {
      foreach (var t in GameData.Monsters.Values) if (t.EvolvesTo == kind && t.Family == "gnar" && level < t.EvolveLevel) return t.Key;
      return kind;
    }

    Monster SpawnMonster(Lair l, string kind = null)
    {
      int level = BirthLevel();
      if (IsVillage(l)) level = Math.Max(level, VillageLevel(l));
      var m = Hatch(kind ?? AtAge(PickMonster(BreedOf(l)), level), l.X, l.Y, l.Radius + 8, l.Type.Key == "hgrave" ? GraveStrength : l.Type.Town ? 1 : Region.Power, level);
      m.Home = l;
      return m;
    }

    string PickMonster(IReadOnlyList<SpawnChance> kinds)
    {
      float total = 0;
      foreach (var c in kinds) total += c.Weight;
      float roll = Rng.Range(0, total);
      foreach (var c in kinds) if ((roll -= c.Weight) <= 0) return c.Monster;
      return kinds[kinds.Count - 1].Monster;
    }

    /// <summary>A new monster some distance from a spot, in a random direction. Monsters get stronger for the first half hour.</summary>
    Monster Hatch(string kind, float x, float y, float distance, float strength, int atLevel)
    {
      float a = Rng.Range(0, MathF.PI * 2);
      var m = new Monster { Id = nextId++, Type = GameData.Monsters[kind], Strength = (1 + GrowthTime / 1200) * strength, X = Map.ClampX(x + Maths.Cos(a) * distance, 20), Y = Map.ClampY(y + Maths.Sin(a) * distance, 20), Level = atLevel };
      for (int level = 1; level <= m.Level; level++) LearnAt(m, level);
      Refresh(m);
      m.Hp = m.MaxHp;
      Monsters.Add(m);
      TallyOf(m.Type).Hatched++;
      return m;
    }

    /// <summary>Monsters gain health and damage at the same rate as heroes. Threat follows their real strength.</summary>
    static void Refresh(Monster m)
    {
      var t = m.Type;
      var p = m.Perks = TotalPerks(m);
      float hp = 1 + .08f * (m.Level - 1), attack = 1 + .04f * (m.Level - 1);
      m.MaxHp = t.Hp * m.Strength * hp * p.Hp;
      m.Radius = t.Radius; m.Range = t.Range + p.Range; m.AttackEvery = t.Cooldown * Nimble(ScoreOf(m, t.Dex)) * Math.Max(MostHaste, p.Interval); m.Speed = t.Speed * p.Speed;
      m.Threat = t.Threat * MathF.Sqrt(hp * attack) * (1 + (m.Strength - 1) * .5f);
      SetMana(m, ScoreOf(m, t.Int));
    }

    void Become(Monster m, MonsterType type)
    {
      float share = m.HpShare;
      m.Type = type;
      TallyOf(type).Evolved++;
      Refresh(m);
      m.Hp = m.MaxHp * Math.Max(share, .8f);
    }

    void MonsterXp(Monster m, float amount)
    {
      if (m.Dead) return;
      m.KillXp += amount;
      while (m.KillLevel < MaxMonsterLevel && m.KillXp >= 30 * m.KillLevel) m.KillXp -= 30 * m.KillLevel++;
      if (m.Level >= MaxMonsterLevel) return;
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
      if (l.Type.Outbuilding) { UpdateOutbuilding(l, dt); return; }
      var home = Monsters.FindAll(m => AtLair(m, l));
      if ((l.SpawnIn -= dt * Lull(l) * InTheDark(NightOf(GameData.Monsters[l.Type.Monsters[0].Monster].Family).Spawns)) <= 0)
      {
        l.SpawnIn = l.Type.SpawnEvery * (Rng.Chance(.2f) ? Rng.Range(.3f, .6f) : Rng.Range(.7f, 1.7f)) / Difficulty / (IsVillage(l) ? GameData.Villages[l.Size - 1].SpawnRate : 1);
        if (home.Count < CapOf(l)) SpawnMonster(l);
      }
      if (IsVillage(l)) UpdateVillage(l, dt);
      if (l.CalmUntil > Time) { l.EventIn = Math.Max(l.EventIn, 5); return; }
      if (l.CalmUntil > 0 && !farLairsWoke) { farLairsWoke = true; Announce(null, "Ten minutes in: the far lairs stir and will now trouble your town too.", "The far lairs stir!"); }
      SendBands(l, dt);
      if (l.Type.Key == "rift") return; // it only erupts when a town attack is due
      if ((l.EventIn -= dt) <= 0) LairEvent(l, home);
    }

    /// <summary>What each kind of lair does when its timer runs out.</summary>
    void LairEvent(Lair l, List<Monster> home)
    {
      var under = NearestRealm(l.X, l.Y); // who the lair threatens
      string where = Kingdoms.Exists(k => k.Seen(l.X, l.Y)) ? "the " + l.Name : "a hidden lair";
      switch (l.Type.Key)
      {
        case "warren":
          RaiseWarchief(l, home, where);
          return;
        case "mire":
        case "den":
          l.EventIn = NextVisit();
          var hungry = home.Find(m => m.Hunting == null);
          var house = Nearest(Buildings, l, 1e9f, b => b.Type.Key == "house" && !b.Ruin);
          if (hungry == null || house == null) return;
          hungry.Hunting = house;
          NoteAttack(l.Type.Key);
          Announce(house.Kingdom, "A hungry " + hungry.Name + " lumbers out of " + where + " toward your houses.", "A hungry " + hungry.Name + " is coming for your houses!");
          return;
        case "cairn":
        case "spire":
          l.EventIn = NextVisit();
          if (home.Count == 0) return;
          foreach (var m in home) m.HauntFor = 35;
          NoteAttack(l.Type.Key);
          if (l.Type.Key == "cairn") Announce(under, "An ash storm howls out of " + where + ". Its wraiths are hunting your heroes.", "Ash storm! Wraiths are hunting your heroes!");
          else Announce(under, "A blizzard howls out of " + where + ". Its wisps are hunting your heroes.", "Blizzard! Rime wisps are hunting your heroes!");
          return;
        case "nest":
          l.EventIn = NextVisit();
          if (home.Count == 0) return;
          if (Time > 400 && !home.Exists(m => m.Type.Leader)) Become(home[0], GameData.Monsters["mother"]);
          if (Time >= EarlyBands && Rng.Chance(.5f))
          {
            for (int i = 0; i < home.Count; i += 2) Raid(home[i]);
            NoteAttack(SpiderHunt);
            Announce(under, "A few spiders creep out of " + where + " toward your town.", "Spiders are creeping toward your town!");
            return;
          }
          for (int i = 0; i < home.Count; i += 2) home[i].HauntFor = 30;
          NoteAttack(SpiderHunt);
          Announce(under, "A spider hunting party creeps out of " + where + " after your heroes.", "Spiders are hunting your heroes!");
          return;
        case "grate":
          if (home.Count < l.Type.Cap) { l.EventIn = 5; return; }
          l.EventIn = Rng.Range(40, 60);
          foreach (var m in home) Raid(m);
          NoteAttack(l.Type.Key);
          Log(under, "Rats boil out of a sewer grate!");
          return;
        case "hgrave":
          l.EventIn = Rng.Range(220, 280);
          int risen = Math.Min(3, 1 + (int)(GrowthTime / 900));
          for (int i = 0; i < risen; i++) Raid(SpawnMonster(l));
          NoteAttack(l.Type.Key);
          Announce(under, "The dead rise from the " + l.Name + ": " + risen + " march on your town.", "The dead are rising!");
          return;
      }
    }

    static void Raid(Monster m) { m.Raiding = true; m.Goal = null; }

    // ---------- one monster ----------

    void UpdateMonster(Monster m, float dt)
    {
      var t = m.Type;
      m.Moving = false;
      float pace = 1 - .5f * m.Feels(EffectKind.Rapt, Time); // an audience attacks and uses skills half as often
      m.Cooldown -= dt * pace; m.ThinkIn -= dt; m.Flash -= dt;
      if (m.HauntFor > 0) m.HauntFor -= dt;
      Rot(m, dt);
      if (m.Dead) return;
      if (m.MadUntil > 0 && !Mad(m, Time)) ComeToSenses(m);
      if (m.StunnedUntil > Time) return;
      if (m.Foe != null && (m.Foe.Dead || m.Foe is Building b && b.Ruin || m.Foe is Unit u && u.Inside || m.Distance(m.Foe) > (m.HauntFor > 0 ? 850 : 380))) m.Foe = null;
      if (m.Foe is Monster kin && !Mad(m, Time) && !Mad(kin, Time) && !AreFeuding(m, kin)) m.Foe = null; // the madness has passed, so they make up
      m.CalmFor = m.Foe != null ? 0 : m.CalmFor + dt;

      // a monster that has chased too far gives up and ignores that foe for a while. Raiders and hunters never do
      if (m.Foe is Unit && !m.Raiding && m.Hunting == null && m.HauntFor <= 0)
      {
        if (m.ChaseStart == null) m.ChaseStart = new Point(m.X, m.Y);
        if (m.LeashLength == 0) m.LeashLength = t.Leash * Rng.Range(.65f, 1.35f);
        if (m.Distance(m.ChaseStart.Value) > m.LeashLength) GiveUp(m, m.ChaseStart.Value);
      }
      else if (m.Foe == null) m.ChaseStart = null;

      bool inCombat = m.Foe != null || Time - m.HitAt < 5;
      if (t.Regen > 0) m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * t.Regen * (inCombat ? t.RegenInCombat : 1) * dt);
      RefillMana(m, ScoreOf(m, t.Wis), inCombat, dt);
      if (m.Perks.Regen > 0) m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * m.Perks.Regen * (inCombat && t.RegenInCombat > 0 ? t.RegenInCombat : 1) * dt);
      if (t.EvolvesTo != null && m.Level >= t.EvolveLevel && m.CalmFor > 20 && (t.EvolvesTo != WarLeaderType.Key || MayLeadAll(m)) && MayBecomeFiend(m))
      {
        string old = m.Name;
        Become(m, GameData.Monsters[t.EvolvesTo]);
        Float(m.X, m.Y - m.Radius - 16, old + " becomes a " + m.Name + "!", "#ff9a6a");
        t = m.Type;
      }
      if (t.Heal > 0 && m.Feels(EffectKind.Silence, Time) <= 0 && (m.HealIn -= dt) <= 0 && CanHeal(m) && HealFamily(m)) { m.HealIn = 2.5f; SpendHeal(m); }

      if (m.LeavesAt > 0 && m.LeavesAt <= Time) SlipAway(m);
      if (m.FleeFor > 0)
      {
        var refuge = Refuge(m);
        m.FleeFor = refuge == null ? 0 : m.FleeFor - dt;
        if (refuge != null) RunAway(m, refuge.Value, dt);
        if (m.FleeFor <= 0) m.Frightened = m.Cornered = false;
        return;
      }
      if (m.ThinkIn <= 0) { m.ThinkIn = Rng.Range(.4f, .8f); Think(m); }
      if (t.Behaviour == "scav" && Eats(m, dt)) return;
      if (m.Feels(EffectKind.Silence, Time) <= 0) UseSkills(m, dt * pace);
      if (m.Dead) return;
      if (t.Behaviour == "colossus") { UpdateCairnbackBody(m, dt); return; }
      if (t.Behaviour == "duelist") RiderShoves(m, dt);
      if (m.Foe != null && m.Foe.Dead) m.Foe = null;
      if (m.Foe != null)
      {
        // web spinners back away from melee heroes while they shoot
        if (t.Behaviour == "web" && m.Foe is Hero near && near.Range < 40 && m.Distance(near) < m.Range * .6f)
        {
          float d = Math.Max(1, m.Distance(near));
          Step(m, m.X + (m.X - near.X) / d * 40, m.Y + (m.Y - near.Y) / d * 40, m.Speed * .8f, dt);
          if (m.Cooldown <= 0) { m.Cooldown = TurnOf(m); Attack(m, near); }
        }
        else Fight(m, m.Foe, m.Speed, dt);
      }
      else if (m.Goal != null && m.Distance(m.Goal.Value) > 6) Step(m, m.Goal.Value.X, m.Goal.Value.Y, m.Speed * Pace(m), dt);
    }

    /// <summary>Monsters stroll unless they are after something. A warband keeps together: its leader goes slower and stragglers hurry.</summary>
    static float Pace(Monster m)
    {
      if (m.Turncoat) return 1;
      if (m.Raiding && m.Warband != null && !m.Warband.Leader.Dead) return m.Warband.Leader == m ? .85f : m.Distance(m.Goal.Value) > 50 ? 1.3f : .95f;
      return m.Raiding || m.Hunting != null ? 1 : m.Trailing != null || m.Duel?.RecoverUntil > 0 ? .9f : .55f;
    }

    /// <summary>Drops its foe, ignores it for a while and walks back.</summary>
    void GiveUp(Monster m, Point to)
    {
      if (m.Foe is Unit) { m.Ignoring = m.Foe; m.IgnoreUntil = Time + Rng.Range(4, 7); }
      m.Foe = null;
      m.ChaseStart = null;
      m.Goal = to;
    }

    /// <summary>Where a frightened monster runs: its lair, or its band's ground.</summary>
    static Point? Refuge(Monster m) => m.Home != null ? new Point(m.Home.X, m.Home.Y) : m.Band != null ? new Point(m.Band.X, m.Band.Y) : (Point?)null;

    /// <summary>
    /// Runs for its refuge, unless that would take it to its enemies: a hunting band's ground is wherever its prey stands, and heroes may be storming its lair.
    /// Then it runs from the nearest of them. A frightened monster does that too when it is home already and foes are near.
    /// </summary>
    void RunAway(Monster m, Point refuge, float dt)
    {
      var threat = Closer(m, Closer(m, Nearest(Heroes, m, 250, h => !h.Inside), Nearest(Pets, m, 250)), Nearest(Townsfolk, m, 250, t => t.Role == TownRole.Guard));
      if (threat != null && (m.Frightened || m.Home == null))
      {
        float home = m.Home?.Radius ?? 0;
        if (threat.Distance(refuge) < home + 120 || m.Frightened && m.Distance(refuge) < home + 40) m.Cornered = true;
        if (m.Cornered) refuge = AwayFrom(m, threat, 200);
      }
      Step(m, refuge.X, refuge.Y, m.Speed, dt);
    }

    // ---------- losing heart ----------

    /// <summary>Below this morale a monster falls back. Behaviours without a number never do: undead and trolls fight to the end.</summary>
    static float Nerve(MonsterType t)
    {
      switch (t.Behaviour)
      {
        case "swarm": case "arson": return .45f;
        case "pack": case "ambush": case "web": case "stalker": case "mimic": return .3f;
        case "scav": return .4f;
        case "kite": case "wisp": return .25f;
        default: return 0;
      }
    }

    float Might(Unit u) => u.Hp * DamageRate(u);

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
      if (nerve == 0 || Refuge(m) == null || m.Scouts != null || m.Warband != null || m.Type == WarLeaderType || m.SteadyUntil > Time || Mad(m, Time) || m.Raiding && m.Type.Family == "gnar" || Morale(m) >= nerve) return false;
      Flee(m, m.Type.Behaviour == "ambush" ? 6 : Rng.Range(3, 6));
      m.SteadyUntil = Time + m.FleeFor + 6;
      m.Hunting = null;
      if (m.Type.Leader || Rng.Chance(.25f)) Float(m.X, m.Y - m.Radius - 12, "Falls back!", "#d8d2c4");
      return true;
    }

    /// <summary>False if nobody needs it.</summary>
    bool HealFamily(Monster m)
    {
      Monster worst = null;
      float lowest = .85f;
      foreach (var o in Monsters) if (!o.Dead && o.Type.Family == m.Type.Family && o.Distance(m) < 130 && o.HpShare < lowest) { lowest = o.HpShare; worst = o; }
      if (worst == null) return false;
      worst.Hp = Math.Min(worst.MaxHp, worst.Hp + m.Type.Heal * m.Strength * (1 + .08f * (m.Level - 1)));
      Float(worst.X, worst.Y - worst.Radius - 10, "+", "#9fe07a");
      if (worst != m) Link(m, worst, "#9fe07a");
      MonsterXp(m, 2);
      return true;
    }

    bool Fair(Monster m, Unit u) => !u.Dead && !u.Inside && !(u is Hero h && Unseen(h)) && !(m.Ignoring == u && m.IgnoreUntil > Time);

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
        if (m.Turncoat) TurncoatThinks(m); else if (!(m.Foe is Monster)) m.Foe = Nearest(Monsters, m, 220);
        return;
      }
      if (ai == "colossus") { CairnbackThinks(m); return; }
      if (ai == "scav") { CrawlerThinks(m); return; }
      if (ai == "duelist") { RiderThinks(m); return; }
      if (ai == "tracker") { HoundThinks(m); return; }
      bool town = m.Home?.Type.Town == true;
      float notice = (m.Raiding || town ? 190 : 140) * (ai == "ambush" ? .8f : 1) * InTheDark(NightOf(m).Notice);
      if (ai == "mimic" && m.Shape == null)
      {
        var model = m.Foe as Hero ?? Nearest(Heroes, m, 220, h => !h.Inside);
        if (model != null) TakeShape(m, model);
      }

      // someone hitting it matters more than a wall
      if (m.Foe is Building && m.HitBy != null && Fair(m, m.HitBy) && Time - m.HitAt < 1.5f && m.HitBy.Distance(m) < 260 && Rng.Chance(Sacks(m) && !Delays(m) ? BurnerTurns : .6f)) m.Foe = m.HitBy;
      if (m.Foe is Unit && FallsBack(m) || m.Scouts != null && ScoutThinks(m, notice)) return;
      if (m.Foe != null)
      {
        if (m.Band != null) BandTurnsBack(m);
        else if (m.Foe is Monster && KeepsHome(m) && m.Foe.Distance(m.Home) > HomeFeudReach) GiveUp(m, new Point(m.Home.X + Rng.Range(-60, 60), m.Home.Y + Rng.Range(-60, 60)));
        return;
      }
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

      if (Sacks(m)) { SackerThinks(m, notice); return; }
      Entity target = null;
      if (ai == "arson") target = (Entity)NearestPerson(m, 60) ?? Nearest(Buildings, m, notice * 1.6f, b => b.Standing && b.BurnFor <= 0);
      else if (ai == "relentless") target = (Entity)NearestPerson(m, 60) ?? Nearest(Buildings, m, notice * 1.4f, b => !b.Ruin);
      else if (ai == "kite") target = WeakestHero(m, notice * 1.3f);
      else if (ai == "web") target = Nearest(Heroes, m, notice * 1.3f, h => Fair(m, h) && h.Feels(EffectKind.Chill, Time) <= 0);
      target = target ?? (Entity)NearestPerson(m, notice) ?? Nearest(Buildings, m, m.Raiding || town ? 230 : 110, b => !b.Ruin);
      bool homebody = (ai == "ambush" || ai == "troll") && !m.Roams && !m.Raiding && m.Home != null;
      if (target != null && homebody && target.Distance(m.Home) > (ai == "troll" ? 380 : 280)) target = null;
      if (m.Band != null && target != null && (target is Building || target.Distance(m.Band.X, m.Band.Y) > 300 && target.Distance(m) > 60)) target = null;
      var rival = Rival(m, notice * .9f);
      if (rival != null && (target == null || !(target is Building) && rival.Distance(m) < target.Distance(m))) target = rival;
      if (target != null && IsGnarling(m) && !(target is Monster)) target = GnarlingTarget(m, target, notice);
      if (ai == "mimic" && target is Hero strong && Might(strong) > Might(m) * 1.25f) target = null; // it only starts fights it can win
      if (target != null) { m.Foe = target; return; }
      if (m.FleeFor > 0) return;

      if (m.Warband != null && m.Warband.Leader.Dead) m.Warband = null;
      if (m.Warband != null && m.Warband.Leader != m) { m.Goal = MarchSpot(m); return; }
      if (m.Type == WarLeaderType && !m.Raiding) { WarLeaderMoves(m); return; }
      if (m.Scouts != null) { ScoutMoves(m); return; }
      if (m.Band != null && !m.Raiding) { if (ai != "mimic" || !AvoidsItsLikeness(m)) Wander(m); return; }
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
      if (GathersAroundChief(m)) return;
      if (m.Goal != null && m.Distance(m.Goal.Value) >= 8) return;
      float a = Rng.Range(0, MathF.PI * 2), d = m.Roams ? KeepsHome(m) ? Rng.Range(80, HomeGroundReach) : Rng.Range(150, 950) : town ? Rng.Range(20, 90) : homebody ? Rng.Range(10, 110) : Rng.Range(30, 200);
      float x = Map.ClampX(m.Home.X + Maths.Cos(a) * d, 40), y = Map.ClampY(m.Home.Y + Maths.Sin(a) * d, 40);
      if (m.Roams && NearBuilding(x, y, 420)) return; // roamers keep clear of the town
      m.Goal = new Point(x, y);
    }
  }
}
