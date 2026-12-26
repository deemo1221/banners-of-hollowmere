using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The big attacks on the town. One clock runs for the whole map, and an attack is as large as the heroes it should take to beat it.
  public sealed partial class World
  {
    /// <summary>Monsters and attacks stop getting stronger then.</summary>
    public const float GrowthEnds = 1800;
    const float AttackWarning = 60, AttackStep = 300, DisasterWatch = 180, LongestWait = 120, StillFighting = .25f;
    const int DisasterHeroes = 4, LargestAttack = 40;
    /// <summary>Heroes a town attack takes to beat, at the start and then every five minutes.</summary>
    static readonly float[] AttackHeroes = { 0, 2, 4, 8, 10, 12, 12 }, ForestHeroes = { 0, 0, 4, 5, 6, 6.5f, 7 };

    /// <summary>Seconds until the next town attack. Below 0 until the first one is planned.</summary>
    float attackIn = -1;
    bool attackWarned;
    /// <summary>Who marched in the last town attack, when, and how many heroes lived and had fallen by then. AttackAt is 0 once nobody looks for a disaster any more.</summary>
    readonly List<Monster> attackers = new List<Monster>();
    float attackAt, attackWaits;
    int heroesThen, fallenThen, townAttacks;

    /// <summary>The time that counts for how strong monsters are.</summary>
    float GrowthTime => Math.Min(Time, GrowthEnds);
    /// <summary>Gloomweald sends fewer and smaller attacks: it is about exploring in parties.</summary>
    bool QuietRegion => Region.Key == "gloom";
    float AttackGap() => QuietRegion ? Rng.Range(480, 720) : Rng.Range(240, 360);
    static bool SendsAttacks(Lair l) => l.Type.BigAttacks;

    /// <summary>How many heroes an attack sent now should take.</summary>
    float AttackSize()
    {
      var sizes = QuietRegion ? ForestHeroes : AttackHeroes;
      float at = GrowthTime / AttackStep;
      int step = Math.Min(sizes.Length - 2, (int)at);
      return Math.Max(1, sizes[step] + (sizes[step + 1] - sizes[step]) * (at - step));
    }

    /// <summary>The nearest lair that can attack this town, or null once they are all destroyed.</summary>
    Lair AttackerOf(Kingdom k) => k.Lost ? null : Nearest(Lairs, k.Keep, 1e9f, l => SendsAttacks(l) && l.CalmUntil <= Time && NearestRealm(l.X, l.Y) == k);

    void UpdateAttacks(float dt)
    {
      if (!Lairs.Exists(SendsAttacks)) return; // the last one has fallen, so the big attacks are over
      if (attackIn < 0) attackIn = AttackGap();
      WatchForDisaster();
      attackIn = Math.Max(0, attackIn - dt);
      if (!attackWarned && attackIn <= AttackWarning) { attackWarned = true; WarnOfAttack(); }
      if (attackIn > 0 || LastAttackGoesOn()) return;
      attackIn = AttackGap();
      attackWarned = false;
      attackers.Clear();
      attackAt = Time;
      townAttacks++;
      heroesThen = Heroes.FindAll(h => !h.Dead).Count;
      fallenThen = Fallen();
      if (LeaderMarches()) return;
      foreach (var k in Kingdoms) if (AttackerOf(k) is Lair l) SendAttack(l, k);
    }

    void WarnOfAttack()
    {
      foreach (var k in Kingdoms)
        if (AttackerOf(k) is Lair l)
          Announce(k, "Drums in the distance: " + (k.Seen(l.X, l.Y) ? "the " + l.Name : "a hidden lair") + " is about to attack. You have about a minute.", "An attack is coming in a minute!");
    }

    int Fallen()
    {
      int fallen = 0;
      foreach (var k in Kingdoms) fallen += k.HeroesFallen;
      return fallen;
    }

    /// <summary>After losing half its heroes, and at least four, a town gets a little more time.</summary>
    void WatchForDisaster()
    {
      if (attackAt == 0) return;
      if (Time > attackAt + DisasterWatch) attackAt = 0;
      else if (Fallen() - fallenThen >= Math.Max(DisasterHeroes, heroesThen / 2f)) { attackAt = 0; attackIn += Rng.Range(45, 90); }
    }

    /// <summary>Attacks don't overlap, but one that drags on can't hold up the next for long.</summary>
    bool LastAttackGoesOn()
    {
      if (attackers.Count == 0 || attackWaits >= LongestWait) { attackWaits = 0; return false; }
      int left = attackers.FindAll(m => !m.Dead && m.Raiding).Count;
      if (left <= attackers.Count * StillFighting) { attackWaits = 0; return false; }
      attackWaits += TickLength;
      return true;
    }

    /// <summary>Sends whoever is at home, and more who were waiting inside, until they take as many heroes as they should.</summary>
    void SendAttack(Lair l, Kingdom k)
    {
      float size = AttackSize(), sent = 0;
      var home = Monsters.FindAll(m => AtLair(m, l));
      var party = new List<Monster>();
      void Join(Monster m) { party.Add(m); sent += m.Type.HeroesNeeded; }

      string leads = l.Type.Key == "warren" ? "chief" : l.Type.Key == "rift" ? "fiend" : "mother";
      var leader = home.Find(m => m.Type.Leader);
      if (leader == null && size >= 3) Become(leader = home.Count > 0 ? Strongest(home) : SpawnMonster(l), GameData.Monsters[leads]);
      if (leader != null) { home.Remove(leader); Join(leader); }
      foreach (var m in home) if (sent + m.Type.HeroesNeeded / 2 < size && MayJoin(m, party, size)) Join(m);
      while (party.Count == 0 || sent < size && party.Count < LargestAttack) { var next = SpawnMonster(l); Join(MayGrow(next, party, size) ? GrowUp(next) : next); }

      if (IsVillage(l) && leader != null && l.Warband == null) { l.Warband = new Warband { Leader = leader }; March(l, party); }
      else foreach (var m in party) Raid(m);
      attackers.AddRange(party);
      NoteAttack(l.Type.Key);
      string where = k.Seen(l.X, l.Y) ? "the " + l.Name : "a hidden lair";
      if (l.Type.Key == "warren") Announce(k, "A gnarling warband of " + party.Count + " marches out of " + where + "!", "A gnarling warband marches on Hollowmere!");
      else if (l.Type.Key == "rift") Announce(k, "The ground erupts: " + party.Count + " demons pour out of " + where + " to burn your guilds and shops!", "An Ember Rift erupts! Demons are coming to sack Hollowmere!");
      else Announce(k, "A brood of " + party.Count + " spiders swarms out of " + where + " toward your town!", "Spiders are swarming to your town!");
    }

    /// <summary>Most goblins and a third of the demons and spiders that are old enough have already evolved by the time they march. Only goblins never add a second leader.</summary>
    Monster GrowUp(Monster m)
    {
      var t = m.Type;
      if (t.EvolvesTo == null || t.Leader || m.Level < t.EvolveLevel) return m;
      if (IsGnarling(m) ? !GameData.Monsters[t.EvolvesTo].Leader && Rng.Chance(.75f) : Rng.Chance(.35f)) Become(m, GameData.Monsters[t.EvolvesTo]);
      return m;
    }
  }
}
