using System;

namespace Hollowmere.Sim
{
  // Loyalty, a hidden number. Heroes with little of it drink their gold away at the Tavern, and disloyal Thieves rob their own town.
  public sealed partial class World
  {
    const float LoyaltyDrifts = .3f, AidLoyalty = .03f, StatueLoyalty = .05f, StatuesMost = .3f;
    const int FirstTavern = 10, HousesPerTavern = 25, MostTaverns = 3, RobMin = 20;
    public const int RobMost = 200;

    /// <summary>0 to 1: how they were hired, how you have treated them since, and the Statues of the Crown.</summary>
    float Loyalty(Hero h)
    {
      int statues = 0;
      foreach (var b in Buildings) if (b.Kingdom == h.Kingdom && b.Type.Key == "statue" && b.Standing) statues++;
      return Clamp(h.LoyaltyBase + h.LoyaltyDrift + Math.Min(StatuesMost, StatueLoyalty * statues), 0, 1);
    }

    static void ChangeLoyalty(Hero h, float by) => h.LoyaltyDrift = Clamp(h.LoyaltyDrift + by, -LoyaltyDrifts, LoyaltyDrifts);

    /// <summary>A god power that helps a hero makes them more loyal.</summary>
    static void Thank(Hero h, float times = 1) => ChangeLoyalty(h, AidLoyalty * times);

    /// <summary>Loyalty rises while you keep posting bounties and falls while there are none.</summary>
    void UpdateLoyalty(Kingdom k, float dt)
    {
      k.BountyFlow *= Maths.Exp(-dt / 180);
      if ((k.LoyaltyIn -= dt) > 0) return;
      k.LoyaltyIn = 10;
      float by = k.BountyFlow >= 300 ? .006f : k.BountyFlow >= 120 ? .003f : k.BountyFlow < 40 && !Bounties.Exists(b => b.Kingdom == k && !b.Done) ? -.003f : 0;
      if (by != 0) foreach (var h in Heroes) if (h.Kingdom == k && !h.Dead) ChangeLoyalty(h, by);
    }

    // ---------- the Tavern ----------

    void OpenTavern(Kingdom k)
    {
      int houses = 0, taverns = 0;
      foreach (var b in Buildings) if (b.Kingdom == k && !b.Dead) { if (b.Type.Key == "house") houses++; else if (b.Type.Key == "tavern") taverns++; }
      if (houses < FirstTavern || taverns >= Math.Min(MostTaverns, 1 + (houses - FirstTavern) / HousesPerTavern) || SpawnHouse(k, "tavern") == null) return;
      Log(k, "A Tavern opens its doors. Heroes will drink their gold away there.");
      Toast(k, "A Tavern has opened in town.");
    }

    bool GoDrinking(Hero h)
    {
      if (h.Gold < 15 || h.DrinkAgainAt > Time || h.HpShare < .5f || h.Party != null || h.Following != null) return false;
      if (!Rng.Chance(.08f * (.25f + 2.25f * (1 - Loyalty(h))) * h.Class.Habits.Tavern)) return false;
      var tavern = Nearest(Buildings, h, 900, b => b.Kingdom == h.Kingdom && b.Type.Key == "tavern" && b.Standing);
      if (tavern == null) return false;
      h.DrinkAgainAt = Time + Rng.Range(45, 90);
      Go(h, tavern.X, tavern.Y + tavern.Radius, GoalKind.Tavern, tavern);
      Say(h, Rng.Pick(DrinkLines));
      return true;
    }
    static readonly string[] DrinkLines = { "I could use a drink.", "First round is on me!", "The hunt can wait. Ale cannot.", "Off to the tavern.", "Just one drink." };

    void EnterTavern(Hero h, Building tavern)
    {
      if (!tavern.Standing || h.Distance(tavern) > tavern.Radius + 30) return;
      h.Inside = true;
      h.Tavern = tavern;
      h.DrinkLeft = h.DrinkTime = Rng.Range(8, 14);
      h.X = tavern.X; h.Y = tavern.Y + tavern.Radius + 4;
      h.Foe = null; h.Bounty = null;
    }

