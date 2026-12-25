using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Friends, rivals and fist fights. What a hero thinks of another starts with a first impression and moves with what happens to them.
  public sealed partial class World
  {
    static string First(Hero h) => h.FullName.Split(' ')[0];

    /// <summary>What a thinks of b, from -100 to 100, or null if they have not met. Safe for the screen to call: it never rolls dice.</summary>
    public static float? BondOf(Hero a, Hero b) => a.Bonds.TryGetValue(b.Id, out float v) ? v : (float?)null;

    public static string BondWord(float v) => v >= 60 ? "Close friend" : v >= 30 ? "Friend" : v >= 10 ? "On good terms" : v > -10 ? "Neutral" : v > -30 ? "Dislikes" : v > -60 ? "Rival" : "Bitter enemy";

    static int GetsOn(Hero a, Hero b)
    {
      var with = a.Personality.GetsOn;
      if (with == null) return 0;
      return with.TryGetValue(b.Personality.Key, out int v) || with.TryGetValue("", out v) ? v : 0;
    }

    /// <summary>What a thinks of b. Forms a first impression if they have not met. Nobody is neutral about a Thief.</summary>
    float Feeling(Hero a, Hero b)
    {
      if (a.Bonds.TryGetValue(b.Id, out float v)) return v;
      v = Clamp(Rng.Range(-40, 30) + (a.Home != null && a.Home == b.Home ? 10 : 0) + (a.Class == b.Class ? 5 : 0) + Bonus(b, "cha") * 1.5f + 4 * GetsOn(a, b), -100, 100);
      if (b.Class.Key == "thief" && Math.Abs(v) < 25) v = (v < 0 || v == 0 && Rng.Chance(.5f) ? -1 : 1) * (25 + Math.Abs(v) * .6f);
      return a.Bonds[b.Id] = v;
    }

    /// <summary>Changes what a thinks of b.</summary>
    void Warm(Hero a, Hero b, float by)
    {
      if (a == b || a.Dead || a.Kingdom != b.Kingdom) return;
      a.Bonds[b.Id] = Clamp(Feeling(a, b) + by * (b.Class.Key == "thief" ? 1.5f : 1), -100, 100);
    }

    /// <summary>How much a hero nearby adds to another's courage. A bitter enemy at your side is a worry, not a help.</summary>
    float AllyWorth(Hero h, Hero o)
    {
      float v = Feeling(h, o);
      return v >= 60 ? 1.25f : v >= 15 ? 1 : v > -15 ? .6f : v > -50 ? 0 : -.25f;
    }

    /// <summary>Heroes standing near each other chat now and then. Clashing personalities slowly sour, matching ones warm.</summary>
    void UpdateBonds(Kingdom k, float dt)
    {
      if ((k.TalkIn -= dt) > 0) return;
      k.TalkIn = 1;
      var idle = Heroes.FindAll(h => h.Kingdom == k && !h.Dead && !h.Inside && h.Foe == null && h.Brawling == null);
      for (int i = 0; i < idle.Count; i++)
        for (int j = i + 1; j < idle.Count; j++)
        {
          Hero a = idle[i], b = idle[j];
          if (a.Distance(b) > 160 || !Rng.Chance(.12f)) continue;
          Warm(a, b, GetsOn(a, b) * 2 + Rng.Range(-2.5f, 2.5f));
          Warm(b, a, GetsOn(b, a) * 2 + Rng.Range(-2.5f, 2.5f));
          if (!Rng.Chance(.35f)) continue;
          if (Rng.Chance(.5f)) (a, b) = (b, a);
          float v = Feeling(a, b);
          Say(a, v >= 40 ? Rng.Pick(FriendLines).Replace("{0}", First(b)) : v <= -40 ? Rng.Pick(RivalLines).Replace("{0}", First(b)) : v <= -15 ? "Hmph. " + First(b) + "." : Rng.Pick(GameData.IdleLines));
        }
    }
    static readonly string[] FriendLines = { "Good to see you, {0}.", "Drinks later, {0}?", "{0}! Still in one piece?" }, RivalLines = { "Keep walking, {0}.", "What are you looking at, {0}?", "I don't trust {0}." };

    /// <summary>Fighting side by side and being saved make friends. Taking someone's bounty does not.</summary>
    void BondsOverKill(Hero hero, Monster m)
    {
      foreach (var o in Heroes)
      {
        if (o == hero || o.Dead || o.Kingdom != hero.Kingdom) continue;
        bool jealous = o.Personality.Key == "greedy" || o.Personality.Key == "glory";
        if (o.Foe == m && o.Distance(m) < 220) { Warm(o, hero, jealous ? -3 : 2); Warm(hero, o, 2); }
        if (o.Bounty == null || o.Bounty.Done || o.Bounty.Target != m) continue;
        Warm(o, hero, jealous ? -10 : -5);
        if (Rng.Chance(.5f)) Say(o, "That was my bounty, " + First(hero) + "!");
      }
      if (!(m.Foe is Hero saved) || saved == hero || saved.Dead) return;
      Warm(saved, hero, 5);
      if (Rng.Chance(.3f)) Say(saved, "Thanks, " + First(hero) + ". I owe you one.");
    }

    // ---------- helping and following ----------

    /// <summary>Joins the fight of the hero nearby it likes best, if it likes them enough. A Sellsword facing something stronger than itself calls others from further off.</summary>
    bool HelpFriend(Hero h, Habits habits)
    {
      bool pack = h.Personality.Pack;
      Hero best = null;
      float bestValue = float.MinValue;
      foreach (var o in Heroes)
      {
        if (o == h || o.Dead || o.Inside || o.Kingdom != h.Kingdom || !(o.Foe is Unit foe) || !(foe is Monster) && !Hostile(h.Kingdom, foe) || foe.Dead) continue;
        bool calls = o.Class.Key == "sword" && StrengthAt(foe, o.Kingdom) > Power(o);
        if (o.Distance(h) > (calls ? 320 : pack ? 280 : 220)) continue;
        float value = Feeling(h, o) + habits.Help + (calls ? 35 : 0);
        if (value > bestValue) { bestValue = value; best = o; }
      }
      int need = pack ? -20 : 25;
      if (best == null || bestValue < need || !Rng.Chance(pack ? 1 : .4f + (bestValue - need) / 100) || WantsToFlee(h, best.Foe)) return false;
      h.Foe = best.Foe;
      if (Feeling(h, best) >= 50 && Rng.Chance(.5f)) Say(h, "Hold on, " + First(best) + "!");
      return true;
    }

    /// <summary>Friends nearby may tag along when a hero heads off to hunt.</summary>
    void Rally(Hero h)
    {
      foreach (var o in Heroes)
      {
        if (o == h || o.Dead || o.Inside || o.Kingdom != h.Kingdom || o.FearFor > 0 || o.Brawling != null || o.Following != null || h.Following == o || o.Party != null || o.Foe != null || o.Bounty != null || o.Retreating || o.Distance(h) > 240 || o.HpShare < .6f) continue;
        float v = Feeling(o, h), need = o.Personality.Pack ? 15 : 40;
        if (v < need || !Rng.Chance((.35f + (v - need) / 120) * o.Class.Habits.Follow * (o.Class == h.Class ? .35f : 1)) || h.Bounty != null && TooManyOut(h.Bounty)) continue;
        o.Following = h;
        o.FollowUntil = Time + Rng.Range(25, 45);
        o.Goal = null;
        Say(o, Rng.Pick(FollowLines).Replace("{0}", First(h)));
      }
    }
    static readonly string[] FollowLines = { "Right behind you, {0}.", "Wait for me, {0}!", "I've got your back, {0}." };

    bool FollowFriend(Hero h)
    {
      var friend = h.Following;
      if (h.Party != null || friend.Dead || friend.Inside || friend.FearFor > 0 || friend.Retreating || friend.Brawling != null || h.FollowUntil <= Time || Feeling(h, friend) < 0) { h.Following = null; return false; }
      if (friend.Foe != null && !friend.Foe.Dead && !((friend.Foe is Monster || Hostile(h.Kingdom, friend.Foe)) && WantsToFlee(h, friend.Foe))) { h.Foe = friend.Foe; return true; }
      Go(h, friend.X + Rng.Range(-35, 35), friend.Y + Rng.Range(-35, 35), GoalKind.Follow, friend);
      return true;
    }

    // ---------- fist fights ----------

    /// <summary>A hero may pick a fight with someone it can't stand when no monsters are about.</summary>
    bool LooksForTrouble(Hero h)
    {
      if (h.BrawlAgainAt > Time || h.HpShare < .6f || h.Bounty != null || Nearest(Monsters, h, 220) != null) return false;
      foreach (var o in Heroes)
      {
        if (o == h || o.Dead || o.Inside || o.Kingdom != h.Kingdom || o.FearFor > 0 || o.Brawling != null || o.Retreating || o.BrawlAgainAt > Time || o.HpShare < .4f || o.Distance(h) > 140) continue;
        float v = Feeling(h, o);
        if (v > -50 || !Rng.Chance(.04f + (-50 - v) * .003f)) continue;
        StartBrawl(h, o);
        return true;
      }
      return false;
    }

    /// <summary>Only sworn enemies ever mean to kill, and not often.</summary>
    void StartBrawl(Hero a, Hero b)
    {
      bool death = Feeling(a, b) <= -75 && Feeling(b, a) <= -50 && Rng.Chance(.12f);
      float seconds = death ? Rng.Range(25, 40) : Rng.Range(8, 14);
      Square(a, b); Square(b, a);
      Say(a, (death ? "This ends now, " : "I've had enough of you, ") + First(b) + "!");
      Say(b, death ? "So be it." : Rng.Pick(BrawlLines));
      foreach (var o in Heroes) if (o != a && o != b && !o.Dead && !o.Inside && o.Distance(a) < 160) Warm(o, a, -2);
      Float((a.X + b.X) / 2, Math.Min(a.Y, b.Y) - 34, death ? "Feud!" : "Brawl!", "#ff9a5a");
      Log(a.Kingdom, a.Name + " and " + b.Name + " come to blows" + (death ? ". This time one of them means to kill." : "."));

      void Square(Hero h, Hero o) { h.Brawling = o; h.BrawlLeft = seconds; h.BrawlToDeath = death; h.Foe = null; h.Goal = null; h.Following = null; }
    }
    static readonly string[] BrawlLines = { "Gladly!", "You want some?", "Your funeral." };

    void EndBrawl(Hero a, Hero b, Hero loser, bool monsters = false)
    {
      a.Brawling = b.Brawling = null;
      a.BrawlAgainAt = b.BrawlAgainAt = Time + (monsters ? 45 : Rng.Range(90, 150));
      if (monsters) { Say(a, "Later. Monsters!"); return; }
      if (loser == null) { Say(a, "Bah. Not worth it."); Say(b, "Hmph."); Warm(a, b, 15); Warm(b, a, 15); return; }
      var winner = loser == a ? b : a;
      Say(loser, "Enough! I yield.");
      Say(winner, "That settles it.");
      Warm(winner, loser, 15);
      Warm(loser, winner, Rng.Chance(.5f) ? 25 : -5);
      Log(a.Kingdom, loser.Name + " yields to " + winner.Name + ".");
    }

    /// <summary>One hero's half of a brawl. False once it is over.</summary>
    bool Brawl(Hero h, float dt)
    {
      var o = h.Brawling;
      h.BrawlLeft -= dt;
      if (o.Dead || o.Inside || o.Brawling != h) { h.Brawling = null; return false; }
      if (Nearest(Monsters, h, 160, m => h.Kingdom.Seen(m.X, m.Y)) != null) { EndBrawl(h, o, null, true); return false; }
      if (h.BrawlLeft <= 0) { EndBrawl(h, o, null); return false; }
      if (!h.BrawlToDeath && h.HpShare < .35f) { EndBrawl(h, o, h); return false; }
      if (h.Distance(o) - h.Radius - o.Radius > 6) { Step(h, o.X, o.Y, h.Speed, dt); return true; }
      h.Facing = o.X < h.X ? -1 : 1;
      if (h.Cooldown > 0) return true;
      h.Cooldown = TurnOf(h) * 1.2f;
      h.LastAttack = Time;
      Resist(o, out float armor, out _);
      float damage = AttackOf(h) * HeftOf(h) * .5f * Rng.Range(.8f, 1.2f) * (1 - armor * .5f);
      NoteDamage(o, h, damage);
      o.Hp -= damage;
      o.Flash = .12f;
      Float(o.X + Rng.Range(-4, 4), o.Y - o.Radius - 8, MathF.Round(damage).ToString(), "#ffb86a");
      Sound("hit", o.X, o.Y);
      if (o.Hp > 0) return true;
      if (!h.BrawlToDeath) { o.Hp = 1; return true; }
      h.Brawling = o.Brawling = null;
      h.BrawlAgainAt = Time + 120;
      Die(o, h);
      if (!o.Dead) return true;
      foreach (var friend in Heroes) if (friend != h && !friend.Dead && BondOf(friend, o) >= 30) Warm(friend, h, -40);
      Log(h.Kingdom, h.Name + " killed " + o.Name + " in a feud.");
      return true;
    }
  }
}
