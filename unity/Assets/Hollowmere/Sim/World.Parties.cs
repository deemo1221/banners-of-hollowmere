using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Parties: with a Guild Hall standing, heroes band together, meet there, and set out behind a leader.
  public sealed partial class World
  {
    public const int PartySize = 4, PartiesPerHall = 4;
    static readonly string[] PartyAdjectives = { "Iron", "Silver", "Crimson", "Wandering", "Lucky", "Grey", "Ember", "Oaken", "Lantern", "Broken", "Golden", "Howling" };
    static readonly string[] PartyNouns = { "Blades", "Banners", "Hounds", "Company", "Lanterns", "Crows", "Shields", "Oath", "Wolves", "Brothers", "Spears", "Ravens" };

    Building GuildHall(Kingdom k) => Buildings.Find(b => b.Kingdom == k && b.Type.Key == "guildhall" && b.Standing);
    static float Sociable(Hero h) => h.Personality.Party * h.Class.Habits.Party;

    /// <summary>Is this hero following its party's leader right now? Not if it dislikes them.</summary>
    bool Follows(Hero h) => h.Party != null && h.Party.State != PartyState.InTown && h.Party.Leader != h && !h.Party.Leader.Dead && Feeling(h, h.Party.Leader) >= -10;

    float AverageFeeling(Hero h, List<Hero> others)
    {
      float sum = 0;
      int n = 0;
      foreach (var o in others) if (o != h && !o.Dead) { sum += Feeling(h, o); n++; }
      return n == 0 ? 0 : sum / n;
    }

    /// <summary>Charming and well-liked heroes lead more often. The old leader is five times as likely to stay on.</summary>
    Hero PickLeader(Party p)
    {
      var weights = new float[p.Members.Count];
      float total = 0;
      for (int i = 0; i < weights.Length; i++)
      {
        var m = p.Members[i];
        float liked = 0;
        foreach (var o in p.Members) if (o != m) liked += Feeling(o, m);
        liked /= Math.Max(1, p.Members.Count - 1);
        total += weights[i] = MathF.Pow(1.18f, Bonus(m, "cha")) * Clamp(1 + liked / 100, .25f, 2) * (m.Personality.Key == "glory" ? 1.3f : 1) * (m == p.Leader ? 5 : 1);
      }
      float roll = Rng.Range(0, total);
      for (int i = 0; i < weights.Length; i++) if ((roll -= weights[i]) <= 0) return p.Members[i];
      return p.Members[0];
    }

    void FormParty(Hero a, Hero b)
    {
      var p = new Party { Id = nextId++, Name = "the " + Rng.Pick(PartyAdjectives) + " " + Rng.Pick(PartyNouns), Left = Rng.Range(20, 40) };
      p.Members.Add(a); p.Members.Add(b);
      a.Party = b.Party = p;
      a.Following = b.Following = null;
      p.Leader = PickLeader(p);
      a.Kingdom.Parties.Add(p);
      Say(a, "Let's band together, " + First(b) + ".");
      Log(a.Kingdom, a.Name + " and " + b.Name + " form a party: " + p.Name + ", led by " + p.Leader.Name + ".");
    }

    /// <summary>A party of one breaks up. Without a reason to give, the hero goes quietly.</summary>
    void LeaveParty(Hero h, string why)
    {
      var p = h.Party;
      h.Party = null;
      p.Members.Remove(h);
      if (why != null) { Say(h, why); Log(h.Kingdom, h.Name + " leaves " + p.Name + "."); }
      if (p.Members.Count >= 2)
      {
        if (p.Leader != h) return;
        p.Leader = null;
        p.Leader = PickLeader(p);
        Log(h.Kingdom, p.Leader.Name + " now leads " + p.Name + ".");
        return;
      }
      foreach (var m in p.Members) m.Party = null;
      p.Members.Clear();
      h.Kingdom.Parties.Remove(p);
      Log(h.Kingdom, p.Title + " disbanded.");
    }

    float LeaveOdds(Hero m, Party p)
    {
      float leader = m == p.Leader ? 0 : Feeling(m, p.Leader), others = AverageFeeling(m, p.Members);
      int above = m == p.Leader ? 0 : m.Level - p.Leader.Level;
      return Clamp(.05f + Math.Max(0, -leader) / 80 + Math.Max(0, -others) / 120 + Math.Max(0, above - 2) * .12f + (1 - Math.Min(1, Sociable(m))) * .25f - Math.Max(0, others) / 400, 0, .9f);
    }

    /// <summary>Back in town everyone decides whether to stay, and the party may pick a new leader.</summary>
    void ComeHome(Party p)
    {
      p.State = PartyState.InTown;
      p.Left = Rng.Range(40, 90);
      p.Trips++;
      foreach (var m in p.Members.ToArray())
      {
        if (p.Members.Count < 2) return;
        if (!Rng.Chance(LeaveOdds(m, p))) continue;
        var leader = p.Leader;
        LeaveParty(m, m != leader && m.Level - leader.Level >= 3 ? "I've outgrown " + p.Name + "." : m != leader && Feeling(m, leader) < 0 ? "I'm done taking orders from " + First(leader) + "." : "Time I went my own way.");
      }
      if (p.Members.Count < 2) return;
      var next = PickLeader(p);
      if (next == p.Leader) return;
      p.Leader = next;
      Say(next, "I will lead us now.");
      Log(next.Kingdom, next.Name + " now leads " + p.Name + ".");
    }

    void UpdateParties(Kingdom k, float dt)
    {
      var hall = GuildHall(k);
      foreach (var p in k.Parties.ToArray())
      {
        foreach (var m in p.Members.ToArray()) if (m.Party == p && (m.Dead || hall == null)) LeaveParty(m, null);
        if (p.Members.Count >= 2) UpdateParty(p, hall, dt);
      }
      if (hall == null || (k.PartyFormIn -= dt) > 0) return;
      k.PartyFormIn = 4;
      int halls = 0;
      foreach (var b in Buildings) if (b.Kingdom == k && b.Type.Key == "guildhall" && b.Standing) halls++;
      foreach (var h in Heroes)
      {
        if (h.Kingdom != k || h.Dead || h.Inside || h.Party != null || h.Foe != null || h.Brawling != null || h.FearFor > 0 || h.Distance(k.Keep) > 650 || !Rng.Chance(.12f * Sociable(h))) continue;
        var party = PartyToJoin(h);
        if (party != null)
        {
          party.Members.Add(h);
          h.Party = party;
          h.Following = null;
          Say(h, "Room for one more?");
          Log(k, h.Name + " joins " + party.Name + ".");
          continue;
        }
        if (k.Parties.Count >= PartiesPerHall * halls) continue;
        Hero partner = null;
        float best = 15;
        foreach (var o in Heroes)
        {
          if (o == h || o.Kingdom != k || o.Dead || o.Inside || o.Party != null || o.Brawling != null || o.Distance(h) > 400) continue;
          float both = Math.Min(Feeling(h, o), Feeling(o, h));
          if (both > best && Rng.Chance(Sociable(o))) { best = both; partner = o; }
        }
        if (partner != null) FormParty(h, partner);
      }
    }

    /// <summary>The party in town this hero likes best, if nobody in it objects.</summary>
    Party PartyToJoin(Hero h)
    {
      Party found = null;
      float best = 10;
      foreach (var p in h.Kingdom.Parties)
      {
        if (p.Members.Count >= PartySize || p.State == PartyState.Out) continue;
        float score = AverageFeeling(h, p.Members) + Feeling(h, p.Leader) * .5f - Math.Max(0, h.Level - p.Leader.Level - 2) * 8;
        if (score > best && p.Members.TrueForAll(m => Feeling(m, h) > -15)) { best = score; found = p; }
      }
      return found;
    }

    void UpdateParty(Party p, Building hall, float dt)
    {
      var leader = p.Leader;
      p.Left -= dt;
      switch (p.State)
      {
        case PartyState.InTown:
          if (p.Left > 0) break;
          p.State = PartyState.Gathering;
          p.Left = 30;
          if (Rng.Chance(.5f)) Say(leader, "To the Guild Hall!");
          break;
        case PartyState.Gathering:
          if (leader.Inside || p.Left > 0 && !p.Members.TrueForAll(m => m.Inside || m.Retreating || m != leader && Feeling(m, leader) < -10 || m.Distance(hall) < hall.Radius + 90)) break;
          p.State = PartyState.Out;
          p.Left = Rng.Range(100, 200);
          Say(leader, Rng.Pick(SetOutLines));
          Log(leader.Kingdom, p.Title + " set out, led by " + leader.Name + ".");
          break;
        default:
          if (leader.Inside || leader.Retreating || p.Left <= 0 && leader.Distance(leader.Kingdom.Keep) < 360) ComeHome(p);
          break;
      }
      if (p.Members.Count < 2 || !Rng.Chance(dt * .02f)) return;
      var sour = p.Members.Find(m => m != p.Leader && Feeling(m, p.Leader) < -35);
      if (sour != null) LeaveParty(sour, "I won't follow " + First(p.Leader) + " another step.");
    }
    static readonly string[] SetOutLines = { "Move out!", "Stay close, all of you.", "To the wilds!" };

    // ---------- deciding ----------

    /// <summary>Out with the party the leader's call stands. Returns true when the hero has nothing left to decide for itself.</summary>
    bool ThinkInParty(Hero h, float notice)
    {
      var p = h.Party;
      if (Follows(h)) { FollowLeader(h, p, notice); return true; }
      if (p.Leader != h || p.State != PartyState.Gathering || h.Foe != null || !(GuildHall(h.Kingdom) is Building hall)) return false;
      if (h.Distance(hall) > hall.Radius + 50) Go(h, hall.X, hall.Y + hall.Radius + 20, GoalKind.Party, hall); else h.Goal = null;
      var threat = Nearest(Monsters, h, notice, m => h.Kingdom.Seen(m.X, m.Y));
      if (threat != null && !WantsToFlee(h, threat)) h.Foe = threat;
      return true;
    }

    void FollowLeader(Hero h, Party p, float notice)
    {
      var leader = p.Leader;
      if (leader.FearFor > 0)
      {
        h.FearX = leader.FearX; h.FearY = leader.FearY; h.FearFor = Rng.Range(3, 5);
        h.Foe = null; h.Goal = null; h.Bounty = null;
        Say(h, Rng.Chance(.5f) ? "Fall back!" : First(leader) + " says run!");
        return;
      }
      if (leader.Foe != null && !leader.Foe.Dead && h.Distance(leader.Foe) < 480) { h.Foe = leader.Foe; return; }
      if (h.Foe != null && !h.Foe.Dead) return;
      var threat = Nearest(Monsters, h, notice, m => h.Kingdom.Seen(m.X, m.Y)); // a fight the leader did not pick: they judge it alone
      if (threat != null)
      {
        if (WantsToFlee(h, threat)) RunFrom(h, threat); else h.Foe = threat;
        return;
      }
      h.Bounty = null;
      if (p.State == PartyState.Gathering && GuildHall(h.Kingdom) is Building hall) Go(h, hall.X + Rng.Range(-40, 40), hall.Y + hall.Radius + Rng.Range(10, 40), GoalKind.Party, hall);
      else if (h.Distance(leader) > 45 || Rng.Chance(.3f)) Go(h, leader.X + Rng.Range(-40, 40), leader.Y + Rng.Range(-40, 40), GoalKind.Party, leader);
    }

    /// <summary>Once the outing has run its course the leader takes everyone home.</summary>
    bool LeadHome(Hero h)
    {
      if (h.Party.Left > 0) return false;
      var keep = h.Kingdom.Keep;
      Go(h, keep.X + Rng.Range(-60, 60), keep.Y + keep.Radius + Rng.Range(30, 80), GoalKind.Party, keep);
      if (Rng.Chance(.3f)) Say(h, "Back to town, everyone.");
      return true;
    }
  }
}