    /// <summary>A visit heals 15% in all and costs a good part of the purse. 30% of that is there for the tax collectors, the rest is gone.</summary>
    void Drink(Hero h, float dt)
    {
      var tavern = h.Tavern;
      h.Hp = Math.Min(h.MaxHp, h.Hp + h.MaxHp * .15f * dt / h.DrinkTime);
      if ((h.DrinkLeft -= dt) > 0 && tavern.Standing) return;
      float spent = Math.Min(h.Gold, MathF.Round(Rng.Range(.25f, .5f) * h.Gold + Rng.Range(4, 10)));
      h.Gold -= spent;
      h.Drank += spent;
      TallyOf(h).Drank += spent;
      if (tavern.Standing) { float kept = MathF.Round(spent * .3f); tavern.Coffer += kept; NoteCoffer(h.Kingdom, "Tavern", kept); }
      h.Inside = false;
      h.Tavern = null;
      Say(h, Rng.Pick(HicLines));
      Float(h.X, h.Y - 30, "-" + spent + " gold", "#e8b94a");
    }
    static readonly string[] HicLines = { "Ahh. Back to work.", "Worth every coin.", "Where did my purse go?", "Hic." };

    // ---------- robbery ----------

    /// <summary>A disloyal Thief may empty a coffer or lift a tax collector's purse.</summary>
    bool GoRobbing(Hero h)
    {
      if (h.Class.Key != "thief" || h.RobAgainAt > Time || h.HpShare < .5f || h.Party != null || h.Following != null) return false;
      if (!Rng.Chance(.06f * (1 - Loyalty(h)) * 2 * h.Personality.Greed)) return false;
      Entity mark = null;
      float best = 0;
      foreach (var b in Buildings) if (b.Kingdom == h.Kingdom && b.Standing && b != h.Kingdom.Keep && b != h.Home) Consider(b, b.Coffer, 1);
      foreach (var c in Townsfolk) if (c.Kingdom == h.Kingdom && !c.Dead && c.Role == TownRole.Collector) Consider(c, c.Carrying, 1.2f);
      if (mark == null) return false;
      h.RobAgainAt = Time + Rng.Range(90, 150);
      Go(h, mark.X, mark.Y + (mark is Building ? mark.Radius : 0), GoalKind.Rob, mark);
      Say(h, Rng.Pick(RobLines));
      return true;

      void Consider(Entity e, float gold, float worth)
      {
        float far = h.Distance(e), score = gold * worth / (1 + far / 300);
        if (gold < RobMin || far > 800 || score <= best) return;
        best = score; mark = e;
      }
    }
    static readonly string[] RobLines = { "Nobody will miss a few coins.", "Time to collect my own taxes.", "Easy pickings.", "The Crown can spare it." };

    /// <summary>Takes 20 to 40 percent. Loyal heroes who see it think less of the Thief.</summary>
    void Rob(Hero h, Goal goal)
    {
      var mark = goal.About;
      if (mark.Dead || mark is Building ruin && !ruin.Standing) return;
      if (h.Distance(mark) > mark.Radius + (mark is Building ? 24 : 14))
      {
        if (goal.Tries >= 6 || !(mark is Townsman)) return;
        Go(h, mark.X, mark.Y, GoalKind.Rob, mark);
        h.Goal.Tries = goal.Tries + 1;
        return;
      }
      float share = Rng.Range(.2f, .4f);
      int gold;
      if (mark is Building b) { gold = Math.Min(RobMost, (int)(b.Coffer * share)); b.Coffer -= gold; }
      else { var c = (Townsman)mark; gold = Math.Min(RobMost, (int)(c.Carrying * share)); c.Carrying -= gold; }
      if (gold <= 0) return;
      h.Gold += gold;
      h.Stolen += gold;
      Add(TallyOf(h).Gold, "Robbery", gold);
      Add(h.Kingdom.Ledger.GoldLost, "Robbed", gold);
      Record("robbery", h.Kingdom)?.With("id", h.Id).With("from", mark is Building ? mark.Name : "Tax collector").With("gold", gold).Write();
      Log(h.Kingdom, h.Name + " robbed the " + (mark is Building ? mark.Name : "tax collector " + mark.Name) + " of " + gold + " gold.");
      Float(mark.X, mark.Y - mark.Radius - 14, "-" + gold + " stolen", "#ff8f7a");
      Say(h, "Mine now.");
      foreach (var o in Heroes)
      {
        if (o == h || o.Dead || o.Inside || o.Kingdom != h.Kingdom || o.Distance(h) > 220) continue;
        float loyal = Loyalty(o);
        if (loyal < .6f) continue;
        Warm(o, h, -MathF.Round(10 + 40 * (loyal - .6f) / .4f));
        if (Rng.Chance(.6f)) Say(o, "I saw that, " + First(h) + ".");
      }
    }
  }
}
