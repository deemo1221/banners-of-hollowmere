using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // The demons of Emberscar come to sack the town. Most of them burn the buildings that matter and hunt tax collectors, while the rest keep the heroes busy.
  public sealed partial class World
  {
    /// <summary>How long a building burns after a raiding demon's last hit, how far a demon goes for a tax collector, and how many heroes of an attack each Magma Fiend stands for.</summary>
    const float SackFire = 12, CollectorHunt = 260, HeroesPerFiend = 5;
    /// <summary>How often a demon that burns a building turns on a hero who hits it, each time it thinks. Others do so three times as often.</summary>
    const float BurnerTurns = .2f;
    /// <summary>One raiding demon in this many looks for heroes to fight. Every Magma Fiend does.</summary>
    const int DelayersIn = 3;
    /// <summary>Demons go for the Keep early only if they could bring it down in this many seconds and are stronger than the town's defenders.</summary>
    const float KeepFallsIn = 40;

    static bool IsFiend(Monster m) => m.Type.Key == "fiend";
    static bool Sacks(Monster m) => m.Raiding && m.Type.Behaviour == "arson";
    static bool Delays(Monster m) => IsFiend(m) || m.Id % DelayersIn == 0;

    /// <summary>A rift holds one Magma Fiend at a time, so imps wait their turn.</summary>
    bool MayBecomeFiend(Monster m) => m.Type.EvolvesTo != "fiend" || !Monsters.Exists(o => o != m && !o.Dead && !o.Raiding && IsFiend(o) && o.Home == m.Home);

    /// <summary>An attack brings one Magma Fiend for every five heroes it should take.</summary>
    static bool RoomForFiend(List<Monster> party, float size) => party.FindAll(IsFiend).Count < Math.Max(1, (int)(size / HeroesPerFiend));
    static bool MayJoin(Monster m, List<Monster> party, float size) => !IsFiend(m) || RoomForFiend(party, size);
    static bool MayGrow(Monster m, List<Monster> party, float size) => m.Type.EvolvesTo != "fiend" || RoomForFiend(party, size);

    void SackerThinks(Monster m, float notice)
    {
      var hero = Nearest(Heroes, m, Delays(m) ? notice * 1.5f : 60, h => Fair(m, h));
      if (hero != null) { m.Foe = hero; return; }
      var purse = Nearest(Townsfolk, m, CollectorHunt, t => t.Role == TownRole.Collector && Fair(m, t));
      m.Foe = purse ?? NearestPerson(m, Delays(m) ? notice : 60);
      if (m.Foe != null) return;
      if (m.Mark == null || !Burnable(m.Mark) || m.Mark.Type.Key == "keep") m.Mark = PickMark(m);
      if (m.Mark == null) return;
      if (m.Distance(m.Mark) < m.Mark.Radius + 120) m.Foe = m.Mark;
      else m.Goal = new Point(m.Mark.X, m.Mark.Y);
    }

    static bool Burnable(Building b) => !b.Dead && !b.Ruin;

    /// <summary>How much a building matters to the town: guilds most, then shops, temples and the Guild Hall, then towers. 0 for houses, decorations and the Keep.</summary>
    static float KeyWorth(Building b)
    {
      var t = b.Type;
      if (t.Key == "keep" || t.Key == "house" || t.Decoration) return 0;
      return t.Hero != null ? 3 : t.Shop || t.Key == "guildhall" || t.Key == "tavern" || t.Key == "shrine" ? 2 : 1;
    }

    /// <summary>The next building to burn. Demons spread out over the key buildings nearby, and leave the Keep for last unless they can bring it down.</summary>
    Building PickMark(Monster m)
    {
      var realm = NearestRealm(m.X, m.Y);
      if (realm == null || realm.Lost) return Nearest(Buildings, m, 1e9f, Burnable);
      if (Burnable(realm.Keep) && KeepCanFall(realm)) return realm.Keep;
      Building best = null;
      float bestScore = 0;
      foreach (var b in Buildings)
      {
        if (b.Kingdom != realm || !Burnable(b)) continue;
        float worth = KeyWorth(b);
        if (worth == 0) continue;
        int others = 0;
        foreach (var o in Monsters) if (o != m && !o.Dead && o.Mark == b) others++;
        float score = worth / (1 + m.Distance(b) / 300) / (1 + others / 5f);
        if (score > bestScore) { bestScore = score; best = b; }
      }
      return best ?? (Burnable(realm.Keep) ? realm.Keep : Nearest(Buildings, m, 1e9f, Burnable));
    }

    bool KeepCanFall(Kingdom k)
    {
      float damage = 0, strength = 0;
      foreach (var m in Monsters)
      {
        if (m.Dead || !Sacks(m) || m.Distance(k.Keep) > 700) continue;
        damage += DamageOf(m) / Math.Max(.1f, m.AttackEvery);
        strength += m.Threat * m.HpShare;
      }
      return damage * KeepFallsIn > k.Keep.Hp && strength > k.Defence;
    }
  }
}
