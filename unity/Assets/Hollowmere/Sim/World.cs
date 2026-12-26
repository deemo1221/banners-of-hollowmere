using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  /// <summary>One game of Hollowmere: everything on the map and the rules that move it. It knows nothing about Unity.</summary>
  public sealed partial class World
  {
    public const float TickLength = 1f / 30f;

    public readonly MatchSetup Setup;
    public readonly Region Region;
    public readonly Rng Rng;
    public float Time;
    public bool Over, Won;

    /// <summary>One for each player, in player order.</summary>
    public readonly List<Kingdom> Kingdoms = new List<Kingdom>();
    public readonly List<Building> Buildings = new List<Building>();
    public readonly List<Hero> Heroes = new List<Hero>();
    public readonly List<Townsman> Townsfolk = new List<Townsman>();
    public readonly List<Monster> Monsters = new List<Monster>();
    public readonly List<Lair> Lairs = new List<Lair>();
    public readonly List<Projectile> Projectiles = new List<Projectile>();
    public readonly List<Bounty> Bounties = new List<Bounty>();
    /// <summary>What happened since the screen last looked. The screen empties it.</summary>
    [NonSerialized] public readonly List<GameEvent> Events = new List<GameEvent>();

    readonly Queue<Command> commands = new Queue<Command>();
    int nextId = 1;
    bool farLairsWoke;

    /// <summary>For SaveGame, which fills in everything itself.</summary>
    World() { }

    public World(MatchSetup setup)
    {
      setup.Check();
      Setup = setup;
      Rng = new Rng(setup.Seed);
      Region = setup.Region == null ? Rng.Pick(GameData.Regions) : Array.Find(GameData.Regions, r => r.Key == setup.Region);
      if (Region == null) throw new ArgumentException("There is no region called " + setup.Region + ".");

      for (int i = 0; i < setup.Players; i++)
      {
        var kingdom = new Kingdom(i + 1) { Name = setup.NameOf(i) };
        var spot = KeepSpot(i, setup.Players);
        Kingdoms.Add(kingdom);
        kingdom.Keep = AddBuilding(kingdom, "keep", spot.X, spot.Y, true);
      }
      if (setup.Mode == MatchMode.Allied) foreach (var a in Kingdoms) foreach (var b in Kingdoms) if (a != b) a.Allies.Add(b);
      if (Kingdoms.Count == 1) PlaceLairs(); else PlaceLairsForAll();
      ScatterPlaces();
      foreach (var kingdom in Kingdoms)
      {
        kingdom.Reveal(kingdom.Keep.X, kingdom.Keep.Y, 12, 0);
        for (int i = 0; i < StartHouses; i++) SpawnHouse(kingdom);
        kingdom.HousesAdded = 0;
        foreach (var item in GameData.Items.Values) if (item.ResearchCost == 0) kingdom.Researched.Add(item.Key);
        Log(kingdom, "The banners rise over Hollowmere, in " + Region.Name + ".");
      }
    }

    public Kingdom KingdomOf(int player) => Kingdoms[player];
    public int Day => DayAt(Time);
    public static int DayAt(float time) => (int)(time / DayLength) + 1;
    /// <summary>Lairs breed monsters faster as the game goes on, for the first half hour.</summary>
    float Difficulty => 1 + GrowthTime / 420;

    public void Submit(Command command) => commands.Enqueue(command);

    public void Tick()
    {
      if (Over) return;
      const float dt = TickLength;
      while (commands.Count > 0) Obey(commands.Dequeue());
      Time += dt;
      UpdateNight();
      foreach (var b in Buildings.ToArray()) if (!b.Dead) UpdateBuilding(b, dt);
      foreach (var k in Kingdoms) if (!k.Lost) UpdateKingdom(k, dt);
      foreach (var t in Townsfolk.ToArray()) if (!t.Dead) UpdateTownsman(t, dt);
      foreach (var p in Pets.ToArray()) if (!p.Dead) UpdatePet(p, dt);
      foreach (var l in Lairs.ToArray()) if (!l.Dead) UpdateLair(l, dt);
      UpdateWarLeader(dt);
      UpdateAttacks(dt);
      UpdatePlaces(dt);
      UpdateBands();
      UpdateMusters();
      UpdateWanderers(dt);
      foreach (var h in Heroes.ToArray()) if (!h.Dead) UpdateHero(h, dt);
      foreach (var m in Monsters.ToArray()) if (!m.Dead) UpdateMonster(m, dt);
      foreach (var p in Projectiles.ToArray()) if (!p.Dead) UpdateProjectile(p, dt);
      UpdatePowers();
      UpdateGround();
      UpdateAuras();
      CheckScoutBounties();
      Separate(dt);
      RemoveDead();
      CountTime();
    }

    void RemoveDead()
    {
      Buildings.RemoveAll(e => e.Dead);
      Heroes.RemoveAll(e => e.Dead);
      Townsfolk.RemoveAll(e => e.Dead);
      Pets.RemoveAll(e => e.Dead);
      Corpses.RemoveAll(c => c.Until <= Time);
      Monsters.RemoveAll(e => e.Dead);
      Lairs.RemoveAll(e => e.Dead);
      Projectiles.RemoveAll(p => p.Dead);
      Bounties.RemoveAll(b => b.Done);
    }

    public Entity Find(int id)
    {
      foreach (var e in Buildings) if (e.Id == id) return e;
      foreach (var e in Heroes) if (e.Id == id) return e;
      foreach (var e in Monsters) if (e.Id == id) return e;
      foreach (var e in Lairs) if (e.Id == id) return e;
      foreach (var e in Places) if (e.Id == id) return e;
      foreach (var e in Townsfolk) if (e.Id == id) return e;
      foreach (var e in Pets) if (e.Id == id) return e;
      return null;
    }

    // ---------- lairs on the map ----------

    static readonly float[] FarRing = { 1850, 2300 };
    const float FarLairsCalm = 600;

    /// <summary>Each lair gets its own slice of the compass, so they ring the town instead of bunching on one side.</summary>
    void PlaceLairs()
    {
      int count = Region.Lairs.Length + Region.FarLairs.Length;
      float slice = MathF.PI * 2 / count, turn = Rng.Range(0, MathF.PI * 2);
      var order = new List<int>();
      for (int i = 0; i < count; i++) order.Insert(Rng.Below(order.Count + 1), i);
      for (int i = 0; i < count; i++)
      {
        bool far = i >= Region.Lairs.Length;
        var type = GameData.Lairs[far ? Region.FarLairs[i - Region.Lairs.Length] : Region.Lairs[i]];
        float min = far ? FarRing[0] : type.RingMin, max = far ? FarRing[1] : type.RingMax;
        for (int tries = 0; tries < 4000; tries++)
        {
          bool loose = tries >= 800;
          float shrink = Math.Max(.4f, 1 - tries / 400 * .08f);
          float angle = loose ? Rng.Range(0, MathF.PI * 2) : turn + order[i] * slice + Rng.Range(-.42f, .42f) * slice;
          float d = Rng.Range(min, max) * shrink;
          float x = Map.Width / 2 + Maths.Cos(angle) * d, y = Map.Height / 2 + Maths.Sin(angle) * d * (far ? .72f : 1);
          if (x < 150 || y < 150 || x > Map.Width - 150 || y > Map.Height - 150) continue;
          float gap = (loose ? 420 : 520) * shrink;
          if (Lairs.Exists(l => l.Distance(x, y) < gap)) continue;
          AddLair(type.Key, x, y).CalmUntil = far ? FarLairsCalm : 0;
          break;
        }
      }
    }

    // ---------- shared helpers ----------

    static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;

    static T Nearest<T>(List<T> list, Entity from, float reach, Predicate<T> ok = null) where T : Entity
    {
      T best = null;
      foreach (var e in list)
      {
        if (e.Dead || ReferenceEquals(e, from)) continue;
        float d = e.Distance(from) - e.Radius;
        if (d < reach && (ok == null || ok(e))) { reach = d; best = e; }
      }
      return best;
    }

    bool NearBuilding(float x, float y, float reach) => Buildings.Exists(b => !b.Dead && b.Distance(x, y) < b.Radius + reach);

    void Step(Unit u, float x, float y, float speed, float dt)
    {
      speed *= (1 - u.Feels(EffectKind.Chill, Time)) * (1 - .7f * u.Feels(EffectKind.Rapt, Time));
      if (u is Hero h) speed *= Stride(h);
      if (Dark > 0 && u is Monster m) speed *= InTheDark(NightOf(m).Speed);
      float dx = x - u.X, dy = y - u.Y, d = MathF.Sqrt(dx * dx + dy * dy);
      if (d < 1) return;
      float move = Math.Min(d, speed * dt);
      u.X = Map.ClampX(u.X + dx / d * move, 10);
      u.Y = Map.ClampY(u.Y + dy / d * move, 10);
      u.Facing = dx < 0 ? -1 : 1;
      u.Walked += dt;
      u.Moving = true;
    }

    /// <summary>Pushes units that stand on top of each other apart. Big monsters give way less.</summary>
    void Separate(float dt)
    {
      moving.Clear();
      foreach (var h in Heroes) if (!h.Dead && !h.Inside) moving.Add(h);
      foreach (var m in Monsters) if (!m.Dead) moving.Add(m);
      foreach (var t in Townsfolk) if (!t.Dead) moving.Add(t);
      foreach (var p in Pets) if (!p.Dead) moving.Add(p);
      moving.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Id.CompareTo(b.Id));
      float strength = Math.Min(1, dt * 10);
      for (int i = 0; i < moving.Count; i++)
        for (int j = i + 1; j < moving.Count; j++)
        {
          Unit a = moving[i], b = moving[j];
          float dx = b.X - a.X, dy = b.Y - a.Y;
          if (dx > 50) break;
          float min = (a.Radius + b.Radius) * 1.2f + 2, d = MathF.Sqrt(dx * dx + dy * dy);
          if (d >= min) continue;
          if (d < .01f) { float angle = a.Id * 2.399f; dx = Maths.Cos(angle); dy = Maths.Sin(angle); d = 1; }
          float push = (min - d) * strength, wa = Give(a), wb = Give(b), total = wa + wb;
          a.X = Map.ClampX(a.X - dx / d * push * wa / total, 10); a.Y = Map.ClampY(a.Y - dy / d * push * wa / total, 10);
          b.X = Map.ClampX(b.X + dx / d * push * wb / total, 10); b.Y = Map.ClampY(b.Y + dy / d * push * wb / total, 10);
        }
    }
    [NonSerialized] readonly List<Unit> moving = new List<Unit>();
    static float Give(Unit u) => u is Monster m && (m.Type.Behaviour == "ambush" || m.Type.Behaviour == "troll") ? .25f : u is Monster big && big.Type.Behaviour == "colossus" ? .02f : 1;

    void EndGame(bool won)
    {
      if (Over) return;
      Over = true;
      Won = won;
      Sound(won ? "win" : "lose", 0, 0);
    }

    // ---------- things for the screen ----------

    void Float(float x, float y, string text, string color) => Events.Add(new GameEvent { Kind = EventKind.Text, X = x, Y = y, Text = text, Color = color });
    void Puff(float x, float y) => Events.Add(new GameEvent { Kind = EventKind.Puff, X = x, Y = y });
    /// <summary>A ring of colour that spreads out to a radius. For a god power it carries the power's key, so the screen can show its picture.</summary>
    void Burst(float x, float y, float radius, string color, string power = null) => Events.Add(new GameEvent { Kind = EventKind.Burst, X = x, Y = y, Radius = radius, Color = color, Text = power });
    /// <summary>A line of colour from one to the other, for a moment. Lightning is jagged.</summary>
    void Link(Entity from, Entity to, string color, bool lightning = false) => Link(from, to.X, to.Y, color, lightning);
    void Link(Entity from, float x, float y, string color, bool lightning = false) => Events.Add(new GameEvent { Kind = EventKind.Link, X = from.X, Y = from.Y, ToX = x, ToY = y, Color = color, Text = lightning ? "lightning" : null });
    void Sound(string name, float x, float y, Kingdom k = null) => Events.Add(new GameEvent { Kind = EventKind.Sound, X = x, Y = y, Text = name, For = k });
    void Log(Kingdom k, string text) => Events.Add(new GameEvent { Kind = EventKind.Log, Text = text, For = k });
    void Toast(Kingdom k, string text) => Events.Add(new GameEvent { Kind = EventKind.Toast, Text = text, For = k });
    void Announce(Kingdom k, string log, string toast) { Record("news", k)?.With("text", log).Write(); Log(k, log); Toast(k, toast); Sound("horn", 0, 0, k); }
  }
}
