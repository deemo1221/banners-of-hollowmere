using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Heroes: who they are and how they decide what to do. Players never command them.
  public sealed partial class World
  {
    const float CrossbowRange = 150, RestHeal = .12f / 1.7f;
    /// <summary>How far away heroes answer sewer vermin and the risen dead, and how close a monster has to be to fight it however many are on it.</summary>
    const float VerminCall = 250, ElbowRoom = 90;
    static readonly string[] AllStats = { "str", "dex", "con", "int", "wis", "cha" };

    // ---------- numbers ----------

    static int Bonus(Hero h, string stat) => StatOf(h, stat) - 10;

    /// <summary>A stat with what the hero's gear adds to it.</summary>
    public static int StatOf(Hero h, string stat) =>
      h.Stats[stat] + h.Perks.AllStats + (stat == h.Class.MainStat ? h.Perks.MainStat : 0) + (stat == "con" ? h.Perks.Con : stat == "dex" ? h.Perks.Dex : 0);
    static float Smart(Hero h) => Math.Max(.3f, .75f + Bonus(h, "int") * .05f);
    static float Nerve(Hero h) => Clamp(h.Class.Nerve + (h.Subclass?.Nerve ?? 0) + Bonus(h, "con") * .012f + Bonus(h, "wis") * .008f + Bonus(h, "cha") * .008f + h.Perks.Nerve, 0, 1.3f);
    /// <summary>A hero's strength on the same scale as a monster's threat.</summary>
    public static float Power(Hero h) => h.Level * Math.Max(.5f, 1 + (Bonus(h, h.Class.MainStat) + Bonus(h, "con")) * .025f) * (1 + GearTiers(h) * .05f) * (h.Subclass != null ? 1.3f : 1);
    static int GearTiers(Hero h)
    {
      int n = (h.Weapon?.Tier ?? 0) + (h.Armor?.Tier ?? 0) + (h.Shield?.Tier ?? 0);
      foreach (var r in h.Rings) n += r.Tier;
      return n;
    }
    static float StrengthOf(Hero h) => Power(h) * h.HpShare;
    public static float XpNeeded(Hero h) => 20 + h.Level * 20 + h.Level * h.Level * 4;
    /// <summary>Damage with everything that lasts: stats, level, subclass, gear, skills and beast form.</summary>
    public static float AttackOf(Hero h) => (h.Class.Attack * Math.Max(.5f, 1 + Bonus(h, h.Class.MainStat) * .05f) * (1 + .04f * (h.Level - 1)) * (h.Subclass?.Attack ?? 1) + h.Perks.FlatAttack) * h.Perks.Attack
      * (h.Form == BeastForm.None ? 1 : (h.Form == BeastForm.Panther ? 1.5f : 1.3f) + h.Perks.BeastForm);
    static float HealOf(Hero h) => MathF.Round(h.Class.Heal * Math.Max(.5f, 1 + Bonus(h, "wis") * .04f) * (1 + .06f * (h.Level - 1)) * (h.Subclass?.Heal ?? 1) * h.Perks.Heal);
    bool AtHome(Hero h) => h.Inside || NearBuilding(h.X, h.Y, NearTown);
    /// <summary>Fleeing from something, or badly hurt and on the way home.</summary>
    static bool OnTheRun(Hero h) => h.FearFor > 0 || h.Retreating;
    static bool Fit(Hero h) => !h.Inside && h.FearFor <= 0 && !h.Retreating;

    int Roll4d6()
    {
      int sum = 0, low = 6;
      for (int i = 0; i < 4; i++) { int d = 1 + Rng.Below(6); sum += d; low = Math.Min(low, d); }
      return sum - low;
    }

    Hero AddHero(Building home)
    {
      var c = GameData.Heroes[home.Type.Hero];
      var h = new Hero { Id = nextId++, Kingdom = home.Kingdom, Class = c, Home = home, FullName = Rng.Pick(GameData.FirstNames) + " " + Rng.Pick(GameData.LastNames), X = home.X + Rng.Range(-8, 8), Y = home.Y + home.Radius + 6, Radius = 8, Gold = MathF.Round(Rng.Range(10, 30)) };
      var rolls = new List<int>();
      for (int i = 0; i < 6; i++) rolls.Add(Roll4d6());
      rolls.Sort((a, b) => b - a);
      var order = (string[])c.StatOrder.Clone();
      for (int i = 1; i < order.Length; i++) if (Rng.Chance(.2f)) (order[i - 1], order[i]) = (order[i], order[i - 1]);
      if (order[0] != c.StatOrder[0] && Rng.Chance(.7f)) (order[0], order[1]) = (order[1], order[0]);
      for (int i = 0; i < 6; i++) h.Stats[order[i]] = rolls[i];
      h.Personality = RollPersonality(c.Key == "thief");
      h.LoyaltyBase = Clamp(c.Loyalty + h.Personality.Loyalty + Rng.Range(-.08f, .08f), 0, 1);
      LearnAt(h, 1);
      Refresh(h);
      h.Hp = h.MaxHp;
      Say(h, "Reporting for work.");
      Heroes.Add(h);
      home.Kingdom.Roll.Add(h);
      home.Kingdom.HeroesHired++;
      NoteHired(h);
      return h;
    }

    Personality RollPersonality(bool thief)
    {
      float total = 0;
      foreach (var p in GameData.Personalities.Values) total += thief ? p.ThiefWeight : 1;
      float roll = Rng.Range(0, total);
      Personality last = null;
      foreach (var p in GameData.Personalities.Values) { last = p; if ((roll -= thief ? p.ThiefWeight : 1) <= 0) break; }
      return last;
    }

    static void Refresh(Hero h)
    {
      h.Perks = TotalPerks(h);
      var c = h.Class;
      var s = h.Subclass;
      h.MaxHp = MathF.Round(c.Hp * Math.Max(.5f, 1 + Bonus(h, "con") * .04f) * (1 + .08f * (h.Level - 1)) * (s?.Hp ?? 1) * h.Perks.Hp + h.Perks.FlatHp);
      h.Range = c.Range + (s?.Range ?? 0) + h.Perks.Range;
      h.AttackEvery = TurnOf(h, 1);
      SetMana(h, StatOf(h, "int"));
      h.Speed = c.Speed * Clamp(1 + Bonus(h, "dex") * .01f, .85f, 1.35f) * h.Perks.Speed;
      if (Is(h, "Leviathan Spawn")) h.Range += LeviathanReach * h.Mutations.Count;
      if (h.Form != BeastForm.None) h.Range = 8;
      if (h.Form == BeastForm.Stag) h.Speed *= 1.35f;
      if (h.Form == BeastForm.Panther) h.Speed *= 1.25f;
      if (h.Bow) { h.Range = CrossbowRange + (s?.BowRange ?? 0) + h.Perks.Range; }
    }

    /// <summary>Why is only for the tallies.</summary>
    void GainXp(Hero h, float amount, bool exactly = false, string why = "Other")
    {
      if (h.Dead) return;
      if (!exactly) amount *= 1.15f;
      h.Xp += amount;
      Add(TallyOf(h).Xp, why, amount);
      while (h.Xp >= XpNeeded(h))
      {
        h.Xp -= XpNeeded(h);
        h.Level++;
        h.Stats[Rng.Pick(h.Class.PrimaryStats)]++;
        h.Stats[Rng.Pick(AllStats)]++;
        h.Stats[Rng.Pick(AllStats)]++;
        if (h.Level == 10 && h.Subclass == null)
        {
          float a = Maths.Pow(h.Stats[h.Class.Subclasses[0].Stat], 2), b = Maths.Pow(h.Stats[h.Class.Subclasses[1].Stat], 2);
          h.Subclass = h.Class.Subclasses[Rng.Chance(a / (a + b)) ? 0 : 1];
          Log(h.Kingdom, h.Name + " has become a " + h.Subclass.Name + ".");
          Toast(h.Kingdom, h.Name + " evolved into a " + h.Subclass.Name + "!");
        }
        else if (h.Level % 3 == 0) Log(h.Kingdom, h.Name + " reached level " + h.Level + ".");
        LearnAt(h, h.Level);
        Refresh(h);
        h.Hp = h.MaxHp;
        h.Mana = h.MaxMana;
        NoteLevel(h);
        Float(h.X, h.Y - 30, "Level " + h.Level + "!", "#e8b94a");
        Sound("level", h.X, h.Y);
      }
    }

    /// <summary>A quarter of everything a hero earns goes into its guild's coffer.</summary>
    void Earn(Hero h, float amount, string why = "Other")
    {
      amount = MathF.Round(amount);
      if (amount <= 0) return;
      h.Earned += amount;
      var tally = TallyOf(h);
      Add(tally.Gold, why, amount);
      if (h.Home != null && !h.Home.Dead && h.Home.Type.Hero != null)
      {
        float cut = MathF.Round(amount * GuildTax);
        h.Home.Coffer += cut;
        tally.GuildCut += cut;
        NoteCoffer(h.Kingdom, "Guild cut", cut);
        amount -= cut;
      }
      h.Gold += amount;
    }

    static void Say(Hero h, string line) { h.Thought = line; h.ThoughtFor = 2.8f; }

    // ---------- judging danger ----------

    /// <summary>Heroes misjudge: for 40 to 80 seconds at a time every danger looks bigger or smaller than it is, less so for clever heroes.</summary>
    float Dread(Hero h)
    {
      if (h.GutUntil <= Time)
      {
        h.GutUntil = Time + Rng.Range(40, 80);
        h.Gut = Maths.Exp((Rng.Value() + Rng.Value() + Rng.Value() - 1.5f) * .45f * Clamp(1.4f - Smart(h) * .4f, .5f, 1.3f));
      }
      return h.Gut * h.Class.Habits.Fear;
    }

    /// <summary>1 near the Keep, 0.7 beside any other standing building, 0 in the wilds.</summary>
    float HomeGround(Entity e, Kingdom k)
    {
      if (e.Distance(k.Keep) < 380) return 1;
      return Buildings.Exists(b => b.Kingdom == k && b.Standing && b.Distance(e) < b.Radius + 160) ? .7f : 0;
    }

    float Allies(Hero h, float reach = 160)
    {
      float n = 0;
      foreach (var o in Heroes) if (o != h && !o.Dead && !o.Inside && Friendly(o.Kingdom, h.Kingdom) && o.Distance(h) < reach) n += AllyWorth(h, o);
      foreach (var t in Townsfolk) if (!t.Dead && t.Role == TownRole.Guard && Friendly(t.Kingdom, h.Kingdom) && t.Distance(h) < reach) n += .5f;
      float ground = HomeGround(h, h.Kingdom), walls = 0;
      if (ground > 0)
        foreach (var b in Buildings) if (b.Kingdom == h.Kingdom && b.Standing && b.Distance(h) < reach + b.Radius) walls += b.Type.Key == "keep" ? 1 : b.Type.Key == "tower" ? .5f : .15f;
      return Clamp(n + Math.Min(1.5f, walls), 0, 4 + 2 * ground);
    }

    float Courage(Hero h) => Power(h) * (1 + .25f * Allies(h));

    /// <summary>A monster's threat plus most of the threat of the visible monsters around it.</summary>
    float GroupThreat(Monster m, Kingdom k)
    {
      float s = m.Threat * m.HpShare + TowerThreat(m, k);
      foreach (var o in Monsters) if (o != m && !o.Dead && o.Distance(m) < 150 && k.Seen(o.X, o.Y)) s += .85f * o.Threat * o.HpShare;
      return s;
    }

    /// <summary>Every known goblin watchtower whose arrows reach there.</summary>
    float TowerThreat(Entity at, Kingdom k)
    {
      float s = 0;
      foreach (var l in Lairs) if (l != at && IsTower(l) && l.Distance(at) < TowerCover && k.Seen(l.X, l.Y)) s += l.HpShare;
      return s;
    }

    float LairStrength(Lair l, Kingdom k)
    {
      float guards = 0;
      foreach (var m in Monsters) if (!m.Dead && m.Distance(l) < l.Radius + 200) guards += m.Threat * (m.Home == l ? 1 : .85f);
      return l.Threat * .5f * (l.HpShare + .3f) + guards + TowerThreat(l, k);
    }

    static float BountyPull(Hero h, Bounty b) => b?.Target == null ? 0 : Clamp((b.Reward - 75) / 325f, 0, 1) * Math.Min(1.3f, h.Class.Greed * h.Personality.Greed);

    bool WantsToFlee(Hero h, Entity foe) => h.BoldUntil <= Time && WantsToFlee(h, foe, h.HpShare);

    /// <summary>Would it flee if it had this share of its health and hit this much harder?</summary>
    bool WantsToFlee(Hero h, Entity foe, float health, float strength = 1)
    {
      if (Steady(h)) return false;
      if (FacesWithBand(h, foe) is Bounty shared) return BandLoses(shared, foe);
      float ground = 0, threat;
      if (foe is Monster m)
      {
        threat = GroupThreat(m, h.Kingdom);
        ground = HomeGround(m, h.Kingdom);
        if (m.Raiding || m.Home?.Type.Town == true || NearBuilding(m.X, m.Y, NearTown)) ground = Math.Max(ground, HomeGround(h, h.Kingdom));
      }
      else if (Hostile(h.Kingdom, foe))
      {
        threat = StrengthAt(foe, h.Kingdom);
        ground = HomeGround(h, h.Kingdom);
      }
      else threat = foe is Lair l ? l.Threat * l.HpShare + (IsTower(l) ? TowerThreat(l, h.Kingdom) + ThreatNear(l, 150) * .85f : 0) : 1;
      bool wanted = h.Bounty != null && h.Bounty.Target == foe;
      float danger = threat / (Courage(h) * strength) * (1 - .4f * ground) * Dread(h) * (wanted ? h.Class.Habits.BountyFear : 1);
      float hurt = 1 - health;
      if (health < .5f) hurt *= 1 + (h.Class.Key == "sword" ? .55f : h.Class.Key == "stone" ? .6f : 0);
      float stand = h.Personality.Key == "dutiful" ? 1.5f : h.Personality.Key == "craven" ? .5f : 1;
      float score = danger * Smart(h) * .9f + hurt * .7f - Nerve(h) + h.Personality.Flee - ground * .35f * stand - (wanted ? .225f * BountyPull(h, h.Bounty) : 0);
      if (ground > 0 && h.HoldUntil > Time && score < .9f) return false;
      bool run = score > .15f && Rng.Chance(Math.Min(.9f, score));
      if (ground > 0 && !run) h.HoldUntil = Time + 20;
      return run;
    }

    void RunFrom(Hero h, Entity foe)
    {
      if (DrinksToStand(h, foe)) return;
      foreach (var o in Heroes) if (o != h && !o.Dead && o.Foe == foe && o.Distance(h) < 180) Warm(o, h, o.Personality.Pack || o.Personality.Key == "dutiful" ? -7 : -4); // left them to it
      h.Following = null;
      h.FearX = foe.X; h.FearY = foe.Y; h.FearFor = Rng.Range(4, 7);
      h.Foe = null; h.Goal = null;
      if (h.Bounty != null) { Shun(h, h.Bounty, 30); h.Bounty = null; }
      Say(h, Rng.Pick(FleeLines));
    }
    static readonly string[] FleeLines = { "Not worth dying for!", "Run!", "Better safe than sorry.", "I know when to leave." };

    // ---------- bounties ----------

    static void Shun(Hero h, Bounty b, float seconds, float now) => h.ShunnedBounties[b.Id] = new Shunned { Until = now + seconds, Reward = b.Reward };
    void Shun(Hero h, Bounty b, float seconds) => Shun(h, b, seconds, Time);

    /// <summary>How far a hero counts as going after a bounty: whoever took it fully, friends and party members trailing them half.</summary>
    float GoesFor(Hero o, Bounty b) => o.Bounty == b ? 1 : o.Following?.Bounty == b || Follows(o) && o.Party.Leader.Bounty == b ? .5f : 0;

    /// <summary>Whether a hero is on their way to a bounty or fighting for it. That goes for whoever took it, with the friends and party members who come along. Not those who are
    /// resting, hurt and heading home, or running away. It is for the screen, so it changes nothing: Feeling and Follows may roll a first impression,
    /// and one player's screen must not do that to a game others share.</summary>
    public static bool IsAfter(Hero h, Bounty b) => Going(h) && LedBy(h) is Hero lead && lead.Bounty == b && Going(lead);
    public int HeroesOn(Bounty b)
    {
      int count = 0;
      foreach (var h in Heroes) if (IsAfter(h, b)) count++;
      return count;
    }
    /// <summary>Whose bounty a hero goes after: its own, or else that of the friend or party leader it trails.</summary>
    static Hero LedBy(Hero h)
    {
      if (h.Bounty != null) return h;
      if (h.Following != null) return h.Following;
      if (h.Party == null || h.Party.State == PartyState.InTown) return null;
      return h.Bonds.TryGetValue(h.Party.Leader.Id, out float feeling) && feeling < -10 ? null : h.Party.Leader;
    }
    static bool Going(Hero h) => !h.Dead && !h.Inside && !h.Retreating && h.FearFor <= 0;

    /// <summary>At most half the heroes, and never fewer than two, are out after bounties beyond the town at once.</summary>
    bool TooManyOut(Bounty b)
    {
      if (NearBuilding(b.AtX, b.AtY, NearTown)) return false;
      int all = 0, busy = 0;
      foreach (var o in Heroes)
      {
        if (o.Dead || o.Kingdom != b.Kingdom) continue;
        all++;
        var on = o.Bounty ?? o.Following?.Bounty ?? (Follows(o) ? o.Party.Leader.Bounty : null);
        if (on != null && !NearBuilding(on.AtX, on.AtY, NearTown)) busy++;
      }
      return busy >= Math.Max(2, NeedsBand(b) ? (int)(all * (.5f + .3f * Pull(b))) : all / 2);
    }

    /// <summary>What a bounty is worth to this hero, where 1 is worth 80 gold: its share of the gold, less the danger, plus what its class and
    /// personality lean towards, less how rich it is and how far away it is. It goes when that comes to 0.5 or more.</summary>
    float BountyScore(Hero h, Bounty b, bool alreadyOnIt)
    {
      float me = StrengthOf(h), strength = me, sharing = 0, need;
      foreach (var o in Heroes)
      {
        if (o == h || o.Dead) continue;
        float going = GoesFor(o, b);
        if (going == 0 && (o.Following == h || Follows(o) && o.Party.Leader == h)) going = .5f;
        sharing += going;
        if (going > 0 || b.Target != null && o.Foe == b.Target) strength += StrengthOf(o);
      }
      if (alreadyOnIt) sharing = Math.Min(sharing, h.BountySharedWith);
      if (b.Target != null)
      {
        Resist(b.Target, out float armor, out float magic);
        need = StrengthAt(b.Target, h.Kingdom) * (.8f + (h.Class.Magic ? magic : armor)) * (1 - .4f * HomeGround(b.Target, h.Kingdom));
      }
      else
      {
        need = .1f * me;
        foreach (var m in Monsters) if (!m.Dead && m.Distance(b.X, b.Y) < 250 && h.Kingdom.Seen(m.X, m.Y)) need += m.Threat;
        foreach (var l in Lairs) if (!l.Dead && l.Distance(b.X, b.Y) < 260 && h.Kingdom.Seen(l.X, l.Y)) need += l.Threat;
      }
      var habits = h.Class.Habits;
      bool hunt = b.Target != null;
      // it takes many hands, so nobody minds sharing as much, and the danger is what the whole band would face
      if (NeedsBand(b))
      {
        float band = MightCome(h, b);
        if (band >= need * BandMin) { sharing *= .4f; strength = Math.Max(strength, band); }
      }
      float gold = b.Reward / (sharing + 1) / 80;
      float risk = need / Math.Max(.1f, strength) * Dread(h) * (hunt ? habits.BountyFear : 1) * (1.25f - Nerve(h) * .5f);
      float leaning = .68f * (hunt ? habits.LikesHunts : habits.LikesScouting) + .4f * (hunt ? h.Personality.LikesHunts : h.Personality.LikesScouting);
      float rich = (Math.Min(1.5f, h.Gold / 500) + .05f * (h.Level - 1)) * habits.Wealth;
      float waited = alreadyOnIt || sharing == 0 ? .5f * Clamp((Time - b.PostedAt) / 240, 0, 1) : 0;
      float thin = 0;
      var k = h.Kingdom;
      if (k.DefenceWanted > 0 && !NearBuilding(b.AtX, b.AtY, NearTown)) thin = .8f * Clamp(1 - (k.Defence - (AtHome(h) && Fit(h) ? me : 0)) / k.DefenceWanted, 0, 1);
      return gold * Tempting(h, b) - risk + leaning + ClassLikes(h, b, sharing) - rich - h.Distance(b.AtX, b.AtY) / 1000 + waited - thin;
    }

    Bounty BestBounty(Hero h, float bar, Bounty skip = null)
    {
      Bounty best = null;
      foreach (var b in Bounties)
      {
        if (b.Done || b == skip || b.Kingdom != h.Kingdom) continue;
        if (h.ShunnedBounties.TryGetValue(b.Id, out var s) && s.Until > Time && b.Reward <= s.Reward) continue;
        float score = BountyScore(h, b, false);
        if (score >= bar && !TooManyOut(b)) { bar = score; best = b; }
      }
      return best;
    }

    void TakeBounty(Hero h, Bounty b)
    {
      h.BountySharedWith = 0;
      foreach (var o in Heroes) if (o != h && !o.Dead) h.BountySharedWith += GoesFor(o, b);
      h.Bounty = b;
      h.BountyRecheckAt = Time + 15;
      h.Goal = null;
      h.LoafUntil = 0;
      if (b.Target != null) Rally(h);
      Say(h, b.Target != null ? b.Reward + " gold for that " + b.Target.Name + "? Done." : b.Reward + " gold to scout? Easy money.");
    }

    void RecheckBounty(Hero h)
    {
      if (Time < h.BountyRecheckAt || h.Foe != null && h.Foe == h.Bounty.Target) return;
      h.BountyRecheckAt = Time + Rng.Range(6, 10);
      float score = BountyScore(h, h.Bounty, true);
      if (score < 0)
      {
        Shun(h, h.Bounty, 60);
        h.Bounty = null; h.Goal = null;
        Say(h, "Not worth it after all.");
        return;
      }
      var better = BestBounty(h, Math.Max(.5f, score + .6f), h.Bounty);
      if (better != null) TakeBounty(h, better);
    }

    void CheckScoutBounties()
    {
      foreach (var b in Bounties)
      {
        if (b.Done || b.Target != null) continue;
        foreach (var h in Heroes)
        {
          if (h.Dead || h.Inside || h.Kingdom != b.Kingdom || h.Distance(b.X, b.Y) >= 34) continue;
          b.Done = true;
          Earn(h, b.Reward, "Scouting bounties");
          NoteBounty(b, h);
          Float(h.X, h.Y - 28, "+" + b.Reward + " bounty", "#e8b94a");
          Log(b.Kingdom, h.Name + " scouted the marked land for " + b.Reward + " gold.");
          b.Kingdom.Reveal(b.X, b.Y, 6, Time);
          break;
        }
      }
    }

    // ---------- where to go ----------

    /// <summary>Others of its class to keep clear of. Party members and friends tagging along mean to stay together.</summary>
    static bool IsPeer(Hero h, Hero o) => o != h && !o.Dead && !o.Inside && o.Class == h.Class && o.Kingdom == h.Kingdom && (h.Party == null || o.Party != h.Party) && o.Following != h;

    /// <summary>Heroes mostly go somewhere close and unexplored and drift apart from others of their class, but any spot can come up.</summary>
    Point? ChooseSpot(Hero h, List<(Point at, float dark)> spots, float near = 450, float room = 1.5f)
    {
      if (spots.Count == 0) return null;
      var weights = new float[spots.Count];
      float top = float.MinValue, total = 0;
      for (int i = 0; i < spots.Count; i++)
      {
        var p = spots[i].at;
        float clear = 700;
        foreach (var o in Heroes)
        {
          if (!IsPeer(h, o)) continue;
          clear = Math.Min(clear, o.Distance(p));
          if (o.Goal != null) clear = Math.Min(clear, p.DistanceTo(o.Goal.X, o.Goal.Y));
        }
        weights[i] = 2.5f * spots[i].dark - h.Distance(p) / near + room * clear / 700;
        top = Math.Max(top, weights[i]);
      }
      for (int i = 0; i < weights.Length; i++) total += weights[i] = Maths.Exp(weights[i] - top);
      float roll = Rng.Range(0, total);
      for (int i = 0; i < weights.Length; i++) if ((roll -= weights[i]) <= 0) return spots[i].at;
      return spots[spots.Count - 1].at;
    }

    bool NearScaryLair(Hero h, float x, float y) => Lairs.Exists(l => !l.Dead && !l.Type.Town && h.Kingdom.Seen(l.X, l.Y) && l.Distance(x, y) < (LairStrength(l, h.Kingdom) > Courage(h) * BandFrom ? MusterDistance : Power(h) >= l.Threat ? 120 : 260));

    /// <summary>Stale: also check on land nobody has watched for a while, as Pathfinders do.</summary>
    Point? ScoutSpot(Hero h, bool stale)
    {
      var k = h.Kingdom;
      var spots = new List<(Point, float)>();
      for (int i = 0; i < 60 && spots.Count < 12; i++)
      {
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(150, 2400), x = Map.ClampX(h.X + Maths.Cos(a) * d, 40), y = Map.ClampY(h.Y + Maths.Sin(a) * d, 40), dark = 0;
        for (int u = -1; u < 2; u++)
          for (int v = -1; v < 2; v++)
          {
            int tile = Map.Tile(Map.ClampX(x + u * 110, 1), Map.ClampY(y + v * 110, 1));
            if (k.Explored[tile] == 0) dark += 1 / 9f;
            else if (stale && Time - k.LastSeen[tile] > 180) dark += .25f / 9;
          }
        if (dark < (stale ? .1f : .2f) || k.Seen(x, y) && NearBuilding(x, y, NearTown) || NearScaryLair(h, x, y)) continue;
        spots.Add((new Point(x, y), dark));
      }
      return ChooseSpot(h, spots);
    }

    Point? PatrolSpot(Hero h)
    {
      var keep = h.Kingdom.Keep;
      var spots = new List<(Point, float)>();
      for (int n = 0; n < 12; n++)
      {
        float reach = Rng.Range(320, 520 + h.Level * 90 + Nerve(h) * 200);
        for (int i = 0; i < 24; i++)
        {
          float a = Rng.Range(0, MathF.PI * 2), d = reach + i * 30, x = Map.ClampX(keep.X + Maths.Cos(a) * d, 40), y = Map.ClampY(keep.Y + Maths.Sin(a) * d, 40);
          if (NearBuilding(x, y, NearTown) || NearScaryLair(h, x, y)) continue;
          spots.Add((new Point(x, y), 0));
          break;
        }
      }
      return ChooseSpot(h, spots);
    }

    /// <summary>The town watch: spots beside the outer buildings.</summary>
    Point? WatchSpot(Hero h)
    {
      var keep = h.Kingdom.Keep;
      var outer = Buildings.FindAll(b => b.Kingdom == h.Kingdom && !b.Dead && b != keep);
      if (outer.Count == 0) return null;
      outer.Sort((a, b) => b.Distance(keep).CompareTo(a.Distance(keep)));
      var spots = new List<(Point, float)>();
      for (int i = 0; i < 12; i++)
      {
        var o = outer[Rng.Below((outer.Count + 1) / 2)];
        float a = Maths.Atan2(o.Y - keep.Y, o.X - keep.X) + Rng.Range(-.8f, .8f), d = o.Radius + Rng.Range(20, 70);
        spots.Add((new Point(Map.ClampX(o.X + Maths.Cos(a) * d, 40), Map.ClampY(o.Y + Maths.Sin(a) * d, 40)), 0));
      }
      return ChooseSpot(h, spots, 1500, 5);
    }

    /// <summary>Are the heroes already on this monster twice as strong as it is?</summary>
    bool Covered(Hero h, Unit m)
    {
      float s = 0;
      foreach (var o in Heroes) if (o != h && !o.Dead && !o.Inside && (o.Foe == m || o.Goal?.About == m)) s += StrengthOf(o);
      return s >= 2 * StrengthAt(m, h.Kingdom);
    }

    /// <summary>Whether a hero takes on a monster close by. It leaves one that others have well in hand, unless that one is after it or right beside it.</summary>
    bool Joins(Hero h, Monster m) => h.Foe == m || m.Foe == h || h.Distance(m) <= ElbowRoom || !Covered(h, m);

    /// <summary>Whether a monster in town is worth crossing the town for. Rats from the sewers and the risen dead come all the time, so only heroes close by see to them.</summary>
    static bool CallsHeroes(Hero h, Monster m) => m.Home?.Type.Town == true ? h.Distance(m) <= VerminCall : m.Raiding || m.Hunting != null;

    bool MayLeave(Hero h)
    {
      var k = h.Kingdom;
      if (h.Class.Habits.Free && k.Attack <= 0) return true;
      return k.Defence - (AtHome(h) && Fit(h) ? StrengthOf(h) : 0) >= k.DefenceWanted;
    }

    // ---------- deciding ----------

    /// <summary>The closest thing a hero can see that means trouble.</summary>
    Unit CloseThreat(Hero h, float notice) => OrRival(Nearest(Monsters, h, notice, m => !m.Turncoat && h.Kingdom.Seen(m.X, m.Y)), h.Kingdom, h, notice);

    void Think(Hero h)
    {
      var habits = h.Class.Habits;
      var k = h.Kingdom;
      if (h.Bounty != null && (h.Bounty.Done || h.Bounty.Target != null && h.Bounty.Target.Dead)) h.Bounty = null;
      float notice = (90 + 110 * Nerve(h)) * h.Personality.Aggro;
      if (h.Party != null && ThinkInParty(h, notice)) return;

      // fighting, or something close enough to fight
      if ((h.Foe is Monster || h.Foe is Unit && Hostile(k, h.Foe)) && Rng.Chance(.12f) && WantsToFlee(h, h.Foe)) { RunFrom(h, h.Foe); return; }
      var threat = CloseThreat(h, notice);
      if (threat is Monster closest && !Joins(h, closest)) threat = Nearest(Monsters, h, notice, m => !m.Turncoat && k.Seen(m.X, m.Y) && (m.Foe == h || !Covered(h, m)));
      if (threat == null)
      {
        float duty = (420 + 300 * Nerve(h)) * h.Personality.Duty * habits.Duty;
        threat = OrRival(Nearest(Monsters, h, duty, m => CallsHeroes(h, m) && !m.Turncoat && k.Seen(m.X, m.Y) && NearBuilding(m.X, m.Y, 220) && !Covered(h, m)),
          k, h, duty, u => !(habits.Cover && Covered(h, u)) && Buildings.Exists(b => b.Kingdom == k && !b.Dead && b.Distance(u) < b.Radius + 220));
      }
      if (threat != null)
      {
        if (h.Distance(threat) > 400) { h.Foe = null; Go(h, threat.X, threat.Y, GoalKind.Defend, threat); return; }
        if (h.Foe == threat) return;
        if (WantsToFlee(h, threat)) { RunFrom(h, threat); return; }
        h.Foe = threat;
        if (Rng.Chance(.5f)) Say(h, Rng.Pick(GameData.FightLines));
        return;
      }

      var tower = Nearest(Lairs, h, Math.Max(notice, TowerReach + 20), l => IsTower(l) && k.Seen(l.X, l.Y));
      if (tower != null)
      {
        if (h.Foe == tower) return;
        if (WantsToFlee(h, tower)) { RunFrom(h, tower); return; }
        h.Foe = tower;
        h.Goal = null;
        if (Rng.Chance(.5f)) Say(h, Rng.Pick(TowerLines));
        return;
      }

      // helping someone nearby
      if (HelpFriend(h, habits)) return;
      if (FetchGear(h)) return;
      if (h.Following != null && FollowFriend(h)) return;
      if (LooksForTrouble(h)) return;

      // bounties
      if (h.Bounty != null) RecheckBounty(h);
      if (h.Bounty != null)
      {
        if (NeedsBand(h.Bounty) && !h.Bounty.Marching) { WaitForBand(h, h.Bounty); return; }
        if (h.Bounty.Target != null && h.Distance(h.Bounty.Target) < notice + 60) h.Foe = h.Bounty.Target;
        else Go(h, h.Bounty.AtX, h.Bounty.AtY, GoalKind.Bounty, h.Bounty.Target);
        return;
      }
      if (h.LoafUntil > Time && h.Goal == null) return;
      var offer = BestBounty(h, .5f);
      if (offer != null) { TakeBounty(h, offer); return; }
      if (h.Goal != null) return;
      if (h.Party == null && h.LoafAgainAt < Time && Rng.Chance(habits.Lazy * (h.Personality.Key == "idler" ? 3 : h.Personality.Key == "dutiful" ? .3f : 1)))
      {
        h.LoafUntil = Time + Rng.Range(8, 18);
        h.LoafAgainAt = h.LoafUntil + Rng.Range(50, 110);
        Say(h, "Five minutes. Just five.");
        return;
      }

      if (GoShopping(h)) return;

      if (GoRobbing(h) || GoDrinking(h)) return;

      // out of town, if the town can spare them. A party leader on an outing goes by the common habits, whatever their class
      bool leads = h.Party != null && h.Party.Leader == h && h.Party.State == PartyState.Out, may = MayLeave(h);
      if (leads) habits = GameData.CommonHabits;
      if (may && Adventure(h, habits)) return;
      if (leads && LeadHome(h)) return;
      if (may && Patrol(h, habits, leads)) return;
      if (habits.Watch)
      {
        var post = WatchSpot(h);
        if (post != null) { Go(h, post.Value.X, post.Value.Y, GoalKind.Watch); return; }
      }
      var near = Rng.Pick(Buildings.FindAll(b => b.Kingdom == k && !b.Dead));
      float angle = Rng.Range(0, MathF.PI * 2), reach = 170 + h.Level * 60;
      Go(h, near.X + Maths.Cos(angle) * Rng.Range(50, reach), near.Y + Maths.Sin(angle) * Rng.Range(50, reach), GoalKind.Wander);
      if (Rng.Chance(.25f)) Say(h, Rng.Pick(GameData.IdleLines));
    }

    static readonly string[] TowerLines = { "Bring down that tower!", "Those archers are first.", "Burn the watchtower!" };

    static void Go(Hero h, float x, float y, GoalKind kind, Entity about = null) => h.Goal = new Goal { X = Map.ClampX(x, 40), Y = Map.ClampY(y, 40), Kind = kind, About = about };

    /// <summary>Tries the things a hero might do outside town, in order. Each has a chance set by its class.</summary>
    bool Adventure(Hero h, Habits habits)
    {
      var k = h.Kingdom;
      if (Rng.Chance(habits.Lair * h.Personality.Hunt))
      {
        Lair best = null;
        float bestScore = 0, pow = Courage(h);
        foreach (var l in Lairs)
        {
          if (l.Dead || l.Type.Invulnerable || !k.Seen(l.X, l.Y) || h.Distance(l) > 800 + h.Level * 150) continue;
          float need = LairStrength(l, k);
          if (pow * (.8f + Nerve(h) * .4f) < need * Dread(h)) continue;
          int peers = 0;
          foreach (var o in Heroes) if (IsPeer(h, o) && (o.Foe == l || o.Goal?.About == l)) peers++;
          float score = (1 + pow / need) / (1 + h.Distance(l) / 400) * Maths.Pow(.4f, peers) * (IsTower(l) ? 1.8f : 1);
          if (score > bestScore) { bestScore = score; best = l; }
        }
        if (best != null)
        {
          if (h.Distance(best) < 380) h.Foe = best;
          else Go(h, best.X, best.Y, GoalKind.Lair, best);
          Rally(h);
          Say(h, IsTower(best) ? "That watchtower has to come down first." : "That " + best.Name + " looks poorly guarded.");
          return true;
        }
      }
      if (Rng.Chance(habits.Prey * h.Personality.Hunt))
      {
        float pow = Courage(h);
        var prey = Nearest(Monsters, h, 500 + h.Level * 90, m => !m.Turncoat && k.Seen(m.X, m.Y) && Time - k.LastSeen[Map.Tile(m.X, m.Y)] < 180 && GroupThreat(m, k) * Dread(h) <= pow * habits.PreyMax && GuardedBy(m, k) * Dread(h) <= pow * habits.PreyMax && !Covered(h, m)
          && !(habits.Loner && Lairs.Exists(l => !l.Dead && l.Distance(m) < l.Radius + 200)));
        if (prey != null)
        {
          if (h.Distance(prey) > 400) Go(h, prey.X, prey.Y, GoalKind.Explore, prey); else h.Foe = prey;
          Rally(h);
          Say(h, "Spotted something worth hunting.");
          return true;
        }
      }
      if (Rng.Chance(habits.Places * (1 + h.Personality.Roam / GameData.CommonHabits.Places)))
      {
        var place = BestPlace(h);
        if (place != null) { Go(h, place.X + Rng.Range(-10, 10), place.Y + place.Radius * .7f, GoalKind.Place, place); Say(h, place.Type.Says); return true; }
      }
      if (Rng.Chance(habits.Scout + h.Personality.Roam * Math.Min(1, habits.Scout / .5f)))
      {
        var spot = ScoutSpot(h, habits.Loner);
        if (spot != null) { Go(h, spot.Value.X, spot.Value.Y, GoalKind.Explore); Say(h, "What lies past those trees?"); return true; }
      }
      return false;
    }

    /// <summary>A walk past the edge of town. Someone leading a party always takes it on.</summary>
    bool Patrol(Hero h, Habits habits, bool leads)
    {
      if (!leads && !Rng.Chance(habits.Patrol * (1 + Nerve(h) * .25f + h.Personality.Roam - (h.Personality.Slow > 1 ? .2f : 0)))) return false;
      var spot = PatrolSpot(h);
      if (spot == null) return false;
      Go(h, spot.Value.X, spot.Value.Y, GoalKind.Explore);
      if (Rng.Chance(.2f)) Say(h, "Going on patrol.");
      return true;
    }

    /// <summary>The share of its health below which a hero goes home to rest.</summary>
    float RetreatsAt(Hero h) => .45f - Nerve(h) * .25f + h.Personality.Retreat + h.Class.Habits.Retreat - .04f * Math.Min(3, Allies(h, 120));

    bool TankFallsBack(Hero h)
    {
      if (h.Class.Key != "sword" && h.Class.Key != "stone") return false;
      if (h.Hp >= h.MaxHp * .3f) return h.DecidedToRetreat = false;
      if (h.DecidedToRetreat || h.NextRetreatRoll > Time) return h.DecidedToRetreat;
      h.NextRetreatRoll = Time + 1;
      return h.DecidedToRetreat = Rng.Chance(.4f);
    }

    void UpdateHero(Hero h, float dt)
    {
      h.Moving = false;
      h.Cooldown -= dt; h.ThinkIn -= dt; h.ThoughtFor -= dt; h.Flash -= dt;
      RefillMana(h, StatOf(h, "wis"), h.Foe != null || h.FearFor > 0 || Time - h.FoughtAt < 3, dt);
      if (h.Inside)
      {
        Cure(h);
        if (h.Tavern != null) { Drink(h, dt); return; }
        h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * RestHeal * dt);
        if (h.Hp < h.MaxHp) return;
        h.Mana = h.MaxMana;
        h.Inside = h.Retreating = h.DecidedToRetreat = h.RunsHome = false;
        Say(h, "Patched up. Back out there.");
        return;
      }
      Rot(h, dt);
      if (h.Dead) return;
      h.MightFor -= dt;
      if (h.Perks.Regen > 0) h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * h.Perks.Regen * dt);
      if (h.Flight != null) { Fly(h); return; }
      if (h.StoneUntil > 0) { Petrified(h); return; }
      if (h.StunnedUntil > Time) { if (h.Show != null) EndShow(h); return; }
      UpdateTwists(h, dt);
      if (h.Show != null) { Perform(h); return; }
      UpdateSignature(h, dt);
      if (h.Brawling != null && Brawl(h, dt)) return;

      var keep = h.Kingdom.Keep;
      if (h.Form == BeastForm.Stag) { RunAsStag(h, dt); return; }
      if (h.FearFor > 0 && Steady(h)) h.FearFor = 0;
      if (h.FearFor > 0)
      {
        h.FearFor -= dt;
        DrinkOnTheRun(h, dt);
        UseSkills(h, dt, onTheRun: true);
        float dx = h.X - h.FearX, dy = h.Y - h.FearY, d = Math.Max(1, MathF.Sqrt(dx * dx + dy * dy)), home = Math.Max(1, h.Distance(keep));
        if (d > 300) h.FearFor = 0;
        else Step(h, h.X + dx / d * 40 + (keep.X - h.X) / home * 30, h.Y + dy / d * 40 + (keep.Y - h.Y) / home * 30, h.Speed * 1.15f, dt);
        return;
      }
      bool tooHurt = !(Shining(h) && h.HpShare > .2f) && (h.Hp < h.MaxHp * RetreatsAt(h) || TankFallsBack(h));
      // it stands or runs, once: potions drunk before it turns away keep it in the fight, and one drunk on the run doesn't bring it back
      if (h.RunsHome || tooHurt && (h.Retreating || !DrinksToStand(h, h.Foe)))
      {
        var home = h.Home != null && h.Home.Standing ? h.Home : keep;
        h.Foe = null; h.Goal = null;
        if (!h.Retreating) { h.Retreating = true; Say(h, "Too hurt! Falling back."); }
        DrinkOnTheRun(h, dt);
        UseSkills(h, dt, onTheRun: true);
        if (h.Distance(home) >= home.Radius + 6) { Step(h, home.X, home.Y, h.Speed * 1.1f, dt); return; }
        h.Inside = true;
        h.X = home.X; h.Y = home.Y + home.Radius + 4;
        if (h.Gold >= 5) { h.Gold -= 5; home.Coffer += 5; TallyOf(h).HealingFees += 5; NoteCoffer(h.Kingdom, "Healing fees", 5); }
        return;
      }
      h.Retreating = false;

      if (h.Class.Heal > 0 && h.Form == BeastForm.None && (h.HealIn -= dt) <= 0 && CanHeal(h, HealsFree(h)) && HealAround(h)) { h.HealIn = 2.2f; SpendHeal(h, HealsFree(h)); }
      if (h.Foe != null && (h.Foe.Dead || h.Foe is Monster turned && turned.Turncoat || h.Distance(h.Foe) > 420 || Hostile(h.Kingdom, h.Foe) && (h.Foe is Unit gone && gone.Inside || h.Foe is Building b && b.Ruin))) h.Foe = null;
      if (h.Goal?.Kind is GoalKind.Shop or GoalKind.Tavern && !((Building)h.Goal.About).Standing) { h.Goal = null; h.ThinkIn = 0; } // destroyed on the way there
      if (h.ThinkIn <= 0) { h.ThinkIn = Rng.Range(1.2f, 2) * h.Personality.Slow; Think(h); if (h.FearFor > 0) return; }
      UseItems(h, dt);
      UseSkills(h, dt);
      if (h.Dead) return;
      if (h.Foe != null && h.Foe.Dead) h.Foe = null;
      if (h.Foe != null) { if (!OwnWay(h, dt)) Fight(h, h.Foe, h.Speed, dt); return; }
      if (h.Goal == null) return;
      if (h.Distance(h.Goal.X, h.Goal.Y) < 10 || h.Goal.Kind == GoalKind.Lair && h.Goal.About != null && h.Distance(h.Goal.About) < 140)
      {
        var goal = h.Goal;
        h.Goal = null;
        if (goal.Kind == GoalKind.Shop) Buy(h, (Building)goal.About, goal.Item);
        else if (goal.Kind == GoalKind.Lair && goal.About != null && !goal.About.Dead) h.Foe = goal.About;
        else if (goal.Kind == GoalKind.Tavern) EnterTavern(h, (Building)goal.About);
        else if (goal.Kind == GoalKind.Rob) Rob(h, goal);
        else if (goal.Kind == GoalKind.Place) Visit(h, (Place)goal.About);
      }
      else Step(h, h.Goal.X, h.Goal.Y, h.Speed * (h.Goal.Kind == GoalKind.Wander || h.Goal.Kind == GoalKind.Watch ? .7f : 1), dt);
    }

    /// <summary>False if nobody needs it.</summary>
    bool HealAround(Hero healer)
    {
      Hero worst = null;
      float lowest = healer.Foe != null ? .8f : .92f; // in a fight a scratch isn't worth an action
      foreach (var o in Heroes) if (Healable(healer, o) && o.HpShare < lowest) { lowest = o.HpShare; worst = o; }
      if (worst == null) return false;
      foreach (var o in Heroes)
      {
        if (o != worst && !(healer.Subclass?.HealsAll == true && Healable(healer, o) && o.Hp < o.MaxHp)) continue;
        float amount = HealFor(healer, o);
        NoteHealing(healer, o, amount);
        Soothe(healer, o, amount);
        o.Hp = Math.Min(o.MaxHp, o.Hp + amount);
        Warm(o, healer, 1.5f); Warm(healer, o, .3f);
        Float(o.X, o.Y - 22, "+" + amount, "#8fd06a");
        if (o != healer) Link(healer, o, "#9fe07a");
      }
      GainXp(healer, 3, why: "Healing");
      return true;
    }

    /// <summary>Nobody heals a bitter enemy.</summary>
    bool Healable(Hero healer, Hero o) => !o.Dead && !o.Inside && Friendly(o.Kingdom, healer.Kingdom) && o.Distance(healer) < 140 && (o == healer || Feeling(healer, o) > -50);
  }
}
