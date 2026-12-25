using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // What only one class can do: its signature, and the beasts and skeletons some of them call.
  public sealed partial class World
  {
    public readonly List<Pet> Pets = new List<Pet>();
    public readonly List<Corpse> Corpses = new List<Corpse>();
    public const float CorpseLasts = 30;
    /// <summary>Lasting mutations one Deepcaller may keep on its allies.</summary>
    const int MutationsGiven = 2;

    static bool Is(Hero h, string subclass) => h?.Subclass != null && h.Subclass.Name == subclass;

    // ---------- moment to moment ----------

    void UpdateSignature(Hero h, float dt)
    {
      switch (h.Class.Key)
      {
        case "thief": ChooseWeapon(h, dt); break;
        case "grove": CallBeasts(h, dt); ChangeShape(h, dt); break;
        case "grave": RaiseDead(h, dt); break;
        case "tide": AnnounceTide(h); break;
        case "sword":
          h.CalmFor = h.Foe != null ? 0 : h.CalmFor + dt;
          if (!Knows(h, "Unfinished Business")) { if (h.CalmFor > 8) h.Momentum = 0; }
          else if (h.CalmFor > 4) { h.CalmFor -= 4; h.Momentum = Math.Max(0, h.Momentum - 1); }
          break;
      }
      if ((h.SignatureIn -= dt) > 0) return;
      h.SignatureIn = 1;
      switch (h.Class.Key)
      {
        case "path":
          if (h.Foe is Monster prey && !prey.Dead) MarkPrey(h, prey);
          break;
        case "friar":
          Shine(h);
          break;
        case "deep": GrowMutation(h); break;
      }
    }

    static bool Undead(Monster m) => m.Type.Family == "bone" || m.Type.Family == "wraith";

    /// <summary>Tidecallers swing between high and low tide every 10 seconds, each at its own time.</summary>
    public bool HighTide(Hero h) => (int)((Time + h.Id * 3) / 10) % 2 == 0;

    /// <summary>Tells the screen when the tide turns in a fight.</summary>
    void AnnounceTide(Hero h)
    {
      if (h.Foe == null || (int)((Time + h.Id * 3) / 10) == (int)((Time - TickLength + h.Id * 3) / 10)) return;
      Float(h.X, h.Y - 30, HighTide(h) ? "High tide" : "Low tide", "#9fdcff");
    }

    /// <summary>Called whenever a hero's hit lands on a monster.</summary>
    void SignatureHit(Hero h, Monster m, float damage, bool side)
    {
      switch (h.Class.Key)
      {
        case "hex":
          if (!side || h.Subclass == null) AddHex(h, m);
          break;
        case "tide":
          bool both = h.BothTidesUntil > Time;
          if (both || !HighTide(h)) { Affect(m, EffectKind.Chill, Math.Min(.5f, .3f * (1 + h.Perks.Tide)), 2.5f, h); DrowningGrip(h, m); }
          if (!both && !HighTide(h)) break;
          float heal = damage * .25f * (1 + h.Perks.Tide) + h.Perks.TideHeal;
          foreach (var o in Heroes) if (!o.Dead && !o.Inside && o.Kingdom == h.Kingdom && o.Distance(h) < 80) o.Hp = Math.Min(o.MaxHp, o.Hp + heal);
          break;
        case "void":
          if (Rng.Chance(.12f + h.Perks.Madness)) { if (Is(h, "Mindwarden")) Turn(h, m); else Madden(m, 4, h); }
          break;
        case "grave":
          bool plague = Is(h, "Plaguebringer");
          float power = AfflictionPower(h), weaker = Math.Min(.6f, .2f * power);
          Affect(m, EffectKind.Rot, damage * (plague ? .4f : .25f) * power, plague ? 6 : 4, h);
          if (!side && Knows(h, "Pestilence"))
            foreach (var o in MonstersIn(m.X, m.Y, 60))
            {
              if (o.Turncoat) continue;
              if (o != m) Affect(o, EffectKind.Rot, damage * .24f * power, 6, h);
              Affect(o, EffectKind.Chill, .2f, 4, h);
            }
          if (Rng.Chance(plague ? .5f : .25f)) Affect(m, EffectKind.Wither, weaker, 4, h);
          if (plague && Rng.Chance(.35f)) Affect(m, EffectKind.Frailty, weaker, 4, h);
          if (plague && Rng.Chance(.35f)) Affect(m, EffectKind.Chill, Math.Min(.6f, .25f * power), 4, h);
          break;
      }
    }

    void SignatureKill(Hero h, Monster m)
    {
      if (h.Class.Key == "sword")
      {
        if (Knows(h, "Perfect Cut") && h.Momentum >= FullMomentum(h) && Ready(h, "Perfect Cut", 8)) RefreshSkills(h, 1e9f);
        GainMomentum(h);
      }
      else if (h.Class.Key == "thief")
      {
        float loot = MathF.Round(Rng.Range(2, 6));
        Earn(h, loot, "Thief's loot");
        Float(h.X, h.Y - 34, "+" + loot + " loot", "#ffe28a");
      }
      AfterKill(h, m);
    }

    static bool Mad(Monster m, float now) => m.MadUntil > now;

    /// <summary>A mad monster turns on its own kind. Leaders resist half the time.</summary>
    void Madden(Monster m, float seconds, Hero by = null)
    {
      bool broken = Knows(by, "Broken Loyalty");
      if (m.Dead || m.Turncoat || m.Type.Leader && !broken && Rng.Chance(.5f)) return;
      m.MadUntil = Math.Max(m.MadUntil, Time + seconds);
      m.MadBy = by;
      m.Foe = null;
      m.ThinkIn = 0;
      if (Knows(by, "Unmaking")) Affect(m, EffectKind.Frailty, .4f, seconds, by);
      Float(m.X, m.Y - m.Radius - 10, "Mad!", "#ff5aff");
      if (broken && m.Type.Leader && Ready(by, "Broken Loyalty", 20))
        foreach (var o in Monsters) if (o != m && !o.Type.Leader && o.Type.Family == m.Type.Family && o.Distance(m) < 120) Madden(o, 2, by);
    }

    /// <summary>Below this share of its health a Stonewarden no longer takes damage for others.</summary>
    const float WardenGuards = .3f;

    /// <summary>A Stonewarden close by takes part of the damage meant for another hero, unless badly hurt already. Returns what is left.</summary>
    float Guarded(Hero h, float damage, Entity source)
    {
      if (h.Class.Key == "stone") return damage;
      var warden = Heroes.Find(o => o != h && o.Class.Key == "stone" && !o.Dead && !o.Inside && o.Kingdom == h.Kingdom && o.HpShare >= WardenGuards && o.Distance(h) < 90);
      if (warden == null) return damage;
      float share = damage * Math.Min(.6f, .25f + warden.Perks.Guard);
      float taken = share * (1 - warden.Feels(EffectKind.Shield, Time));
      taken = TakeForOthers(warden, taken, source);
      NoteDamage(warden, source, taken);
      warden.Hp -= taken;
      warden.Flash = .12f;
      if (warden.Hp <= 0) Die(warden, source);
      return damage - share;
    }

    // ---------- thieves ----------

    /// <summary>A Thief knifes what is close and shoots the rest. An Assassin keeps to the knife and a Shadowshot to the crossbow.</summary>
    void ChooseWeapon(Hero h, float dt)
    {
      h.WeaponSwapIn -= dt;
      var foe = h.Foe;
      if (foe == null || foe.Dead) return;
      float gap = h.Distance(foe) - foe.Radius - h.Radius;
      bool bow = Is(h, "Assassin") ? gap > 230 || h.HpShare < .35f && !h.Ambush : gap >= (Is(h, "Shadowshot") ? 14 : 60);
      if (bow != h.Bow && h.WeaponSwapIn <= 0) { h.Bow = bow; h.WeaponSwapIn = .8f; Refresh(h); }
      if (h.Bow && Is(h, "Shadowshot") && foe is Monster m && m.Foe == h && gap < 45)
      {
        float d = Math.Max(1, h.Distance(m));
        Step(h, h.X + (h.X - m.X) / d * 30, h.Y + (h.Y - m.Y) / d * 30, h.Speed * .9f, dt);
      }
    }

    /// <summary>How much harder a Thief hits with the weapon in hand. The knife is deadliest on a monster busy with someone else.</summary>
    float ThiefDamage(Hero h, Entity foe)
    {
      if (h.Bow) return h.Subclass?.BowAttack ?? 1;
      float knife = h.Subclass?.KnifeAttack ?? 1;
      if (!(foe is Monster m) || m.Foe == h && !h.Ambush) return knife;
      h.BackstabAt = Time;
      Float(m.X, m.Y - m.Radius - 12, "Backstab!", "#e8e0ff");
      return knife * (1.6f + h.Perks.Backstab);
    }

    // ---------- mutations ----------

    static int MutationLimit(Hero h) => h.Class.Key != "deep" ? 2 : Is(h, "Leviathan Spawn") ? 4 : 3;

    bool CanMutate(Hero giver, Hero h)
    {
      if (h.Mutations.Count >= MutationLimit(h)) return false;
      if (h == giver) return true;
      int given = 0;
      foreach (var o in Heroes) if (!o.Dead && o != giver) given += o.MutatedBy.FindAll(by => by == giver).Count;
      return given < (Is(giver, "Abyssal Maw") ? 4 : MutationsGiven);
    }

    /// <summary>Every so often a Deepcaller changes itself or an ally nearby, whoever has changed least. It lasts for good.</summary>
    void GrowMutation(Hero h)
    {
      if (h.MutateIn < 0) h.MutateIn = Rng.Range(15, 25);
      if ((h.MutateIn -= 1) > 0) return;
      var able = Heroes.FindAll(o => !o.Dead && !o.Inside && o.Kingdom == h.Kingdom && (o == h || o.Distance(h) < 160) && CanMutate(h, o));
      if (able.Count == 0) { h.MutateIn = 10; return; }
      int fewest = int.MaxValue;
      foreach (var o in able) fewest = Math.Min(fewest, o.Mutations.Count);
      Mutate(h, Rng.Pick(able.FindAll(o => o.Mutations.Count == fewest)));
      h.MutateIn = 40;
    }

    /// <summary>For good or for a while.</summary>
    static bool Has(Hero h, Mutation m) => h.Mutations.Contains(m) || h.Growths.Exists(g => g.Mutation == m);

    void Mutate(Hero giver, Hero h)
    {
      var fresh = new List<Mutation>();
      foreach (var m in GameData.Mutations.Values) if (!Has(h, m)) fresh.Add(m);
      var gift = h == giver ? Rng.Pick(fresh) : PickGift(giver, h, fresh);
      h.Mutations.Add(gift);
      if (h != giver) h.MutatedBy.Add(giver);
      AddSkill(h, h != giver && Is(giver, "Abyssal Maw") ? gift.Strong : gift.Skill);
      float share = h.HpShare;
      Refresh(h);
      h.Hp = Math.Min(h.MaxHp, h.MaxHp * (share + .1f));
      if (h != giver) SharedFlesh(giver, h);
      Burst(h.X, h.Y, 24, "#7ac8b8");
      if (h != giver) Link(giver, h, "#7ac8b8");
      Float(h.X, h.Y - 36, "Mutation: " + gift.Name, "#7ac8b8");
      Say(h, gift.Says);
      Log(h.Kingdom, giver.Name + (h == giver ? " mutates: " : " mutates " + h.Name + ": ") + gift.Name + ".");
    }

    // ---------- beasts and skeletons ----------

    int PetsOf(Hero h, string kind = null)
    {
      int n = 0;
      foreach (var p in Pets) if (!p.Dead && p.Owner == h && (kind == null ? p.Until <= 0 : p.Type.Key == kind)) n++;
      return n;
    }

    public static int PetLimit(Hero h) => h.Class.Key == "grave" ? (int)Math.Min(9, 1 + h.Level / 4 + h.Perks.Summons + (Is(h, "Bonecaller") ? 2 : 0))
      : h.Class.Key == "grove" ? (int)Math.Min(7, 1 + h.Level / 10 + h.Perks.Summons + (Is(h, "Packcaller") ? 2 : 0)) : 0;

    Pet AddPet(Hero h, string kind, float x, float y)
    {
      var p = new Pet { Id = nextId++, Kingdom = h.Kingdom, Owner = h, X = x, Y = y, Cooldown = .5f };
      Shape(p, kind);
      Pets.Add(p);
      Puff(x, y);
      Sound("cast", x, y);
      return p;
    }

    /// <summary>Makes a summon one of this kind, unhurt.</summary>
    void Shape(Pet p, string kind)
    {
      var t = p.Type = GameData.Pets[kind];
      p.Radius = t.Radius; p.Range = t.Range; p.AttackEvery = t.Cooldown; p.Speed = t.Speed;
      p.Attack = (t.Attack + t.AttackPerLevel * p.Owner.Level) * Following(p.Owner);
      p.MaxHp = p.Hp = MathF.Round((t.Hp + t.HpPerLevel * p.Owner.Level) * Following(p.Owner));
      Float(p.X, p.Y - 18, t.Name + "!", "#9aff9a");
    }

    void CallBeasts(Hero h, float dt)
    {
      if ((h.SummonIn -= dt) > 0 || h.Foe == null || h.Foe.Dead || PetsOf(h) >= PetLimit(h)) return;
      h.SummonIn = 20;
      string kind = !Is(h, "Packcaller") ? "wolf" : PetsOf(h, "treant") < 1 + h.Level / 15 && Rng.Chance(.4f) ? "treant" : "direwolf";
      if (kind == "direwolf" && Knows(h, "Great Alpha") && PetsOf(h, "alpha") == 0) kind = "alpha";
      float a = Rng.Range(0, MathF.PI * 2);
      AddPet(h, kind, h.X + Maths.Cos(a) * 18, h.Y + Maths.Sin(a) * 12);
      if (Rng.Chance(.5f)) Say(h, Rng.Chance(.5f) ? "Come, friend of the wood!" : "The forest answers.");
    }

    /// <summary>Gravebinders need a corpse for each skeleton. A Bonecaller raises stronger dead from stronger monsters.</summary>
    void RaiseDead(Hero h, float dt)
    {
      if ((h.SummonIn -= dt) > 0) return;
      h.SummonIn = 2.5f;
      if (PetsOf(h) >= PetLimit(h)) return;
      Corpse best = null;
      float nearest = 230;
      foreach (var c in Corpses) if (h.Distance(c.X, c.Y) < nearest) { nearest = h.Distance(c.X, c.Y); best = c; }
      if (best == null) return;
      Corpses.Remove(best);
      Link(h, best.X, best.Y, "#9aff9a");
      AddPet(h, !Is(h, "Bonecaller") ? "skel" : best.Type.Range > 40 ? "skelarch" : best.Type.Radius >= 10 || best.Type.Hp >= 100 ? "boneknight" : "skel", best.X, best.Y);
      if (Rng.Chance(.4f)) Say(h, Rng.Pick(RaiseLines));
    }
    static readonly string[] RaiseLines = { "Rise and serve.", "Up. You fight for me now.", "Your bones are mine." };

    void UpdatePet(Pet p, float dt)
    {
      p.Moving = false;
      p.Flash -= dt; p.Cooldown -= dt; p.ThinkIn -= dt;
      var owner = p.Owner;
      if (owner.Dead || p.Until > 0 && p.Until <= Time) { p.Dead = true; Puff(p.X, p.Y); return; }
      Rot(p, dt);
      if (p.Dead || p.Type.Key == "decoy") return;
      Entity anchor = owner.Inside && owner.Home != null && !owner.Home.Dead ? (Entity)owner.Home : owner;
      if (p.Foe != null && (p.Foe.Dead || p.Foe is Unit gone && gone.Inside || p.Foe is Building b && b.Ruin || p.Foe.Distance(anchor) > 260 || p.Foe is Monster turned && turned.Turncoat)) p.Foe = null;
      if (Is(owner, "Packcaller") && !owner.Inside && owner.Foe is Unit quarry && !quarry.Dead && quarry.Distance(owner) < 260) p.Foe = quarry; // the pack runs as one
      if (p.Type.Key == "deathknight") Provoke(p);
      if (p.ThinkIn <= 0)
      {
        p.ThinkIn = Rng.Range(.4f, .7f);
        if (p.Foe == null) p.Foe = !owner.Inside && owner.Foe != null && (owner.Foe is Monster || Hostile(p.Kingdom, owner.Foe)) && !owner.Foe.Dead ? owner.Foe : OrRival(Nearest(Monsters, anchor, 150, m => !m.Turncoat && p.Kingdom.Seen(m.X, m.Y)), p.Kingdom, anchor, 150);
      }
      if (p.Foe != null) { Fight(p, p.Foe, p.Speed, dt); return; }
      float a = p.Id * 1.7f, reach = anchor == owner ? 26 : anchor.Radius + 16, x = anchor.X + Maths.Cos(a) * reach, y = anchor.Y + Maths.Sin(a) * reach * .6f;
      if (p.Distance(x, y) > 10) Step(p, x, y, p.Speed, dt);
    }

    /// <summary>Grovekeepers become a bear when monsters close in. A Wildshaper is a panther while healthy.</summary>
    void ChangeShape(Hero h, float dt)
    {
      bool wild = Is(h, "Wildshaper");
      if (h.Form == BeastForm.Stag || wild && TurnsStag(h)) return;
      bool close = Nearest(Monsters, h, wild ? 110 : 80) != null || Hostile(h.Kingdom, h.Foe) && h.Distance(h.Foe) < 80 + h.Foe.Radius;
      h.FormIn -= dt;
      if (close && h.HpShare > .25f)
      {
        h.CalmFor = 0;
        var want = wild && h.HpShare > .6f ? BeastForm.Panther : BeastForm.Bear;
        if (h.Form == want && want == BeastForm.Panther && Knows(h, "Pounce")) ChangeStrikes(h); // it waits for its own leap to be ready
        if (h.Form == want || h.FormIn > 0) return;
        Become(want, 2);
        Float(h.X, h.Y - 30, want == BeastForm.Panther ? "Panther form" : wild ? "Dire bear form" : "Bear form", "#c8a070");
        if (wild) ChangeStrikes(h);
      }
      else if (h.Form != BeastForm.None)
      {
        h.CalmFor += dt;
        if (h.CalmFor > 3 || h.HpShare <= .25f) Become(BeastForm.None, 1);
      }

      void Become(BeastForm form, float wait)
      {
        h.Form = form; h.FormIn = wait;
        Refresh(h);
        Puff(h.X, h.Y);
      }
    }
  }
}
