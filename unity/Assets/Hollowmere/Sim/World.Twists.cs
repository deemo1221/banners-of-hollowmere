using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // What subclasses do to their class ability, and the passives that have rules of their own. This part holds what they share and the moments they wait for.
  // World.Melee.cs, World.Casters.cs, World.Player.cs and World.FallenStar.cs hold what each class does. Skills are known by their names in GameData.
  public sealed partial class World
  {
    static bool Knows(Hero h, string skill)
    {
      if (h == null) return false;
      foreach (var s in h.Skills) if (s.Skill.Name == skill) return true;
      return false;
    }

    // ---------- timers ----------

    void SetTimer(Entity e, string what, float seconds) => (e.Timers ?? (e.Timers = new Dictionary<string, float>()))[what] = Time + seconds;
    bool Running(Entity e, string what) => e.Timers != null && e.Timers.TryGetValue(what, out float until) && until > Time;

    /// <summary>True once every so many seconds. The wait starts when it says yes.</summary>
    bool Ready(Entity e, string what, float every)
    {
      if (Running(e, what)) return false;
      SetTimer(e, what, every);
      return true;
    }

    /// <summary>Seconds until a Player's next show or a Fallen Star's next leap.</summary>
    public float SignatureReadyIn(Hero h)
    {
      float until = 0;
      h.Timers?.TryGetValue(h.Class.Key == "star" ? FallingStar : TwoActs, out until);
      return Math.Max(0, until - Time);
    }

    /// <summary>Brings every skill of a hero closer.</summary>
    static void RefreshSkills(Hero h, float seconds) { foreach (var s in h.Skills) s.Cooldown = Math.Max(0, s.Cooldown - seconds); }

    // ---------- who is around ----------

    /// <summary>Friendly heroes in reach, the hero itself included.</summary>
    List<Hero> Company(Hero h, float reach) => Heroes.FindAll(o => !o.Dead && !o.Inside && Friendly(o.Kingdom, h.Kingdom) && o.Distance(h) < reach);

    Hero MostHurt(Hero h, float reach, float below = 1)
    {
      Hero worst = null;
      foreach (var o in Company(h, reach)) if (o.HpShare < below) { below = o.HpShare; worst = o; }
      return worst;
    }

    /// <summary>A friendly hero in reach, or the hero itself, who knows a skill.</summary>
    Hero Knower(Hero h, string skill, float reach) => Heroes.Find(o => !o.Dead && !o.Inside && o.Distance(h) < reach && Friendly(o.Kingdom, h.Kingdom) && Knows(o, skill));

    static bool Heavy(Monster m) => m.Type.Behaviour == "colossus";
    static bool InBackRow(MonsterType t) => t.Heal > 0 || t.Range > 40;
    static bool Melee(Unit u) => u.Range <= 40 || Is(u as Hero, "Leviathan Spawn");

    // ---------- blows ----------

    /// <summary>Hits every foe around a spot and returns those it hurt.</summary>
    List<Entity> HitAround(Hero h, float x, float y, float radius, float damage, Entity except = null, bool? magic = null)
    {
      var struck = new List<Entity>();
      foreach (var o in FoesOf(h)) if (o != except && !o.Dead && o.Distance(x, y) <= radius + o.Radius && Hit(o, damage, h, side: true, magic: magic)) struck.Add(o);
      return struck;
    }

    /// <summary>Strikes up to this many other foes, those closest to a target first. Returns how many there were.</summary>
    int Lash(Hero h, Entity around, int most, float reach, float damage)
    {
      var others = FoesOf(h).FindAll(o => o != around && o is Unit && o.Distance(around) < reach + o.Radius);
      others.Sort((a, b) => { int near = a.Distance(around).CompareTo(b.Distance(around)); return near != 0 ? near : a.Id.CompareTo(b.Id); });
      int n = Math.Min(most, others.Count);
      for (int i = 0; i < n; i++) { Burst(others[i].X, others[i].Y, 14, HeroSkillColor); Link(around, others[i], "#c9e8ff"); Hit(others[i], damage, h, side: true); }
      return n;
    }

    /// <summary>Damage that no armor stops, credited to a hero.</summary>
    void Wound(Monster m, float damage, Hero h)
    {
      if (m.Dead || damage <= 0) return;
      NoteDamage(m, h, damage);
      m.Hp -= damage;
      m.Flash = .12f; m.CalmFor = 0; m.HitAt = Time;
      Float(m.X, m.Y - m.Radius - 8, MathF.Round(damage).ToString(), "#ffd0a0");
      if (m.Hp <= 0) Die(m, h);
    }

    /// <summary>Drags a monster to a hero's feet and makes it fight there.</summary>
    void Drag(Monster m, Hero to, float gap = 4)
    {
      Link(to, m, Is(to, "Wildshaper") ? "#c8a070" : "#7ac8b8");
      if (!Heavy(m))
      {
        float d = Math.Max(1, m.Distance(to)), keep = Math.Min(d, m.Radius + to.Radius + gap);
        m.X = to.X + (m.X - to.X) / d * keep; m.Y = to.Y + (m.Y - to.Y) / d * keep;
      }
      if (MayFight(m) && !Mad(m, Time)) m.Foe = to;
    }

    /// <summary>Moves a monster some way toward a spot, never past it.</summary>
    static void Pull(Monster m, float x, float y, float distance)
    {
      float d = m.Distance(x, y);
      if (Heavy(m) || d < 1) return;
      float share = Math.Min(1, distance / d);
      m.X += (x - m.X) * share; m.Y += (y - m.Y) * share;
    }

    void Provoke(Hero h, float radius) { foreach (var m in Monsters) if (!m.Dead && MayFight(m) && !Mad(m, Time) && m.Distance(h) < radius) m.Foe = h; }

    // ---------- shields ----------

    /// <summary>Gives a hero a shield that swallows damage, or adds to the one they have from the same skill and hero.</summary>
    void Shelter(Hero h, string from, float amount, float most, float seconds, Hero by)
    {
      if (amount <= 0) return;
      var ward = h.Wards.Find(w => w.From == from && w.By == by);
      if (ward == null) h.Wards.Add(ward = new Ward { From = from, By = by });
      ward.Left = Math.Min(most, ward.Left + amount);
      ward.Until = Math.Max(ward.Until, Time + seconds);
    }

    /// <summary>Lets the hero's shields take what they can and returns the rest.</summary>
    float Absorb(Hero h, float damage, Entity attacker)
    {
      List<Ward> broken = null;
      foreach (var w in h.Wards)
      {
        if (w.Until <= Time) continue;
        float taken = Math.Min(w.Left, damage);
        w.Left -= taken;
        damage -= taken;
        if (w.Left <= 0) (broken ?? (broken = new List<Ward>())).Add(w);
        if (damage <= 0) break;
      }
      if (broken == null) return damage;
      h.Wards.RemoveAll(broken.Contains);
      foreach (var w in broken) Shatter(h, w, attacker);
      return damage;
    }

    void Shatter(Hero h, Ward ward, Entity attacker)
    {
      Burst(h.X, h.Y, 24, "#d8d2c4");
      if (ward.From == Shell) ShellBreaks(h);
      else if (ward.From == WardRunes && attacker is Monster m && !m.Dead && !ward.By.Dead && Knows(ward.By, "Reflecting Rune")) AddHex(ward.By, m);
    }

    // ---------- ground ----------

    /// <summary>Broken ground, pools, circles and lights that heroes left behind.</summary>
    public readonly List<Patch> Patches = new List<Patch>();
    float groundIn, aurasIn;
    const float GroundEvery = .5f;

    Patch Leave(Hero by, PatchKind kind, float x, float y, float radius, float seconds)
    {
      var p = new Patch { By = by, Kind = kind, X = x, Y = y, Radius = radius, Until = Time + seconds };
      Patches.Add(p);
      return p;
    }

    bool Within(Entity e, PatchKind kind, Predicate<Patch> ok = null) => Patches.Exists(p => p.Kind == kind && p.Until > Time && e.Distance(p.X, p.Y) <= p.Radius && (ok == null || ok(p)));

    void UpdateGround()
    {
      Patches.RemoveAll(p => p.Until <= Time);
      if ((groundIn -= TickLength) > 0) return;
      groundIn = GroundEvery;
      foreach (var p in Patches.ToArray())
      {
        if ((p.Kind == PatchKind.HighPool || p.Kind == PatchKind.LowPool) && Knows(p.By, "Moonbeam"))
          foreach (var m in MonstersIn(p.X, p.Y, p.Radius)) if (!m.Turncoat) Affect(m, EffectKind.Rot, DamageOf(p.By) * .4f, 1, p.By);
        switch (p.Kind)
        {
          case PatchKind.BrokenGround: foreach (var m in MonstersIn(p.X, p.Y, p.Radius)) Affect(m, EffectKind.Chill, .3f, GroundEvery + .2f, p.By); break;
          case PatchKind.Crater: foreach (var m in MonstersIn(p.X, p.Y, p.Radius)) Affect(m, EffectKind.Rot, DamageOf(p.By) * .4f, 1, p.By); break;
          case PatchKind.LowPool: foreach (var m in MonstersIn(p.X, p.Y, p.Radius)) Affect(m, EffectKind.Chill, Math.Min(.6f, .3f * PoolsAt(p, m)), GroundEvery + .2f, p.By); break;
          case PatchKind.HighPool:
            foreach (var h in HeroesIn(p.By.Kingdom, p.X, p.Y, p.Radius))
            {
              // pools of one Moonwell only add up once it has learned to make them
              if (!Knows(p.By, "Ever-full Well") && Patches.Find(o => o.Kind == p.Kind && o.By == p.By && h.Distance(o.X, o.Y) < o.Radius + h.Radius) != p) continue;
              float amount = h.MaxHp * .03f * GroundEvery;
              NoteHealing(p.By, h, amount);
              h.Hp = Math.Min(h.MaxHp, h.Hp + amount);
            }
            break;
          case PatchKind.RuneCircle:
            foreach (var h in HeroesIn(p.By.Kingdom, p.X, p.Y, p.Radius)) foreach (var w in h.Wards) w.Until = Math.Max(w.Until, Time + GroundEvery + .2f);
            break;
        }
      }
    }

    int PoolsAt(Patch pool, Monster m) => Knows(pool.By, "Ever-full Well") ? Patches.FindAll(o => o.Kind == pool.Kind && o.By == pool.By && m.Distance(o.X, o.Y) < o.Radius + m.Radius).Count : 1;

    /// <summary>Once a second: what heroes do just by being near, and the plague's own spreading.</summary>
    void UpdateAuras()
    {
      if ((aurasIn -= TickLength) > 0) return;
      aurasIn = 1;
      const float hold = 1.2f;
      foreach (var h in Heroes)
      {
        if (h.Dead || h.Inside) continue;
        if (Knows(h, "Daybreak")) foreach (var m in MonstersIn(h.X, h.Y, 140)) m.DaylitUntil = Time + hold;
        if (Knows(h, "Trailblazer")) foreach (var o in Company(h, 150)) o.TrailUntil = Time + hold;
        if ((h.Form == BeastForm.Panther || h.Form == BeastForm.Bear) && Knows(h, "Savage Roar")) foreach (var m in MonstersIn(h.X, h.Y, 100)) if (!m.Turncoat) Affect(m, EffectKind.Wither, .12f, hold, h);
        if (h.Foe != null && Knows(h, "Hunt Together"))
          foreach (var o in FriendsOf(h)) if (o.Distance(h) < 180) { Affect(o, EffectKind.Fury, .1f, hold, h); Affect(o, EffectKind.Guard, .05f, hold, h); }
        if (Shining(h) && Knows(h, "Vesper"))
          foreach (var o in Company(h, 120))
          {
            NoteHealing(h, o, o.MaxHp * .01f);
            o.Hp = Math.Min(o.MaxHp, o.Hp + o.MaxHp * .01f);
            FreeFromSlows(o);
            o.FearFor = 0;
          }
        ShareFlesh(h);
      }
      SpreadPlague();
    }

    // ---------- moment to moment ----------

    void UpdateTwists(Hero h, float dt)
    {
      h.Wards.RemoveAll(w => w.Until <= Time);
      h.StillFor = h.Walked == h.WalkedThen ? h.StillFor + dt : 0;
      h.WalkedThen = h.Walked;
      ShedOldGrowths(h);
      if (h.Foe != null)
      {
        if (Time - h.FoughtAt > 8) FightBegins(h);
        h.FoughtAt = Time;
      }
      if (h.Class.Key == "pallid") { UpdatePlayer(h, dt); return; }
      if (h.Class.Key == "star") { UpdateStar(h); return; }
      switch (h.Subclass?.Name)
      {
        case "Bulwark": UpdateBulwark(h); break;
        case "Mountainheart": KeepShell(h); break;
        case "Leviathan Spawn": UpdateLeviathan(h); break;
        case "Assassin": UpdateAssassin(h); break;
        case "Shadowshot": UpdateShadowshot(h); break;
        case "Battle Friar": UpdateBattleFriar(h); break;
        case "Stormcaller": UpdateStormcaller(h); break;
        case "Runeward": UpdateRuneward(h); break;
        case "Thornwarden": UpdateThornwarden(h); break;
        case "Stormtide": case "Moonwell": WatchTheTide(h); break;
        case "Bonecaller": UpdateBonecaller(h); break;
      }
    }

    /// <summary>The first foe after eight quiet seconds.</summary>
    void FightBegins(Hero h)
    {
      h.FightFrom = Time;
      h.Bursts = 0;
      h.Bold = false;
      if (Is(h, "Mountainheart")) Shelter(h, Shell, h.MaxHp * .1f, h.MaxHp * .25f, 8, h);
    }

    /// <summary>For classes that move in their own way instead of walking up and striking. False when they fight like anyone else right now.</summary>
    bool OwnWay(Hero h, float dt) => h.Class.Key == "pallid" ? TakesStage(h, dt) : h.Class.Key == "star" && StarMoves(h, dt);

    /// <summary>How much faster a hero walks because of what is going on.</summary>
    float Stride(Hero h)
    {
      float pace = h.TrailUntil > Time && h.Foe == null ? 1.15f : 1;
      if (h.Form == BeastForm.Panther && h.Foe is Unit prey && prey.HpShare < .3f && Knows(h, "Scent of Blood")) pace *= 1.5f;
      return pace;
    }

    // ---------- a hero's own blows ----------

    /// <summary>What the twist does to the damage of a plain attack.</summary>
    float Aim(Hero h, Entity foe)
    {
      switch (h.Subclass?.Name)
      {
        case "Shadowshot": return h.Bow ? LongShot(h, foe) : 1;
        case "Deadeye": return DeadeyeAim(h, foe);
        case "Bonecaller": return BoneSpear(h, foe);
        case "Assassin": return !h.Bow && foe.HpShare < .35f && Knows(h, "Throat Slit") ? 2 : 1;
        case "Abyssal Maw": return foe.HpShare < .4f && Knows(h, "Devour") ? 1.5f : 1;
        default: return 1;
      }
    }

    /// <summary>The share of armor a plain attack ignores.</summary>
    float Pierce(Unit u) => u is Hero h && Shining(h) && Knows(h, "White Heat") ? .5f : 0;

    /// <summary>What a hero's plain attack does besides its damage, once it lands.</summary>
    void Follow(Hero h, Entity foe)
    {
      h.Streak = h.StreakOn == foe ? h.Streak + 1 : 1;
      var before = h.StreakOn;
      h.StreakOn = foe;
      if (h.Class.Key == "pallid") { if (Knows(h, "Prologue")) Affect(foe, EffectKind.Chill, .2f, 3, h); return; }
      switch (h.Subclass?.Name)
      {
        case "Blademaster": FlowingBlade(h, foe); break;
        case "Quakefist": if (++h.Attacks % 4 == 0) Slam(h); break;
        case "Leviathan Spawn": Sweep(h, foe); break;
        case "Mountainheart": Landslide(h, foe); break;
        case "Assassin": StrikeFromHiding(h, foe); break;
        case "Shadowshot": if (h.Bow) BoltLands(h, foe); break;
        case "Battle Friar": MaceLands(h, foe); break;
        case "Deadeye": TakeAim(h, foe, before); ArrowLands(h, foe); break;
        case "Thornwarden":
          if (foe is Monster prey) MarkPrey(h, prey);
          if (Knows(h, "Splinter Shot")) HitAround(h, foe.X, foe.Y, 45, Blow(h) * .25f, foe);
          break;
        case "Stormtide": if (Knows(h, "Hailstorm") && (!HighTide(h) || h.BothTidesUntil > Time)) Lash(h, foe, 2, 100, Blow(h) * .6f); break;
        case "Outer Herald": if (Knows(h, "Void Tendrils")) Lash(h, foe, 2, 100, Blow(h) * .3f); break;
        case "Meteor Knight": if (Shining(h)) StokeLanding(h, 1); break;
      }
    }

    /// <summary>Called for the hero who gets a kill, also for kills by its summons.</summary>
    void AfterKill(Hero h, Monster m)
    {
      switch (h.Subclass?.Name)
      {
        case "Assassin": GetAway(h); break;
        case "Abyssal Maw": if (Knows(h, "Devour")) Mend(h, h.MaxHp * .08f, h); break;
        case "Stormtide": if (Knows(h, "Storm Tide")) h.BothTidesUntil = Time + 3; break;
        case "Wildshaper": if (h.Form == BeastForm.Panther && Knows(h, "Scent of Blood")) Mend(h, h.MaxHp * .1f, h); break;
        case "Meteor Knight": FeedTheFire(h); break;
      }
    }

    /// <summary>What a monster's death sets off, whoever killed it.</summary>
    void Aftermath(Monster m, Corpse corpse, Entity source)
    {
      foreach (var h in Heroes.ToArray()) if (!h.Dead && !h.Inside && Is(h, "Abyssal Maw") && h.Distance(m) < 160) GiftOfTheDeep(h);
      PlagueJumps(m, corpse);
      if (m.Strongest(EffectKind.Mark, Time).Source is Hero warden && Knows(warden, "Living Thicket")) Overgrow(warden, m);
      if (source is Pet p && !p.Dead && !p.Owner.Dead) PetKilled(p);
      if (source is Monster mad && Mad(mad, Time) && mad.MadBy != null && !mad.MadBy.Dead && Knows(mad.MadBy, "Feeding Rift")) OpenRift(mad.MadBy, m);
    }

    // ---------- being hit ----------

    /// <summary>What is left of a blow after everything that softens it: twists, crusts, a loyal beast and shields.</summary>
    float Endure(Hero h, float damage, Entity source)
    {
      if (Is(h, "Bulwark")) damage *= 1 - Firmness(h) * h.Momentum;
      if (Knows(h, "Sunken Shield")) damage *= 1 - .1f * Math.Min(4, h.Mutations.Count + h.Growths.Count);
      if (Heroes.Exists(o => !o.Dead && !o.Inside && o.Distance(h) < 140 && Friendly(o.Kingdom, h.Kingdom) && Knows(o, "Thoughtwall") && Monsters.Exists(m => !m.Dead && m.Turncoat && m.MadBy == o))) damage *= .8f;
      if (Heroes.Exists(o => !o.Dead && !o.Inside && o.Distance(h) < 120 && Friendly(o.Kingdom, h.Kingdom) && Knows(o, "Cairn Guard") && HasShell(o))) damage *= .88f;
      if (Shining(h)) damage *= .6f;
      else if (Dark >= .5f && Knows(h, "Nightfall")) damage *= .8f;
      if (Heroes.Exists(o => !o.Dead && o.Distance(h) < 100 && Shining(o) && Friendly(o.Kingdom, h.Kingdom) && Knows(o, "Lantern"))) damage *= .9f;
      if (Within(h, PatchKind.NorthStar, p => Friendly(p.By.Kingdom, h.Kingdom))) damage *= .8f;
      if (h.Crusts > 0 && damage > h.MaxHp * .08f && Knows(h, "Barnacle Crust"))
      {
        if (h.Crusts-- == 3) SetTimer(h, "Barnacle Crust", 10);
        damage *= .4f;
        Float(h.X, h.Y - 34, "Crust!", "#7ac8b8");
      }
      if (Knows(h, "Bodyguard")) damage = BeastSteps(h, damage, source);
      return Absorb(h, damage, source);
    }

    /// <summary>What a hero does about a hit it survived, even one its shields swallowed.</summary>
    void React(Hero h, float damage, Entity source)
    {
      var m = source as Monster;
      if (Is(h, "Bulwark")) TakeItIn(h, source as Unit);
      if (m != null && !m.Dead && Shining(h) && Knows(h, "Still Burning")) Wound(m, damage * .2f, h);
      if (h.HpShare < .5f && Knows(h, DesperateGrowth)) GrowHusk(h);
      if (h.HpShare >= .3f) return;
      if (h.Growths.Count > 0) CastOff(h);
      if (Knows(h, "My Voice Is Dead")) FallSilent(h);
    }

    /// <summary>True when a killing blow does not kill after all.</summary>
    bool Spared(Hero h)
    {
      if (Knows(h, "Petrify") && Ready(h, "Petrify", 90)) { TurnToStone(h); return true; }
      if (Knows(h, "Last Star Standing") && Ready(h, "Last Star Standing", 180))
      {
        h.Hp = 1;
        h.DeathlessUntil = Time + 6;
        Blaze(h, 6);
        Float(h.X, h.Y - 34, "Last Star Standing", "#fff0b0");
        return true;
      }
      return SavedBySong(h);
    }

    /// <summary>Not slowed, stunned or pushed by anything.</summary>
    bool Unshaken(Hero h) => Knows(h, "Unmoved") && HasShell(h) || Hears(h, "Strange Moons");

    /// <summary>Not frightened by anything.</summary>
    bool Steady(Hero h) => h.Show != null || Shining(h) || Hears(h) || Within(h, PatchKind.NorthStar, p => Friendly(p.By.Kingdom, h.Kingdom)) || Knower(h, "Calm Mind", 140) != null;

    /// <summary>False if an affliction can't take hold of this hero. Linked minds halve a slow and give the other half to whoever sent it.</summary>
    bool Touches(Hero h, EffectKind kind, float value, ref float seconds, Entity source)
    {
      if (h.StoneUntil > Time) return false;
      if (kind != EffectKind.Chill) return true;
      if (h.TrailUntil > Time || Unshaken(h)) return false;
      if (Knower(h, "Mind Link", 140) == null) return true;
      seconds /= 2;
      Affect(source as Monster, kind, value, seconds);
      return true;
    }

    /// <summary>The same for stuns.</summary>
    bool Staggers(Hero h, ref float seconds, Entity source)
    {
      if (h.StoneUntil > Time || h.Flight != null || Unshaken(h)) return false;
      if (Knower(h, "Mind Link", 140) == null) return true;
      seconds /= 2;
      Stun(source as Monster, seconds);
      return true;
    }

    /// <summary>Monsters don't see it, so they don't pick it as a target.</summary>
    bool Unseen(Hero h) => h.HiddenUntil > Time || h.StoneUntil > Time || h.Flight != null || !h.Bold && Knows(h, "Innocent Opening");

    /// <summary>Every monster forgets about this hero and won't turn on it again for a moment.</summary>
    void LoseTrackOf(Hero h, float seconds)
    {
      foreach (var m in Monsters) if (m.Foe == h) { m.Foe = null; m.Ignoring = h; m.IgnoreUntil = Time + seconds; }
    }

    // ---------- healing ----------

    /// <summary>A Moonwell with Full Moon heals for free at high tide.</summary>
    bool HealsFree(Hero h) => Knows(h, "Full Moon") && HighTide(h);

    /// <summary>A hero's regular heal for one friend.</summary>
    float HealFor(Hero healer, Hero o)
    {
      float more = o.HpShare < .5f && Knows(healer, "Sunrise") ? 1.5f : HealsFree(healer) ? 1.4f : 1;
      return MathF.Round(HealOf(healer) * more);
    }

    /// <summary>What else a hero's healing does. Called before the health goes up.</summary>
    void Soothe(Hero healer, Hero o, float amount)
    {
      if (Is(healer, "Dawnkeeper"))
      {
        Shelter(o, "Overflowing Light", o.Hp + amount - o.MaxHp, o.MaxHp * .1f, 6, healer);
        if (Knows(healer, "Purifying Light"))
        {
          int worst = o.Effects.FindIndex(e => e.Kind <= EffectKind.Chill && e.Until > Time);
          if (worst >= 0) { var kind = o.Effects[worst].Kind; o.Effects.RemoveAll(e => e.Kind == kind); }
        }
      }
      if (o.HpShare < .3f && Knows(healer, "Slack Water")) Affect(o, EffectKind.Guard, .25f, 3, healer);
    }

    static void FreeFromSlows(Hero h) => h.Effects.RemoveAll(e => e.Kind == EffectKind.Chill);

    // ---------- bounties ----------

    static float Tempting(Hero h, Bounty b) => b.Target is Monster && Knows(h, "Bounty Hunter") ? 1.5f : 1;

    /// <summary>What a class thinks of a bounty beyond gold and danger. Sharing is how many others are after it.</summary>
    static float ClassLikes(Hero h, Bounty b, float sharing)
    {
      if (h.Class.Key == "pallid") return !(b.Target is Lair) ? 0 : sharing >= 2 ? .5f : -.3f;
      if (h.Class.Key == "star") return b.Target is Monster m && InBackRow(m.Type) || b.Target is Lair l && IsVillage(l) ? .4f : 0;
      return 0;
    }

    // ---------- skills with rules of their own ----------

    /// <summary>Uses the skill if this is the moment for it. False if it is not.</summary>
    bool TrySpecial(Hero h, string skill, string color)
    {
      switch (skill)
      {
        case "Communion of Flesh": return Communion(h);
        case "Cue": return Cue(h);
        case "Prompter": return Prompt(h);
        case "Trapdoor": return DropOutOfSight(h);
        case "Camilla's Answer": return CamillasAnswer(h);
        case "Last Verse": return LastVerse(h);
        case "Prop Dagger": return ThrowDagger(h);
        case "Bring Down the Curtain": return DropCurtain(h, color);
        case "Star Shard": return ThrowShard(h);
        case "Burn Bright": return BurnBright(h);
        case "Shock Wave": return ShockWave(h, color);
        case "Supernova": return Supernova(h);
        case "Evening Bell": return RingBell(h, color);
        case "North Star": return PlantStar(h);
        default: throw new InvalidOperationException("Nobody has written what the skill " + skill + " does.");
      }
    }

    /// <summary>Saves keep a hero's numbers as they were. This brings them up to this version's.</summary>
    internal void AfterLoading()
    {
      foreach (var h in Heroes) { Refresh(h); h.Hp = Math.Min(h.Hp, h.MaxHp); }
      foreach (var m in Monsters) if (m.Mana < 0) { Refresh(m); m.Hp = Math.Min(m.Hp, m.MaxHp); } // from before monsters had mana
    }
  }
}
