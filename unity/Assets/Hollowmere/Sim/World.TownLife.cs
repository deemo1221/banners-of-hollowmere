using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  // Life in town: decorations the townsfolk put up, villagers out with a little gold, and the graves of fallen heroes.
  public sealed partial class World
  {
    const float VillagerSpeed = 34, VillagerFlees = 110, StrollReach = 220;
    const int VillagerGold = 10, HousesPerVillager = 8, MostVillagers = 5;
    const float GraveStrength = .6f;
    const int GravesToRise = 5;
    /// <summary>How many heroes one graveyard holds.</summary>
    public const int GravesPerYard = 20;

    // ---------- decorations ----------

    /// <summary>Puts up one of the decoration the town is shortest of for its number of houses.</summary>
    void Decorate(Kingdom k, float dt)
    {
      if ((k.DecorateIn -= dt) > 0) return;
      k.DecorateIn = Rng.Range(18, 28);
      int houses = Buildings.FindAll(b => b.Kingdom == k && !b.Dead && b.Type.Key == "house").Count;
      string scarcest = null;
      float worst = 0;
      foreach (var pair in GameData.Decorations)
      {
        var plan = pair.Value;
        if (houses < plan.FirstAt) continue;
        float want = Math.Min(plan.Most, 1 + (houses - plan.FirstAt) / plan.OneMorePer), have = Buildings.FindAll(b => b.Kingdom == k && !b.Dead && b.Type.Key == pair.Key).Count;
        if ((want - have) / want > worst) { worst = (want - have) / want; scarcest = pair.Key; }
      }
      if (scarcest != null && SpawnHouse(k, scarcest, GameData.Decorations[scarcest].AtTheEdge) is Building added) Log(k, "The townsfolk have put up a " + added.Name + ".");
    }

    // ---------- villagers ----------

    /// <summary>Now and then somebody leaves home, strolls around town and brings a little gold to a building.</summary>
    void SendVillagers(Kingdom k, float dt)
    {
      if ((k.StrollIn -= dt) > 0) return;
      k.StrollIn = Rng.Range(8, 16);
      var homes = Buildings.FindAll(b => b.Kingdom == k && b.Type.Key == "house" && b.Standing);
      int abroad = Townsfolk.FindAll(t => t.Kingdom == k && !t.Dead && t.Role == TownRole.Villager).Count;
      if (homes.Count == 0 || abroad >= Math.Min(MostVillagers, 1 + homes.Count / HousesPerVillager)) return;
      var home = Rng.Pick(homes);
      Townsfolk.Add(new Townsman
      {
        Id = nextId++, Kingdom = k, Role = TownRole.Villager, Home = home, Job = ErrandFor(home), FirstName = Rng.Pick(GameData.FirstNames), X = home.X - home.Radius * .45f, Y = home.Y + home.Radius * .55f,
        Radius = 6, Hp = 30, MaxHp = 30, Range = 8, Speed = VillagerSpeed, Carrying = VillagerGold, Stops = 5 + Rng.Below(11)
      });
    }

    /// <summary>A guild, shop, temple, tower or tavern, more often a near one. The Keep if there is none.</summary>
    Building ErrandFor(Entity from)
    {
      Building best = null;
      float bestScore = -1;
      foreach (var b in Buildings)
      {
        if (b.Kingdom != from.Kingdom || !b.Standing || b.Type.Key == "house" || b.Type.Key == "keep" || b.Type.Decoration) continue;
        float score = Rng.Value() / (1 + from.Distance(b) / 400);
        if (score > bestScore) { bestScore = score; best = b; }
      }
      return best ?? from.Kingdom.Keep;
    }

    void UpdateVillager(Townsman v, float dt)
    {
      var keep = v.Kingdom.Keep;
      var threat = Nearest(Monsters, v, VillagerFlees);
      if (threat != null) v.ScaredFor = 2;
      if (v.ScaredFor > 0)
      {
        v.ScaredFor -= dt;
        float d = threat == null ? 1 : Math.Max(1, v.Distance(threat));
        if (threat == null) Step(v, keep.X, keep.Y + keep.Radius, VillagerSpeed * 1.8f, dt);
        else Step(v, v.X + (v.X - threat.X) / d * 40, v.Y + (v.Y - threat.Y) / d * 40, VillagerSpeed * 1.8f, dt);
        return;
      }
      if (v.Job == null || !v.Job.Standing) v.Job = ErrandFor(v);
      if (v.Stops > 0) { Stroll(v, dt); return; }
      if (v.Distance(v.Job) >= v.Job.Radius + 8) { Step(v, v.Job.X, v.Job.Y + v.Job.Radius * .6f, VillagerSpeed, dt); return; }
      v.Job.Coffer += v.Carrying;
      NoteCoffer(v.Kingdom, "Villagers", v.Carrying);
      Float(v.X, v.Y - 24, "+" + v.Carrying, "#e8b94a");
      Puff(v.X, v.Y);
      v.Dead = true; // indoors again
    }

    void Stroll(Townsman v, float dt)
    {
      if (v.WaitFor > 0) { v.WaitFor -= dt; return; }
      if (v.Goal == null)
      {
        var near = Buildings.FindAll(b => b.Standing && b != v.Home && b.Distance(v) < StrollReach);
        var to = near.Count > 0 ? Rng.Pick(near) : v.Home;
        float a = Rng.Range(0, MathF.PI * 2), d = to.Radius + Rng.Range(10, 30);
        v.Goal = new Point(to.X + Maths.Cos(a) * d, to.Y + Math.Abs(Maths.Sin(a)) * d * .8f + 4);
      }
      if (v.Distance(v.Goal.Value) >= 6) { Step(v, v.Goal.Value.X, v.Goal.Value.Y, VillagerSpeed * .8f, dt); return; }
      v.Goal = null;
      v.Stops--;
      v.WaitFor = Rng.Range(1, 8);
    }

    // ---------- graves ----------

    /// <summary>The fifth death raises a graveyard, which takes in everyone who fell before. Each one holds 20, then another appears.</summary>
    void Bury(Hero h)
    {
      var k = h.Kingdom;
      k.Unburied.Add(new Grave { Name = h.Name, Title = h.Title, Level = h.Level, Day = Day, Cause = h.Fate, X = h.X, Y = h.Y });
      var yard = Lairs.Find(HasRoom);
      if (yard == null && k.HeroesFallen >= GravesToRise) yard = RaiseGraveyard(k);
      while (yard != null && k.Unburied.Count > 0 && HasRoom(yard)) { yard.Buried.Add(k.Unburied[0]); k.Unburied.RemoveAt(0); }
    }

    static bool HasRoom(Lair l) => l.Type.Key == "hgrave" && l.Buried.Count < GravesPerYard;

    static string CauseOf(Hero h, Entity killer)
    {
      switch (killer)
      {
        case null: return "Died of their wounds";
        case Monster m:
          string name = AOrAn(m.Name);
          if (m.Level == 1) return "Slain by " + name;
          return "Slain by " + (name.EndsWith(")") ? name.Substring(0, name.Length - 1) + ", " : name + " (") + "level " + m.Level + ")"; // a Fetchling (Thief, level 2)
        case Lair l: return "Slain by " + AOrAn(l.Name);
        case Hero rival when h.Kingdom != rival.Kingdom: return "Slain by " + rival.Name + " of " + rival.Kingdom.Name;
        case Hero rival: return "Killed by " + rival.Name + " in a feud";
        default: return "Died in battle";
      }
    }

    public static string AOrAn(string name) => ("AEIOU".IndexOf(name[0]) >= 0 ? "an " : "a ") + name;

    Lair RaiseGraveyard(Kingdom k)
    {
      for (int i = 0; i < 300; i++)
      {
        float a = Rng.Range(0, MathF.PI * 2), d = Rng.Range(240, 260 + i * 1.5f), x = k.Keep.X + Maths.Cos(a) * d, y = k.Keep.Y + Maths.Sin(a) * d * .8f;
        if (x < 80 || y < 80 || x > Map.Width - 80 || y > Map.Height - 80 || Buildings.Exists(b => b.Distance(x, y) < b.Radius + 50) || Lairs.Exists(l => l.Distance(x, y) < l.Radius + 80)) continue;
        var yard = AddLair("hgrave", x, y);
        k.Reveal(x, y, 3, Time);
        Log(k, "Too many heroes have died. A Heroes' Graveyard now stands at the edge of town, and the restless dead will rise from it.");
        Toast(k, "A Heroes' Graveyard has appeared. The dead will rise.");
        return yard;
      }
      return null;
    }
  }
}
