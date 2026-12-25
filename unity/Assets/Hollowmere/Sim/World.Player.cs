using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The Player, who performs The King in Yellow in the middle of a battle. Its key in GameData is still "pallid", after the class it took over from.
  public sealed partial class World
  {
    const string TwoActs = "The Two Acts", Voice = "Cassilda's Voice";
    const float StageReach = 110, SeenFor = 20;
    static readonly string[] ActOneLines = { "Along the shore the cloud waves break...", "Strange is the night where black stars rise.", "Ladies and gentlemen, please be seated." };
    static readonly string[] ActTwoLines = { "Have you seen the Yellow Sign?", "No mask! No mask!", "And now, the second act." };

    static float SongReach(Hero h) => Knows(h, "Cloud Waves") ? 200 : StageReach;

    /// <summary>Whether a Cassilda's Voice is singing within earshot, if named only one with that skill.</summary>
    bool Hears(Hero h, string skill = null) => Heroes.Exists(o => o.Show != null && Is(o, Voice) && !o.Dead && Friendly(o.Kingdom, h.Kingdom) && o.Distance(h) < SongReach(o) && (skill == null || Knows(o, skill)));

    void UpdatePlayer(Hero h, float dt) { if (h.SongUntil > Time) Sing(h, dt); }

    void Sing(Hero h, float dt)
    {
      float reach = SongReach(h);
      foreach (var o in Company(h, reach))
      {
        float amount = o.MaxHp * .02f * dt;
        NoteHealing(h, o, amount);
        o.Hp = Math.Min(o.MaxHp, o.Hp + amount);
      }
      if (reach > StageReach) foreach (var b in Buildings) if (b.Kingdom == h.Kingdom && b.Standing && b.Distance(h) < reach + b.Radius) b.Hp = Math.Min(b.MaxHp, b.Hp + b.MaxHp * .01f * dt);
    }

    // ---------- the show ----------

    /// <summary>Monsters that could watch: not in another audience, and not one that saw a play lately.</summary>
    bool MayWatch(Monster m) => !m.Dead && !m.Turncoat && m.Seat == null && !Running(m, TwoActs);

    /// <summary>It waits behind the others for a crowd, then walks in and starts. The longer the fight lasts, the smaller a crowd will do.</summary>
    bool TakesStage(Hero h, float dt)
    {
      if (Running(h, TwoActs) || !(h.Foe is Monster foe) || foe.Turncoat) return false;
      float since = h.FightFrom;
      if (h.Timers != null && h.Timers.TryGetValue(TwoActs, out float ready)) since = Math.Max(since, ready);
      float waited = Time - since;
      int crowd = Monsters.FindAll(m => MayWatch(m) && m.Distance(foe) < StageReach).Count, friends = Heroes.FindAll(o => o != h && !o.Dead && !o.Inside && o.Foe != null && Friendly(o.Kingdom, h.Kingdom) && o.Distance(foe) < 220).Count;
      int need = waited < 4 ? 3 : waited < 8 ? 2 : 1;
      if (crowd < need || friends < (waited < 4 ? 2 : 1)) return false;
      int near = Monsters.FindAll(m => MayWatch(m) && m.Distance(h) < StageReach - 10).Count;
      if (near >= need && (near >= Math.Min(crowd, SeatsFor(h)) || h.Distance(foe) < 50)) Begin(h);
      else Step(h, foe.X, foe.Y, h.Speed, dt);
      return true;
    }

    static int SeatsFor(Hero h) => (Is(h, "Tragedian") ? 4 : 6) + (Knows(h, "Standing Room") ? 2 : 0);

    void Begin(Hero h)
    {
      bool tragic = Is(h, "Tragedian"), sings = Is(h, Voice);
      float lasts = tragic ? 4 : 5;
      int seats = SeatsFor(h);
      var guests = Monsters.FindAll(m => !m.Dead && !m.Turncoat && m.Seat == null && m.CuedBy == h && m.Distance(h) < 200);
      var crowd = Monsters.FindAll(m => MayWatch(m) && m.CuedBy != h && m.Distance(h) < StageReach + m.Radius);
      crowd.Sort((a, b) => { int near = a.Distance(h).CompareTo(b.Distance(h)); return near != 0 ? near : a.Id.CompareTo(b.Id); });
      for (int i = 0; i < crowd.Count && guests.Count < seats; i++) guests.Add(crowd[i]);
      if (guests.Count == 0) return;
      SetTimer(h, TwoActs, 16);
      h.Bold = true;
      h.Show = new Show { EndsAt = Time + lasts };
      bool foreshadows = Knows(h, "Foreshadowing"), dark = Knows(h, "Black Stars");
      foreach (var m in guests)
      {
        m.CuedBy = null;
        m.Seat = new Seat { Monster = m, By = h };
        h.Show.Seats.Add(m.Seat);
        SetTimer(m, TwoActs, lasts + SeenFor);
        Affect(m, EffectKind.Rapt, m.Type.Leader ? .5f : 1, lasts, h);
        if (dark) Affect(m, EffectKind.Blind, Dark >= .5f ? .4f : .25f, lasts, h);
        if (foreshadows && m.Blows != null) foreach (var b in m.Blows) if (Time - b.At <= 3) m.Seat.Damage += b.Damage;
      }
      if (sings) h.SongUntil = h.Show.EndsAt + (Knows(h, "The Hyades Shall Sing") ? 4 : 0);
      Burst(h.X, h.Y, StageReach, "#e8c84a");
      Sound("cast", h.X, h.Y);
      Float(h.X, h.Y - 34, sings ? "Song of Carcosa" : "Act I", "#ffe28a");
      Say(h, Rng.Pick(ActOneLines));
    }

    /// <summary>It neither moves nor strikes while it performs, and never breaks off by itself.</summary>
    void Perform(Hero h) { if (Time >= h.Show.EndsAt) ActTwo(h); }

    /// <summary>Clears the seats without a second act.</summary>
    void EndShow(Hero h)
    {
      foreach (var s in h.Show.Seats) { s.Monster.Seat = null; s.Monster.Effects.RemoveAll(e => e.Kind == EffectKind.Rapt && e.Source == h); }
      h.Show = null;
      if (h.SongUntil > Time && !Knows(h, "The Hyades Shall Sing")) h.SongUntil = 0;
    }

    /// <summary>Counts what heroes do to a monster in an audience, and before a show if someone nearby foreshadows it.</summary>
    void Tell(Monster m, Entity source, float damage)
    {
      var hero = source as Hero ?? (source as Pet)?.Owner;
      if (hero == null || damage <= 0) return;
      damage = Math.Min(damage, Math.Max(0, m.Hp));
      if (m.Seat == null)
      {
        if (!Heroes.Exists(o => !o.Dead && o.Distance(m) < 300 && Knows(o, "Foreshadowing"))) return;
        if (m.Blows == null) m.Blows = new List<Blow>();
        m.Blows.RemoveAll(b => Time - b.At > 3);
        m.Blows.Add(new Blow { At = Time, Damage = damage });
        return;
      }
      m.Seat.Damage += damage;
      if (!hero.Dead && Knows(m.Seat.By, "Lost Carcosa") && Friendly(hero.Kingdom, m.Seat.By.Kingdom))
      {
        NoteHealing(m.Seat.By, hero, damage * .1f);
        hero.Hp = Math.Min(hero.MaxHp, hero.Hp + damage * .1f);
      }
    }

    /// <summary>Everything heroes did to the audience happens to it again, at once.</summary>
    void ActTwo(Hero h)
    {
      var seats = h.Show.Seats.FindAll(s => !s.Monster.Dead);
      EndShow(h);
      Burst(h.X, h.Y, StageReach, "#ffe28a");
      Sound("boom", h.X, h.Y);
      Float(h.X, h.Y - 34, "Act II", "#ffe28a");
      Say(h, Rng.Pick(ActTwoLines));
      float share = Is(h, "Tragedian") ? .6f : .35f;
      Seat lead = null;
      if (Knows(h, "Tragic Flaw")) foreach (var s in seats) if (lead == null || s.Monster.Threat > lead.Monster.Threat) lead = s;
      bool chorus = Knows(h, "Chorus");
      int fallen = 0;
      var dealt = new List<float>();
      foreach (var s in seats)
      {
        float damage = s.Damage * (s == lead ? .9f : share);
        dealt.Add(damage);
        Wound(s.Monster, damage, h);
        if (s.Monster.Dead) fallen++;
        if (chorus) foreach (var o in MonstersIn(s.Monster.X, s.Monster.Y, 50)) if (!o.Turncoat && !seats.Exists(x => x.Monster == o)) Wound(o, damage * .25f, h);
      }
      if (fallen >= 2 && Knows(h, "The Unwritten Act"))
      {
        Float(h.X, h.Y - 46, "The Unwritten Act", HeroSkillColor);
        for (int i = 0; i < seats.Count; i++) Wound(seats[i].Monster, dealt[i] * .5f, h);
      }
      bool bleeds = Knows(h, "Stage Blood"), terrifies = Knows(h, "The King Takes the Stage");
      foreach (var s in seats)
      {
        if (s.Monster.Dead) continue;
        if (bleeds) Affect(s.Monster, EffectKind.Rot, DamageOf(h) * .4f, 4, h);
        if (terrifies && !s.Monster.Type.Leader) Frighten(s.Monster, 3);
      }
      if (fallen > 0 && Knows(h, "Curtain Call")) SetTimer(h, TwoActs, Math.Max(3, h.Timers[TwoActs] - Time - 2 * fallen));
    }

    // ---------- what the song does for heroes ----------

    /// <summary>The song keeps the first hero who would die alive until the act ends.</summary>
    bool SavedBySong(Hero h)
    {
      var singer = Heroes.Find(o => o.Show != null && !o.Dead && (o.Show.Saved == null || o.Show.Saved == h) && Is(o, Voice) && Friendly(o.Kingdom, h.Kingdom) && o.Distance(h) < SongReach(o) && Knows(o, "Unsung"));
      if (singer == null) return false;
      if (singer.Show.Saved == null) Float(h.X, h.Y - 34, "Unsung", HeroSkillColor);
      singer.Show.Saved = h;
      h.Hp = 1;
      return true;
    }

    /// <summary>"Song of my soul, my voice is dead."</summary>
    void FallSilent(Hero h)
    {
      if (!Ready(h, "My Voice Is Dead", 30)) return;
      h.SongUntil = 0;
      if (h.Show != null) EndShow(h);
      Burst(h.X, h.Y, 120, "#d8c8f0");
      Float(h.X, h.Y - 34, "My Voice Is Dead", HeroSkillColor);
      foreach (var m in MonstersIn(h.X, h.Y, 120)) if (Hit(m, DamageOf(h) * 1.5f, h, side: true)) Affect(m, EffectKind.Chill, .5f, 4, h);
    }

    // ---------- between performances ----------

    bool Cue(Hero h)
    {
      if (h.Foe == null) return false;
      var guest = Nearest(Monsters, h, 180, m => m.Distance(h) > StageReach && MayWatch(m) && !Heavy(m) && h.Kingdom.Seen(m.X, m.Y));
      if (guest == null) return false;
      Pull(guest, h.X, h.Y, guest.Distance(h) - 70);
      guest.CuedBy = h;
      Puff(guest.X, guest.Y);
      return true;
    }

    bool Prompt(Hero h)
    {
      var actor = Nearest(Heroes, h, 200, o => !o.Inside && o.Foe != null && Friendly(o.Kingdom, h.Kingdom) && o.Skills.Exists(s => s.Skill.Ability != null && s.Cooldown > 1));
      if (actor == null) return false;
      RefreshSkills(actor, 3);
      Burst(actor.X, actor.Y, 20, "#ffe28a");
      return true;
    }

    bool DropOutOfSight(Hero h)
    {
      var close = Nearest(Monsters, h, 45, m => !m.Turncoat);
      if (close == null) return false;
      Puff(h.X, h.Y);
      Push(h, close.X, close.Y, 110);
      h.HiddenUntil = Time + 1;
      LoseTrackOf(h, 1.5f);
      Puff(h.X, h.Y);
      return true;
    }

    bool CamillasAnswer(Hero h)
    {
      var hurt = MostHurt(h, 160, .7f);
      if (hurt == null) return false;
      Mend(hurt, hurt.MaxHp * .15f, h);
      FreeFromSlows(hurt);
      return true;
    }

    bool LastVerse(Hero h)
    {
      var heard = Company(h, 160);
      if (heard.FindAll(o => o.HpShare < .4f).Count < 2) return false;
      Burst(h.X, h.Y, 160, "#ffe28a");
      foreach (var o in heard) Mend(o, o.MaxHp * .25f, h);
      return true;
    }

    bool ThrowDagger(Hero h)
    {
      if (!InReach(h, h.Foe, 20)) return false;
      h.LastAttack = Time;
      h.Bold = true;
      Burst(h.Foe.X, h.Foe.Y, 16, "#ffe28a");
      Hit(h.Foe, DamageOf(h) * (Running(h.Foe, TwoActs) ? 3 : 2), h);
      return true;
    }

    bool DropCurtain(Hero h, string color)
    {
      if (!InReach(h, h.Foe, 40)) return false;
      h.LastAttack = Time;
      h.Bold = true;
      Burst(h.Foe.X, h.Foe.Y, 90, color);
      Sound("boom", h.Foe.X, h.Foe.Y);
      foreach (var o in HitAround(h, h.Foe.X, h.Foe.Y, 90, DamageOf(h) * 2.2f)) if (o is Monster m) m.CuedBy = h;
      return true;
    }
  }
}
