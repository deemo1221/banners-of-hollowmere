using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  /// <summary>One moment in the graph of defence and attack.</summary>
  public struct WatchPoint { public float At, Defence, Attack; }

  /// <summary>How the strength of one kingdom's heroes and of the monsters is spread out, and how it was all game long. Only the read-out behind the M key shows it.</summary>
  public sealed class TownWatch
  {
    /// <summary>Heroes. All = Away + Resting + Ready, and Idle is the part of Ready with nothing to do.</summary>
    public float All, Away, Resting, Ready, Idle, GuardsAndTowers;
    /// <summary>Monsters. AtBuildings + OnTheWay + Rivals is the strength attacking the town. Rivals are other players' heroes.</summary>
    public float Monsters, AtBuildings, OnTheWay, Hunting, Rivals;

    /// <summary>One point for every Step seconds, with the average defence and the highest attack in that time, so short raids stay visible.</summary>
    public readonly List<WatchPoint> History = new List<WatchPoint>();
    public const int MostPoints = 600;
    float step = 2, since = -1, defenceSum, highestAttack;
    int looks;

    internal void Remember(float now, float defence, float attack)
    {
      if (since < 0) since = now;
      looks++;
      defenceSum += defence;
      highestAttack = Math.Max(highestAttack, attack);
      if (now - since < step - .01f) return;
      History.Add(new WatchPoint { At = now, Defence = defenceSum / looks, Attack = highestAttack });
      since = now; defenceSum = highestAttack = looks = 0;
      if (History.Count >= MostPoints) Thin();
    }

    /// <summary>Merges neighbours when the graph is full, so it always covers the whole game.</summary>
    void Thin()
    {
      for (int i = 0; i + 1 < History.Count; i += 2)
      {
        WatchPoint a = History[i], b = History[i + 1];
        History[i / 2] = new WatchPoint { At = b.At, Defence = (a.Defence + b.Defence) / 2, Attack = Math.Max(a.Attack, b.Attack) };
      }
      History.RemoveRange(History.Count / 2, History.Count - History.Count / 2);
      step *= 2;
    }
  }

  public enum TownBalance { Even, TooFewHome, TooManyIdle }

  /// <summary>One kind of attack: how many were sent, and the seconds until the next one can go. 0 means it is due, and null that it keeps no clock.</summary>
  public struct AttackPlan { public string Name; public int Sent; public float? Next; }

  // What the read-out behind the M key shows. Like the tallies, it only watches: nothing in here may roll dice or change the game.
  public sealed partial class World
  {
    const string WarLeaderArmy = "warlord", SpiderHunt = "nesthunt";
    const float IdleMost = .3f;
    static readonly (string key, string name)[] AttackNames =
    {
      ("warren", "Goblin warband"), (WarLeaderArmy, "War Leader army"), ("mire", "Bog hulk raid"), ("den", "Troll raid"), ("spire", "Blizzard"),
      ("cairn", "Ash storm"), ("rift", "Imp eruption"), ("nest", "Spider swarm"), (SpiderHunt, "Spider hunting party"), ("grate", "Rat swarm"), ("hgrave", "Undead rising")
    };

    /// <summary>Attacks sent so far, by the kind of lair that sent them.</summary>
    readonly Dictionary<string, int> attacksSent = new Dictionary<string, int>();
    void NoteAttack(string from) => Add(attacksSent, from);

    /// <summary>How much faster than at the start lairs spawn.</summary>
    public float LairSpeed => Difficulty;

    /// <summary>Runs right after MeasureDefence and splits up the same numbers.</summary>
    void WatchTown(Kingdom k)
    {
      var w = k.Watch;
      w.All = w.Away = w.Resting = w.Ready = w.Idle = 0;
      foreach (var h in Heroes)
      {
        if (h.Dead || h.Kingdom != k) continue;
        float s = StrengthOf(h);
        w.All += s;
        if (!AtHome(h)) w.Away += s;
        else if (!Fit(h)) w.Resting += s;
        else { w.Ready += s; if (IsIdle(h)) w.Idle += s; }
      }
      w.GuardsAndTowers = Math.Max(0, k.Defence - w.Ready);

      w.Monsters = w.AtBuildings = w.OnTheWay = w.Hunting = 0;
      foreach (var m in Monsters)
      {
        if (m.Dead) continue;
        float s = m.Threat * m.HpShare;
        w.Monsters += s;
        if (Kingdoms.Count > 1 && NearestRealm(m.X, m.Y) != k) continue;
        bool raider = m.Raiding || m.Hunting != null;
        if ((raider || m.Home?.Type.Town == true || m.HauntFor > 0 || m.Foe != null) && NearBuilding(m.X, m.Y, NearTown)) w.AtBuildings += s;
        else if (raider) w.OnTheWay += s;
        else if (m.HauntFor > 0) w.Hunting += s;
      }
      w.Rivals = Rivalry ? Math.Max(0, k.Attack - w.AtBuildings - w.OnTheWay) : 0;
      w.Remember(Time, k.Defence, k.Attack);
    }

    /// <summary>No fight, bounty, friend or party to follow, and no errand or walk that leads out of town.</summary>
    bool IsIdle(Hero h) =>
      h.Foe == null && h.Bounty == null && h.Following == null && h.Brawling == null && !Follows(h) && (h.Goal == null || h.Goal.Kind == GoalKind.Wander && NearBuilding(h.Goal.X, h.Goal.Y, NearTown));

    /// <summary>Too few defenders for the attack, or many idle heroes who could leave without the defence dropping too low.</summary>
    public static TownBalance BalanceOf(Kingdom k)
    {
      if (k.Defence < k.DefenceWanted) return TownBalance.TooFewHome;
      return Math.Min(k.Defence - k.DefenceWanted, k.Watch.Idle) > IdleMost * k.Watch.All ? TownBalance.TooManyIdle : TownBalance.Even;
    }

    /// <summary>The next town attack, and every kind of attack that a lair on the map can send or that was sent before.</summary>
    public List<AttackPlan> AttackPlans()
    {
      var plans = new List<AttackPlan>();
      plans.Add(new AttackPlan { Name = "Town attack", Sent = townAttacks, Next = Kingdoms.Exists(k => AttackerOf(k) != null) ? Math.Max(0, attackIn) : (float?)null });
      foreach (var (key, name) in AttackNames)
      {
        attacksSent.TryGetValue(key, out int sent);
        var lairs = Lairs.FindAll(l => !l.Dead && l.Type.Key == (key == SpiderHunt ? "nest" : key));
        if (lairs.Count == 0 && sent == 0) continue;
        float? next = null;
        if (key == SpiderHunt || !lairs.Exists(SendsAttacks)) foreach (var l in lairs) next = Math.Min(next ?? float.MaxValue, AttackIn(l)); // town attacks share one clock
        plans.Add(new AttackPlan { Name = name, Sent = sent, Next = next });
      }
      return plans;
    }

    float AttackIn(Lair l)
    {
      if (l.CalmUntil > Time) return l.CalmUntil - Time + Math.Max(l.EventIn, 5); // its clock stands still until then
      return l.EventIn <= 5 && StillGathering(l) ? 0 : Math.Max(0, l.EventIn);
    }

    /// <summary>Too few at home, so it looks again every 5 seconds.</summary>
    bool StillGathering(Lair l)
    {
      int needed = l.Type.Key == "grate" ? l.Type.Cap : 0;
      return needed > 0 && Monsters.FindAll(m => AtLair(m, l)).Count < needed;
    }
  }
}
