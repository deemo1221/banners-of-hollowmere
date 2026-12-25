using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The town: buildings, houses, tax, peasants, guards and tax collectors.
  public sealed partial class World
  {
    /// <summary>Buildings are drawn and collide at this many times their base size.</summary>
    public const float BuildingScale = 1.3f;
    const int StartHouses = 6, CrewPerJob = 3, GuardsPerTower = 2, MaxCoffer = 250;
    const float TaxEvery = 30, MendAfter = 20, MendRate = .004f, GuildTax = .25f, NearTown = 240;
    static readonly int[] GuardsByTier = { 0, 2, 3, 4 }, PeasantsByTier = { 0, 2, 3, 4 };

    Building AddBuilding(Kingdom k, string key, float x, float y, bool done)
    {
      var t = GameData.Buildings[key];
      var b = new Building { Id = nextId++, Kingdom = k, Type = t, X = x, Y = y, Radius = t.Radius * BuildingScale, MaxHp = t.Hp, Hp = done ? t.Hp : t.Hp * .1f, Done = done, Progress = done ? 1 : 0, TaxClock = Rng.Range(0, TaxEvery) };
      Buildings.Add(b);
      return b;
    }

    void UpdateBuilding(Building b, float dt)
    {
      b.Flash -= dt;
      if (b.BurnFor > 0)
      {
        b.BurnFor -= dt;
        if (b.Standing)
        {
          NoteDamage(b, b.BurnedBy, b.MaxHp * .008f * dt);
          b.Hp -= b.MaxHp * .008f * dt;
          b.HurtAt = Time;
          if (b.Hp <= 0) { Die(b, b.BurnedBy); return; }
        }
        else b.BurnFor = 0;
      }
      int crew = Crew(b);
      if (!b.Done)
      {
        float rate = crew / 16f;
        b.Progress += dt * rate;
        b.Hp = Math.Min(b.MaxHp, b.Hp + b.MaxHp * .9f * dt * rate);
        if (b.Progress >= 1)
        {
          Log(b.Kingdom, b.Ruin ? "Peasants have rebuilt a " + b.Name + "." : "The " + b.Name + " is complete.");
          NoteBuilt(b, b.Ruin ? "rebuilt" : "built");
          b.Done = true; b.Progress = 1; b.Ruin = false;
          Sound("done", b.X, b.Y);
        }
        return;
      }
      if (b.Hp < b.MaxHp && b.BurnFor <= 0 && Time - b.HurtAt >= MendAfter) b.Hp = Math.Min(b.MaxHp, b.Hp + b.MaxHp * MendRate * dt);
      if (b.Order != null)
      {
        b.Order.Progress += dt * crew / b.Order.Work;
        if (b.Order.Progress >= 1) FinishOrder(b);
      }
      if (b.Training > 0 && (b.TrainingLeft -= dt) <= 0)
      {
        b.Training--;
        b.TrainingLeft = TrainingTime;
        var h = AddHero(b);
        Log(b.Kingdom, h.Name + " the " + h.Class.Name + " finishes training and joins your service.");
        Sound("horn", b.X, b.Y);
      }
      if (b.Type.Tax > 0 && (b.TaxClock += dt) >= TaxEvery)
      {
        b.TaxClock -= TaxEvery;
        float before = b.Coffer;
        b.Coffer = Math.Min(MaxCoffer, b.Coffer + MathF.Round(b.Type.Tax * TaxEvery));
        NoteCoffer(b.Kingdom, "Tax: " + b.Type.Name, b.Coffer - before);
      }
      if (b.Type.Key == "shrine")
      {
        foreach (var h in Heroes) if (h.Kingdom == b.Kingdom) ShrineHeal(b, h, dt);
        foreach (var t in Townsfolk) if (t.Kingdom == b.Kingdom) ShrineHeal(b, t, dt);
      }
      if (b.Armed && (b.Cooldown -= dt) <= 0)
      {
        var m = OrRival(Nearest(Monsters, b, 190, o => !o.Turncoat), b.Kingdom, b, 190);
        if (m != null)
        {
          b.Cooldown = 1.1f;
          Projectiles.Add(new Projectile { X = b.X, Y = b.Y - 40, Target = m, Source = b, Damage = 9, Speed = 360 });
          Sound("bow", b.X, b.Y);
        }
      }
    }

    static void ShrineHeal(Building shrine, Unit u, float dt)
    {
      if (!u.Dead && !u.Inside && u.Hp < u.MaxHp && u.Distance(shrine) < 150) u.Hp = Math.Min(u.MaxHp, u.Hp + u.MaxHp * .03f * dt);
    }

    int Crew(Building b)
    {
      int n = 0;
      foreach (var t in Townsfolk) if (!t.Dead && t.Working == b) n++;
      return Math.Min(CrewPerJob, n);
    }

    void FinishOrder(Building b)
    {
      var k = b.Kingdom;
      var done = b.Order;
      b.Order = null;
      NoteBuilt(b, done.Kind == WorkKind.Archers ? "archers posted" : "upgraded");
      Sound("done", b.X, b.Y);
      if (done.Kind == WorkKind.Archers)
      {
        b.Armed = true;
        Log(k, "Archers take up their post in a Watchtower.");
        return;
      }
      if (done.Kind == WorkKind.ShopTier)
      {
        int tier = ++k.ShopTiers[b.Type.Key];
        Log(k, "Your " + b.Name + "s reach tier " + tier + ". New items can be researched.");
        Toast(k, b.Name + " upgraded to tier " + tier);
        return;
      }
      if (done.Kind == WorkKind.Temple)
      {
        b.TempleLevel++;
        foreach (var p in GameData.Powers.Values)
          if (p.Temple == b.Type.Key && p.Level == b.TempleLevel) Log(k, "The " + b.Name + " reaches level " + b.TempleLevel + ". It can now cast " + p.Name + ".");
        Toast(k, b.Name + " raised to level " + b.TempleLevel);
        return;
      }
      k.KeepTier++;
      b.MaxHp += 800; b.Hp += 800;
      foreach (var t in Townsfolk) if (t.Kingdom == k && t.Role == TownRole.Guard) t.Hp = t.MaxHp = GuardHp(k);
      Log(k, "The Crown Keep rises to tier " + k.KeepTier + ": more guards and peasants report for duty.");
      Toast(k, "Keep upgraded to tier " + k.KeepTier + "!");
    }

    void UpdateKingdom(Kingdom k, float dt)
    {
      if ((k.RevealIn -= dt) <= 0)
      {
        k.RevealIn = .3f;
        foreach (var h in Heroes) if (h.Kingdom == k && !h.Dead && !h.Inside) k.Reveal(h.X, h.Y, Math.Max(3, (int)MathF.Round((h.Class.Vision + h.Perks.Vision) * (1 - NightBlindness * Dark))), Time);
        foreach (var b in Buildings) if (b.Kingdom == k && !b.Dead) k.Reveal(b.X, b.Y, b == k.Keep ? 12 : b.Type.Key == "tower" ? 8 : 4, Time);
      }
      if ((k.MeasureIn -= dt) <= 0) { k.MeasureIn = .5f; MeasureDefence(k); WatchTown(k); }
      UpdateResearch(k, dt);
      UpdateBonds(k, dt);
      UpdateParties(k, dt);
      UpdateLoyalty(k, dt);
      GrowTown(k, dt);
      Decorate(k, dt);
      SendVillagers(k, dt);
      FillTownRoles(k, dt);
    }

    // ---------- growth ----------

    void GrowTown(Kingdom k, float dt)
    {
      int grates = 0;
      foreach (var l in Lairs) if (l.Type.Key == "grate" && !l.Dead && NearestRealm(l.X, l.Y) == k) grates++;
      if (grates < Math.Max(k.HeroesHired > 0 ? 1 : 0, k.HousesAdded / 6)) OpenGrate(k);
      if ((k.HouseIn -= dt) > 0) return;
      OpenTavern(k);
      int houses = 0, others = 0, heroes = 0;
      foreach (var b in Buildings) if (b.Kingdom == k && !b.Dead) { if (b.Type.Key == "house") houses++; else if (b.Done && !b.Type.Decoration) others++; }
      foreach (var h in Heroes) if (h.Kingdom == k && !h.Dead) heroes++;
      k.HouseIn = Rng.Range(22, 32) * (1 + houses / 20f);
      if (houses < (int)(StartHouses + heroes * .9f + others * .7f) && SpawnHouse(k) != null && (houses + 1) % 5 == 0) Log(k, "Hollowmere grows: " + (houses + 1) + " houses now.");
    }

    /// <summary>Houses, taverns and decorations go up on their own. When destroyed they fall into ruins, and peasants rebuild them for free.</summary>
    static bool GrowsByItself(Building b) => b.Type.Key == "house" || b.Type.Key == "tavern" || b.Type.Decoration;

    /// <summary>Finds a spot near the middle of town, or the outermost one it can for things that belong at the edge.</summary>
    Building SpawnHouse(Kingdom k, string type = "house", bool atTheEdge = false)
    {
      var near = Buildings.FindAll(b => b.Kingdom == k && b.Standing);
      if (near.Count == 0) return null;
      float r = GameData.Buildings[type].Radius * BuildingScale, best = float.MaxValue;
      Point spot = default;
      for (int i = 0; i < 120; i++)
      {
        var o = Rng.Pick(near);
        float a = Rng.Range(0, MathF.PI * 2), d = o.Radius + r + Rng.Range(34, 110), x = o.X + Maths.Cos(a) * d, y = o.Y + Maths.Sin(a) * d;
        if (!HouseFits(k, x, y, r)) continue;
        int neighbours = 0;
        foreach (var b in Buildings) if (b.Type.Key == "house" && b.Distance(x, y) < 165) neighbours++;
        float score = atTheEdge ? Rng.Range(0, 160) - k.Keep.Distance(x, y) : k.Keep.Distance(x, y) * (1 - .1f * Math.Min(neighbours, 4)) + Rng.Range(0, 240);
        if (score < best) { best = score; spot = new Point(x, y); }
      }
      if (best == float.MaxValue) return null;
      if (type == "house") k.HousesAdded++;
      return AddBuilding(k, type, spot.X, spot.Y, true);
    }

    bool HouseFits(Kingdom k, float x, float y, float r)
    {
      if (x < r + 20 || y < r + 20 || x > Map.Width - r - 20 || y > Map.Height - r - 20 || !k.Seen(x, y)) return false;
      foreach (var b in Buildings) if (!b.Dead && b.Distance(x, y) < b.Radius + r + 28) return false;
      foreach (var l in Lairs) if (l.Distance(x, y) < l.Radius + r + (l.Type.Town ? 20 : 140)) return false;
      foreach (var p in Places) if (p.Distance(x, y) < p.Radius + r + 20) return false;
      return true;
    }

    void OpenGrate(Kingdom k)
    {
      var houses = Buildings.FindAll(b => b.Kingdom == k && b.Type.Key == "house");
      if (houses.Count == 0) return;
      float r = GameData.Lairs["grate"].Radius;
      for (int i = 0; i < 40; i++)
      {
        var h = Rng.Pick(houses);
        float a = Rng.Range(0, MathF.PI * 2), d = h.Radius + r + Rng.Range(12, 60), x = h.X + Maths.Cos(a) * d, y = h.Y + Maths.Sin(a) * d;
        if (!k.Seen(x, y) || Buildings.Exists(b => b.Distance(x, y) < b.Radius + r + 6) || Lairs.Exists(l => l.Distance(x, y) < 150)) continue;
        AddLair("grate", x, y);
        Log(k, "A sewer grate opens as the town grows. Something is moving down there.");
        return;
      }
    }

    // ---------- people ----------

    static float GuardHp(Kingdom k) => 80 + 30 * (k.KeepTier - 1);

    void FillTownRoles(Kingdom k, float dt)
    {
      for (int i = k.Respawns.Count - 1; i >= 0; i--)
      {
        var r = k.Respawns[i];
        r.In -= dt;
        k.Respawns[i] = r;
        if (r.In > 0) continue;
        k.Respawns.RemoveAt(i);
        if (r.Post == null || !r.Post.Dead) AddTownsman(k, r.Role, r.Post);
      }
      if ((k.CollectorCheckIn -= dt) > 0) return;
      k.CollectorCheckIn = 1;
      foreach (var t in Townsfolk) if (t.Kingdom == k && t.Post != null && t.Post.Dead) t.Dead = true; // a fallen tower's guards leave town
      k.Respawns.RemoveAll(r => r.Post != null && r.Post.Dead);
      Fill(k, TownRole.Guard, null, GuardsByTier[k.KeepTier]);
      Fill(k, TownRole.Peasant, null, PeasantsByTier[k.KeepTier]);
      int buildings = 0;
      foreach (var b in Buildings) if (b.Kingdom == k && !b.Dead && b != k.Keep) buildings++;
      Fill(k, TownRole.Collector, null, Math.Min(6, 1 + buildings / 10));
      foreach (var b in Buildings) if (b.Kingdom == k && b.Type.Key == "tower" && b.Standing) Fill(k, TownRole.Guard, b, GuardsPerTower);
    }

    void Fill(Kingdom k, TownRole role, Building post, int want)
    {
      foreach (var t in Townsfolk) if (!t.Dead && t.Kingdom == k && t.Role == role && t.Post == post) want--;
      foreach (var r in k.Respawns) if (r.Role == role && r.Post == post) want--;
      for (; want > 0; want--) AddTownsman(k, role, post);
    }

    void AddTownsman(Kingdom k, TownRole role, Building post)
    {
      var at = post ?? k.Keep;
      float hp = role == TownRole.Guard ? GuardHp(k) : 45;
      Townsfolk.Add(new Townsman
      {
        Id = nextId++, Kingdom = k, Role = role, Post = post, FirstName = Rng.Pick(GameData.FirstNames), X = at.X + Rng.Range(-12, 12), Y = at.Y + at.Radius + 6,
        Radius = role == TownRole.Guard ? 7 : 6, Hp = hp, MaxHp = hp, Range = 8, Speed = 62
      });
    }

    void UpdateTownsman(Townsman t, float dt)
    {
      t.Moving = false;
      t.Flash -= dt; t.Cooldown -= dt; t.ThinkIn -= dt;
      if (t.StunnedUntil > Time) return;
      if (t.Role == TownRole.Guard) UpdateGuard(t, dt);
      else if (t.Role == TownRole.Peasant) UpdatePeasant(t, dt);
      else if (t.Role == TownRole.Villager) UpdateVillager(t, dt);
      else UpdateCollector(t, dt);
    }

    bool InTown(Kingdom k, Entity e, float pad) => Buildings.Exists(b => b.Kingdom == k && !b.Dead && (b == k.Keep || b.Type.Key == "house") && b.Distance(e) < b.Radius + pad);

    void UpdateGuard(Townsman g, float dt)
    {
      var k = g.Kingdom;
      bool tower = g.Post != null;
      var post = g.Post ?? k.Keep;
      bool Near(Unit u) => !(u is Monster ally && ally.Turncoat) && k.Seen(u.X, u.Y) && (tower ? u.Distance(post) < 280 : InTown(k, u, 110));
      if (g.Foe != null && (g.Foe.Dead || g.Foe is Unit gone && gone.Inside || (tower ? g.Foe.Distance(post) > 300 : !InTown(k, g.Foe, 170)))) g.Foe = null;
      if (g.ThinkIn <= 0)
      {
        float wait = g.ThinkIn = Rng.Range(.4f, .7f);
        float reach = tower ? 260 : 300;
        if (g.Foe == null) g.Foe = OrRival(Nearest(Monsters, g, reach, Near), k, g, reach, Near);
        if (g.Foe == null && (g.Goal == null || g.Distance(g.Goal.Value) < 8) && (g.WaitFor -= wait) <= 0)
        {
          g.WaitFor = tower ? 0 : Rng.Range(1.5f, 4);
          var houses = tower ? null : Buildings.FindAll(b => b.Kingdom == k && !b.Dead && b.Type.Key == "house");
          if (houses == null || houses.Count == 0 || Rng.Chance(.12f))
          {
            float a = Rng.Range(0, MathF.PI * 2), d = post.Radius + Rng.Range(20, 110);
            g.Goal = new Point(post.X + Maths.Cos(a) * d, post.Y + Maths.Sin(a) * d * .8f);
          }
          else
          {
            var h = Rng.Pick(houses);
            g.Goal = new Point(h.X + Rng.Range(-10, 10), h.Y + h.Radius + 10);
          }
        }
      }
      if (g.Foe != null) Fight(g, g.Foe, 62, dt);
      else if (g.Goal != null && g.Distance(g.Goal.Value) > 6) Step(g, g.Goal.Value.X, g.Goal.Value.Y, tower ? 40 : 46, dt);
    }

    /// <summary>What peasants work on first. 0: upgrades and repairs on main buildings. 1: main buildings still to be built. 2: houses, taverns and decorations. -1: no work.</summary>
    static int WorkRank(Building b) => b.Done && b.Order == null && b.Hp >= b.MaxHp * .99f ? -1 : GrowsByItself(b) ? 2 : b.Done ? 0 : 1;

    Building FindJob(Townsman p, int betterThan)
    {
      Building best = null;
      float bestScore = float.MaxValue;
      foreach (var b in Buildings)
      {
        if (b.Dead || b.Kingdom != p.Kingdom) continue;
        int rank = WorkRank(b), crew = 0;
        if (rank < 0 || rank >= betterThan) continue;
        foreach (var o in Townsfolk) if (o != p && !o.Dead && o.Job == b) crew++;
        bool full = crew >= CrewPerJob;
        if (full && p.Job != null) continue;
        float score = (full ? 1e6f : 0) + rank * 1e5f + p.Distance(b) + (!b.Done || b.Order != null ? 0 : (b == p.Kingdom.Keep ? 100 : 300) * b.HpShare) + crew * 250;
        if (score < bestScore) { bestScore = score; best = b; }
      }
      return best;
    }

    void UpdatePeasant(Townsman p, float dt)
    {
      var k = p.Kingdom;
      if (p.Job != null && (p.Job.Dead || p.Job.Done && p.Job.Order == null && p.Job.Hp >= p.Job.MaxHp)) p.Job = p.Working = null;
      if (p.Job == null) { if (p.ThinkIn <= 0) { p.Job = FindJob(p, 9); p.ThinkIn = .3f; } }
      else if (p.ThinkIn <= 0)
      {
        p.ThinkIn = 1;
        var better = FindJob(p, WorkRank(p.Job));
        if (better != null) { p.Job = better; p.Working = null; }
      }
      if (p.Job != null)
      {
        var b = p.Job;
        if (p.Distance(b) >= b.Radius + 10) { p.Working = null; Step(p, b.X + (p.Id % 3 - 1) * b.Radius * .6f, b.Y + b.Radius * .6f, 55, dt); return; }
        p.Working = b;
        if (Rng.Chance(dt * 1.5f)) { p.LastAttack = Time; Sound("hammer", b.X, b.Y); }
        if (b.Done) b.Hp = Math.Min(b.MaxHp, b.Hp + (14 + 8 * k.KeepTier) * dt);
        return;
      }
      if (p.Goal == null || p.Distance(p.Goal.Value) < 6)
      {
        float a = Rng.Range(0, MathF.PI * 2);
        p.Goal = new Point(k.Keep.X + Maths.Cos(a) * Rng.Range(60, 130), k.Keep.Y + k.Keep.Radius + Maths.Sin(a) * 40);
      }
      Step(p, p.Goal.Value.X, p.Goal.Value.Y, 30, dt);
    }

    void UpdateCollector(Townsman c, float dt)
    {
      var k = c.Kingdom;
      if (c.Job != null && (c.Job.Dead || c.Job.Coffer < 1)) c.Job = null;
      if (c.Job == null && c.Carrying < k.CollectorLimit)
      {
        float best = 0;
        foreach (var b in Buildings)
        {
          if (b.Kingdom != k || b == k.Keep || !b.Standing || b.Coffer < 10 || Townsfolk.Exists(o => o != c && !o.Dead && o.Role == TownRole.Collector && o.Job == b)) continue;
          float score = b.Coffer / (1 + c.Distance(b) / 300);
          if (score > best) { best = score; c.Job = b; }
        }
      }
      if (c.Job != null)
      {
        if (c.Distance(c.Job) >= c.Job.Radius + 8) { Step(c, c.Job.X, c.Job.Y + c.Job.Radius * .5f, 36, dt); return; }
        int taken = (int)c.Job.Coffer;
        c.Carrying += taken;
        c.Job.Coffer -= taken;
        c.Job = null;
        return;
      }
      if (c.Distance(k.Keep) >= k.Keep.Radius + 10) { if (c.Carrying > 0 || c.Distance(k.Keep) > k.Keep.Radius + 60) Step(c, k.Keep.X, k.Keep.Y + k.Keep.Radius, 36, dt); return; }
      int atKeep = (int)k.Keep.Coffer;
      k.Keep.Coffer -= atKeep;
      c.Carrying += atKeep;
      if (c.Carrying == 0) return;
      k.Gold += c.Carrying;
      k.Banked += c.Carrying;
      Add(k.Ledger.GoldIn, "Tax collectors", c.Carrying);
      Float(k.Keep.X, k.Keep.Y - 60, "+" + c.Carrying + " gold", "#ffe28a");
      Sound("coins", k.Keep.X, k.Keep.Y);
      c.Carrying = 0;
    }

    // ---------- how well the town is defended ----------

    void MeasureDefence(Kingdom k)
    {
      float total = 0, home = 0, attack = 0;
      foreach (var h in Heroes)
      {
        if (h.Dead || h.Kingdom != k) continue;
        float s = StrengthOf(h);
        total += s;
        if (AtHome(h) && Fit(h)) home += s;
      }
      foreach (var t in Townsfolk) if (!t.Dead && t.Kingdom == k && t.Role == TownRole.Guard) home += .045f * MathF.Sqrt(t.MaxHp * GuardAttack(k) / t.AttackEvery) * t.HpShare;
      foreach (var b in Buildings) if (b.Kingdom == k && b.Armed && b.Standing) home += .045f * MathF.Sqrt(b.MaxHp * 9 / 1.1f) * b.HpShare;
      foreach (var m in Monsters)
      {
        if (m.Dead) continue;
        if (Kingdoms.Count > 1 && NearestRealm(m.X, m.Y) != k) continue; // somebody else's problem
        bool raider = m.Raiding || m.Hunting != null;
        if (raider || (m.Home?.Type.Town == true || m.HauntFor > 0 || m.Foe != null) && NearBuilding(m.X, m.Y, NearTown)) attack += m.Threat * m.HpShare;
      }
      if (Rivalry) foreach (var h in Heroes) if (Hostile(k, h) && !h.Dead && !h.Inside && Buildings.Exists(b => b.Kingdom == k && !b.Dead && b.Distance(h) < b.Radius + NearTown)) attack += StrengthOf(h);
      k.Defence = home;
      k.Attack = attack;
      k.DefenceWanted = Math.Max(.25f * total, 1.25f * attack);
    }
  }
}
