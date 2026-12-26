using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // True wanderers belong to no lair: Fetchlings, Ossuary Crawlers, the Cairnback, the Oathless Rider and Dirgehounds.
  public sealed partial class World
  {
    const int WanderersAtStart = 12;
    const float ScentLasts = 60, SeesHounds = 260, RiderSees = 500, RiderRests = .4f;
    static readonly MonsterType Fetchling = GameData.Monsters["fetch"];
    /// <summary>What a Fetchling can copy from a hero.</summary>
    static readonly AbilityKind[] Copied = { AbilityKind.Strike, AbilityKind.Area, AbilityKind.Volley, AbilityKind.HealSelf, AbilityKind.Shield, AbilityKind.Buff, AbilityKind.Leap };

    float wanderersIn = -1, cairnbackIn = -1, scentIn;
    readonly List<Scent> scents = new List<Scent>();

    static bool IsWanderer(string family) => family == "fetch" || family == "ossuary" || family == "rider" || family == "hound";

    // ---------- arriving ----------

    void UpdateWanderers(float dt)
    {
      LeaveScents(dt);
      UpdateCairnback(dt);
      if (wanderersIn < 0)
      {
        wanderersIn = Rng.Range(25, 40);
        for (int i = 0; i < WanderersAtStart; i++) SendWanderer();
      }
      if ((wanderersIn -= dt) > 0) return;
      wanderersIn = Rng.Range(30, 50) * Math.Max(.45f, 1 - Time / 2400);
      var bands = new HashSet<Band>();
      foreach (var m in Monsters) if (!m.Dead && m.Band != null && IsWanderer(m.Type.Family)) bands.Add(m.Band);
      if (bands.Count < 3 + HighestKeep() + Math.Min(4, (int)(Time / 360))) SendWanderer();
    }

    int Alive(string kind)
    {
      string family = GameData.Monsters[kind].Family;
      int n = 0;
      foreach (var m in Monsters) if (!m.Dead && m.Type.Family == family) n++;
      return n;
    }

    /// <summary>Kinds this region favours come more often, and kinds already about come less.</summary>
    void SendWanderer()
    {
      var weights = new float[GameData.Wanderers.Length];
      float total = 0;
      for (int i = 0; i < weights.Length; i++)
      {
        var w = GameData.Wanderers[i];
        int alive = Alive(w.Monster);
        if (w.AtOnce > 0 && alive >= w.AtOnce) continue;
        total += weights[i] = w.Weight * (w.Favourite.TryGetValue(Region.Key, out float liked) ? liked : 1) * (alive > 0 ? .3f : 1);
      }
      var to = WildSpot();
      if (to == null) return;
      float roll = Rng.Range(0, total);
      Wanderer chosen = null;
      for (int i = 0; i < weights.Length; i++) if (weights[i] > 0) { chosen = GameData.Wanderers[i]; if ((roll -= weights[i]) <= 0) break; }
      SendBand(chosen.Monster, chosen.Fewest + Rng.Below(chosen.Most - chosen.Fewest + 1), to.Value);
    }

    // ---------- the Cairnback ----------

    /// <summary>One at a time. The first comes a minute or two in, the next 4 to 7 minutes after the last one falls.</summary>
    void UpdateCairnback(float dt)
    {
      if (Time < 90) return;
      if (Alive("cairnback") > 0) { cairnbackIn = Rng.Range(240, 420); return; }
      if (cairnbackIn < 0) cairnbackIn = Rng.Range(0, 60);
      if ((cairnbackIn -= dt) > 0) return;
      cairnbackIn = 30;
      var trek = PlanTrek(Rng.Range(0, MathF.PI * 2), Rng.Chance(.5f) ? 1 : -1);
      var start = trek.Points[0];
      if (Heroes.Exists(h => !h.Dead && h.Distance(start) < 300)) return;
      var m = Hatch("cairnback", start.X, start.Y, 0, Region.Power, 1);
      m.Band = new Band { X = start.X, Y = start.Y };
      m.Trek = trek;
      Announce(null, "The ground shudders: a Cairnback is walking the wilds. Slaying it pays spoils like a lair.", "A Cairnback walks the wilds!");
    }

    /// <summary>Half a circle around the middle of the map, well outside every town.</summary>
    Trek PlanTrek(float angle, int turn)
    {
      float far = 0;
      foreach (var b in Buildings) if (!b.Dead) far = Math.Max(far, b.Distance(Map.Width / 2, Map.Height / 2));
      float reach = Math.Max(900, far + 700);
      var trek = new Trek { Turn = turn, EndAngle = angle + turn * MathF.PI };
      for (int i = 0; i <= 12; i++)
      {
        float a = angle + turn * i * MathF.PI / 12;
        trek.Points.Add(new Point(Map.ClampX(Map.Width / 2 + Maths.Cos(a) * reach, 80), Map.ClampY(Map.Height / 2 + Maths.Sin(a) * reach * .85f, 80)));
      }
      return trek;
    }

    void CairnbackThinks(Monster m)
    {
      if (m.Foe is Building || m.Foe != null && m.Distance(m.Foe) > 160) m.Foe = null;
      var trek = m.Trek;
      if (m.Distance(trek.Points[trek.Next]) < 30 && ++trek.Next == trek.Points.Count)
      {
        var next = PlanTrek(trek.EndAngle, Rng.Chance(.7f) ? trek.Turn : -trek.Turn);
        next.Next = 1; next.SlamIn = trek.SlamIn; next.Shelled = trek.Shelled; next.ShellUntil = trek.ShellUntil;
        trek = m.Trek = next;
      }
      m.Goal = trek.Points[trek.Next];
      m.Band.X = m.X; m.Band.Y = m.Y;
    }

    /// <summary>It never stops walking. It slams the ground when attacked, and hides in its shell the first time it is badly hurt.</summary>
    void UpdateCairnbackBody(Monster m, float dt)
    {
      var trek = m.Trek;
      if (!trek.Shelled && m.HpShare < .5f)
      {
        trek.Shelled = true;
        trek.ShellUntil = Time + 5;
        Affect(m, EffectKind.Shield, .8f, 5, m);
        Float(m.X, m.Y - m.Radius - 20, "Withdraws into its shell!", "#d8d2c4");
      }
      if (trek.ShellUntil > Time) return;
      trek.SlamIn -= dt;
      if (m.Foe != null && trek.SlamIn <= 0 && m.Cooldown <= 0)
      {
        var near = FoesOf(m).FindAll(o => o is Unit && o.Distance(m) < m.Radius + 60);
        if (near.Count > 0)
        {
          trek.SlamIn = 6;
          m.Cooldown = TurnOf(m);
          m.LastAttack = Time;
          Burst(m.X, m.Y, m.Radius + 60, "#c8b890");
          Float(m.X, m.Y - m.Radius - 20, "Ground Slam!", "#ffb27a");
          foreach (var o in near) if (Hit(o, Blow(m), m)) Affect(o, EffectKind.Chill, .4f, 3, m);
        }
      }
      if (m.Foe != null && InReach(m, m.Foe, 0) && m.Cooldown <= 0) { m.Cooldown = TurnOf(m); Attack(m, m.Foe); }
      if (m.Goal != null) Step(m, m.Goal.Value.X, m.Goal.Value.Y, m.Speed, dt);
    }

    /// <summary>A hoard in gold and experience, shared like a lair's.</summary>
    void PaySpoils(Monster m, Hero hero)
    {
      int spoils = (int)MathF.Round((m.Type.Hp * .12f + m.Type.Threat * 25) * (1 + Time / 1800) * Rng.Range(.85f, 1.15f));
      var crew = CrewOf(hero, m, 220);
      int share = (int)MathF.Round(spoils * .5f / (crew.Count + 1));
      Earn(hero, spoils - share * crew.Count, "Monster hoards");
      foreach (var h in crew) { Earn(h, share, "Monster hoards"); GainXp(h, m.Type.Xp * .5f * KillLessons, why: "Kills"); }
      Float(m.X, m.Y - m.Radius - 16, "+" + spoils + "g spoils", "#ffe28a");
      Log(null, "The " + m.Name + " has been slain by " + hero.Name + "! Its hoard pays " + spoils + " gold in spoils.");
      Toast(null, m.Name + " slain!");
    }

    // ---------- the Fetchling ----------

    /// <summary>Takes the reach, armor, strength and one skill of the first hero it meets, for good.</summary>
    void TakeShape(Monster m, Hero h)
    {
      var c = h.Class;
      float hp = 1 + .08f * (h.Level - 1), attack = 1 + .04f * (h.Level - 1), share = m.HpShare;
      var t = Fetchling.Copy();
      t.Name = "Fetchling (" + c.Name + ")";
      t.Armor = c.Armor; t.MagicResist = c.MagicResist; t.Magic = c.Magic; t.Range = c.Range; t.Cooldown = c.Cooldown; t.Heft = c.Heft;
      t.Speed = Math.Max(55, c.Speed * .95f);
      t.Hp = MathF.Round(t.Hp * hp);
      t.Attack = c.Attack * .8f * attack;
      t.Threat *= MathF.Sqrt(hp * attack);
      t.Xp += h.Level * 6;
      t.Loot += h.Level * 2;
      m.Type = t;
      m.Shape = h;
      var known = h.Skills.FindAll(s => s.Skill.Ability != null && Array.IndexOf(Copied, s.Skill.Ability.Kind) >= 0);
      if (known.Count > 0)
      {
        var from = Rng.Pick(known).Skill;
        var ability = from.Ability.Copy();
        ability.Power *= .6f;
        AddSkill(m, new Skill { Name = from.Name, Description = from.Description, Color = from.Color, Ability = ability });
      }
      Refresh(m);
      m.Hp = m.MaxHp * share;
      Puff(m.X, m.Y);
      Float(m.X, m.Y - m.Radius - 18, "Copies " + c.Name + "!", "#c9b8ff");
      Log(h.Kingdom, "A Fetchling has taken the shape of " + h.Name + " the " + c.Name + ".");
    }

    /// <summary>Once it has a shape it keeps away from the hero it copied. True if it is doing so.</summary>
    bool AvoidsItsLikeness(Monster m)
    {
      if (m.Shape == null || m.Shape.Dead || m.Shape.Inside || m.Distance(m.Shape) >= 220) return false;
      Settle(m, AwayFrom(m, m.Shape, 200));
      return true;
    }

    // ---------- the Ossuary Crawler ----------

    void CrawlerThinks(Monster m)
    {
      if (m.Foe is Unit && FallsBack(m)) return;
      if (m.Foe != null)
      {
        if (m.Foe is Building || m.Distance(m.Foe) > 260) GiveUp(m, new Point(m.X, m.Y));
        return;
      }
      if (m.Meal != null && !Corpses.Contains(m.Meal)) m.Meal = null;
      if (m.Meal == null)
      {
        float reach = 400;
        foreach (var c in Corpses)
        {
          float d = m.Distance(c.X, c.Y);
          if (d >= reach || NearBuilding(c.X, c.Y, 450) || Monsters.Exists(o => o != m && !o.Dead && o.Meal == c)) continue;
          reach = d;
          m.Meal = c;
        }
      }
      if (m.Meal != null)
      {
        Hero intruder = null;
        foreach (var h in Heroes) if (Fair(m, h) && h.Distance(m.Meal.X, m.Meal.Y) < 45) { intruder = h; break; }
        if (intruder != null) { m.Foe = intruder; return; }
        Settle(m, new Point(m.Meal.X, m.Meal.Y));
        return;
      }
      // waits at the edge of a fight for someone to fall
      var fighter = Nearest(Heroes, m, 700, h => !h.Inside && h.Foe is Monster && !NearBuilding(h.X, h.Y, 450));
      if (fighter == null) { Wander(m); return; }
      float a = Maths.Atan2(m.Y - fighter.Y, m.X - fighter.X);
      Settle(m, new Point(Map.ClampX(fighter.X + Maths.Cos(a) * 160, 40), Map.ClampY(fighter.Y + Maths.Sin(a) * 160, 40)));
    }

    /// <summary>A meal takes two seconds. It heals the crawler and gives it a level.</summary>
    bool Eats(Monster m, float dt)
    {
      if (m.Meal == null || m.Foe != null || m.Distance(m.Meal.X, m.Meal.Y) >= m.Radius + 10) { m.EatenFor = 0; return false; }
      if ((m.EatenFor += dt) < 2) return true;
      m.EatenFor = 0;
      if (Corpses.Remove(m.Meal))
      {
        m.Hp = Math.Min(m.MaxHp, m.Hp + m.MaxHp * .3f);
        MonsterXp(m, 30 * m.Level - m.Xp + .01f);
        Float(m.X, m.Y - m.Radius - 14, "Devours the dead", "#d9cfb4");
      }
      m.Meal = null;
      return true;
    }

    // ---------- the Oathless Rider ----------

    static float Hurt(Duel d, Unit by, float now) => by != null && d.HurtBy.TryGetValue(by, out var h) ? h.damage * Maths.Pow(.5f, (now - h.at) / 8) : 0;

    void RiderRemembers(Monster m, Unit attacker, float damage)
    {
      m.Duel = m.Duel ?? new Duel();
      m.Duel.HurtBy[attacker] = (Hurt(m.Duel, attacker, Time) + damage, Time);
    }

    /// <summary>Challenges the highest-level hero it sees, turns on whoever hurts it more, rides off when badly hurt, and comes back angrier.</summary>
    void RiderThinks(Monster m)
    {
      var d = m.Duel = m.Duel ?? new Duel();
      m.Band.X = m.X; m.Band.Y = m.Y;
      if (d.RecoverUntil > 0)
      {
        m.Foe = null;
        if (m.HpShare < .8f && Time < d.RecoverUntil)
        {
          Unit from = d.Mark ?? d.Nemesis ?? m.HitBy;
          if (from != null && !from.Dead) m.Goal = AwayFrom(m, from, 200);
          return;
        }
        d.RecoverUntil = 0;
        d.Anger++;
        Shout("It returns for the duel!");
      }
      if (m.HpShare < RiderRests && d.RecoverAgainAt <= Time)
      {
        d.RecoverUntil = Time + 20; d.RecoverAgainAt = Time + 45;
        m.Foe = null; m.HauntFor = 0;
        Shout("Rides off to recover...");
        return;
      }
      if (d.Mark != null && d.Mark.Dead)
      {
        d.Mark = null; m.Foe = null; m.HauntFor = 0;
        d.RestUntil = Time + 30;
        Shout("The duel is won.");
      }
      if (d.Mark != null && (d.Mark.Inside || m.Distance(d.Mark) > 850 || NearBuilding(d.Mark.X, d.Mark.Y, 200)))
      {
        d.Nemesis = d.Mark;
        d.Mark = null; m.Foe = null; m.HauntFor = 0;
        d.Anger++;
        Shout("It will find you...");
        Log(d.Nemesis.Kingdom, d.Nemesis.Name + " escaped the Oathless Rider. It will be back for them, angrier.");
      }
      if (d.Mark == null && d.RestUntil <= Time)
      {
        foreach (var h in Heroes)
        {
          if (h.Dead || h.Inside || h.Distance(m) > RiderSees || NearBuilding(h.X, h.Y, 350)) continue;
          if (d.Mark == null || Worth(h) > Worth(d.Mark)) d.Mark = h;
        }
        if (d.Mark != null)
        {
          Shout("I challenge you!");
          Log(d.Mark.Kingdom, "The Oathless Rider challenges " + d.Mark.Name + " the " + d.Mark.Class.Name + " to a duel!");
          Say(d.Mark, "A rider... it is coming for me!");
        }
      }
      Unit worst = null;
      float most = 1;
      foreach (var by in d.HurtBy.Keys)
      {
        float hurt = by.Dead || by.Inside || by.Distance(m) > 300 ? 0 : Hurt(d, by, Time);
        if (hurt > most) { most = hurt; worst = by; }
      }
      if (d.Mark != null)
      {
        Unit target = worst != null && worst != d.Mark && most > Math.Max(Hurt(d, d.Mark, Time) * 1.5f, m.MaxHp * .12f) ? worst : d.Mark;
        if (target != m.Foe && target != d.Mark) Shout("You first!");
        m.Foe = target;
        m.HauntFor = 2; // keeps after its prey without a leash
        return;
      }
      if (worst != null) { m.Foe = worst; return; }
      if (m.Foe != null && m.Distance(m.Foe) < 300) return;
      m.Foe = null;
      Wander(m);

      float Worth(Hero h) => h.Level + (h == d.Nemesis ? 100 : 0);
      void Shout(string text) => Float(m.X, m.Y - m.Radius - 18, text, "#ff9a7a");
    }

    /// <summary>Every 8 seconds it shoves other heroes out of its duel.</summary>
    void RiderShoves(Monster m, float dt)
    {
      var d = m.Duel;
      if (d == null || (d.ShoveIn -= dt) > 0 || m.Foe == null) return;
      var near = Heroes.FindAll(h => h != d.Mark && !h.Dead && !h.Inside && h.Distance(m) < m.Radius + 45);
      if (near.Count == 0) return;
      d.ShoveIn = 8;
      Burst(m.X, m.Y, m.Radius + 45, "#ff9a7a");
      Float(m.X, m.Y - m.Radius - 18, "Stand aside!", "#ff9a7a");
      foreach (var h in near)
      {
        if (!Hit(h, DamageOf(m) * .5f, m)) continue;
        if (!Unshaken(h)) Push(h, m.X, m.Y, 60);
        if (h.Foe == m) h.Foe = null;
      }
    }

    // ---------- Dirgehounds ----------

    void LeaveScents(float dt)
    {
      if ((scentIn -= dt) > 0) return;
      scentIn = 1;
      scents.RemoveAll(s => Time - s.At >= ScentLasts || s.Hero.Dead);
      foreach (var h in Heroes) if (!h.Dead && !h.Inside && !NearBuilding(h.X, h.Y, 300)) scents.Add(new Scent { X = h.X, Y = h.Y, At = Time, Hero = h });
    }

    bool Huntable(Hero h) => !h.Dead && !h.Inside && !NearBuilding(h.X, h.Y, 350);

    /// <summary>The pack follows a hero's scent and goes for that hero together. When half of it is dead the rest lose heart.</summary>
    void HoundThinks(Monster m)
    {
      var band = m.Band;
      var pack = Monsters.FindAll(o => !o.Dead && o.Band == band);
      if (!band.Scattered && band.Size > 1 && pack.Count * 2 <= band.Size)
      {
        band.Scattered = true;
        foreach (var o in pack) { o.Foe = null; o.Trailing = null; o.FleeFor = 6; Settle(o, AwayFrom(o, m.HitBy ?? m, 300)); }
        Float(m.X, m.Y - m.Radius - 14, "Scatters!", "#c8c8d8");
        return;
      }
      if (band.Scattered)
      {
        if (m.Foe != null && m.Distance(m.Foe) < 200) return;
        m.Foe = null;
        Wander(m);
        return;
      }
      var prey = pack.Find(o => o.Trailing != null)?.Trailing;
      if (prey != null && Huntable(prey) && prey.Distance(m) < SeesHounds && Fair(m, prey))
      {
        if (m.Foe == prey) return;
        PackOn(prey);
        return;
      }
      if (m.Foe is Building || m.Foe != null && NearBuilding(m.Foe.X, m.Foe.Y, 250)) m.Foe = null;
      if (m.Foe != null)
      {
        foreach (var o in pack) if (o.Foe == null && o.FleeFor <= 0) o.Foe = m.Foe;
        band.X = m.Foe.X; band.Y = m.Foe.Y;
        return;
      }
      var near = Nearest(Heroes, m, 160 * InTheDark(NightOf(m).Notice), h => Huntable(h) && Fair(m, h));
      if (near != null) { PackOn(near); return; }
      if (pack[0] != m) { Trail(m, pack[0], 20, 16); return; }

      if (m.Trailing != null && (m.Trailing.Dead || m.Trailing.Inside)) m.Trailing = null;
      if (m.Trailing == null)
      {
        for (int i = scents.Count - 1; i >= 0; i--) // the freshest first
        {
          var s = scents[i];
          if (s.Hero.Dead || s.Hero.Inside || m.Distance(s.X, s.Y) > 120) continue;
          m.Trailing = s.Hero;
          m.TrailFrom = s.At - 1;
          Float(m.X, m.Y - m.Radius - 14, "Picks up a scent", "#c8c8d8");
          break;
        }
      }
      if (m.Trailing != null)
      {
        foreach (var s in scents)
        {
          if (s.Hero != m.Trailing || s.At <= m.TrailFrom) continue;
          if (m.Distance(s.X, s.Y) < 20) { m.TrailFrom = s.At; continue; }
          m.Goal = new Point(s.X, s.Y);
          band.X = m.X; band.Y = m.Y;
          return;
        }
        if (m.Distance(m.Trailing) < 300 && Huntable(m.Trailing)) { m.Goal = new Point(m.Trailing.X, m.Trailing.Y); return; }
        m.Trailing = null;
      }
      Wander(m);

      void PackOn(Hero h)
      {
        foreach (var o in pack) if (o == m || o.FleeFor <= 0 && Fair(o, h)) o.Foe = h;
        band.X = h.X; band.Y = h.Y;
        Howl(m, h);
      }
    }

    /// <summary>Other wanderers within earshot join the hunt.</summary>
    void Howl(Monster m, Hero prey)
    {
      if (Time - m.Band.HowledAt < 20) return;
      m.Band.HowledAt = Time;
      int answered = 0;
      foreach (var o in Monsters)
      {
        if (o.Dead || o.Band == null || o.Band == m.Band || o.Foe != null || !MayFight(o) || o.Type.Behaviour == "colossus" || o.Type.Behaviour == "scav" || o.Distance(m) > 500) continue;
        o.Band.X = prey.X; o.Band.Y = prey.Y;
        o.Foe = prey;
        answered++;
      }
      Burst(m.X, m.Y, 60, "#c8c8d8");
      Float(m.X, m.Y - m.Radius - 18, "Howl!", "#c8c8d8");
      if (answered > 0) Log(prey.Kingdom, "A Dirgehound howls and " + answered + " other wandering monster" + (answered > 1 ? "s answer" : " answers") + " the call.");
    }
  }
}
