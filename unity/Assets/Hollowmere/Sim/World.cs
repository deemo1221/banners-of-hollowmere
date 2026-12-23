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

    public readonly List<Kingdom> Kingdoms = new List<Kingdom>();
    public readonly List<Building> Buildings = new List<Building>();
    public readonly List<Hero> Heroes = new List<Hero>();
    public readonly List<Townsman> Townsfolk = new List<Townsman>();
    public readonly List<Monster> Monsters = new List<Monster>();
    public readonly List<Lair> Lairs = new List<Lair>();
    public readonly List<Projectile> Projectiles = new List<Projectile>();
    public readonly List<Bounty> Bounties = new List<Bounty>();
    /// <summary>What happened since the screen last looked. The screen empties it.</summary>
    public readonly List<GameEvent> Events = new List<GameEvent>();

    readonly Queue<Command> commands = new Queue<Command>();
    /// <summary>Which kingdom each player runs, by player number.</summary>
    readonly List<Kingdom> players = new List<Kingdom>();
    int nextId = 1;
    bool farLairsWoke;

    public World(MatchSetup setup)
    {
      if (setup.Mode == MatchMode.RivalKingdoms) throw new NotSupportedException("Rival kingdoms are planned but not built yet.");
      if (setup.Mode == MatchMode.Solo && setup.Players != 1) throw new ArgumentException("A solo game has exactly one player.");
      Setup = setup;
      Rng = new Rng(setup.Seed);
      Region = setup.Region == null ? Rng.Pick(GameData.Regions) : Array.Find(GameData.Regions, r => r.Key == setup.Region);
      if (Region == null) throw new ArgumentException("There is no region called " + setup.Region + ".");

      var kingdom = new Kingdom(1);
      Kingdoms.Add(kingdom);
      for (int i = 0; i < setup.Players; i++) players.Add(kingdom);
      kingdom.Keep = AddBuilding(kingdom, "keep", Map.Width / 2, Map.Height / 2, true);
      PlaceLairs();
      kingdom.Reveal(kingdom.Keep.X, kingdom.Keep.Y, 12, 0);
      for (int i = 0; i < StartHouses; i++) SpawnHouse(kingdom);
      kingdom.HousesAdded = 0;
      Log(kingdom, "The banners rise over Hollowmere, in " + Region.Name + ".");
    }

    public Kingdom KingdomOf(int player) => players[player];
    public int Day => (int)(Time / 180) + 1;
    /// <summary>Lairs send monsters faster as the game goes on.</summary>
    float Difficulty => 1 + Time / 420;

    public void Submit(Command command) => commands.Enqueue(command);

    public void Tick()
    {
      if (Over) return;
      const float dt = TickLength;
      while (commands.Count > 0) Apply(commands.Dequeue());
      Time += dt;
      foreach (var b in Buildings.ToArray()) if (!b.Dead) UpdateBuilding(b, dt);
      foreach (var k in Kingdoms) if (!k.Lost) UpdateKingdom(k, dt);
      foreach (var t in Townsfolk.ToArray()) if (!t.Dead) UpdateTownsman(t, dt);
      foreach (var l in Lairs.ToArray()) if (!l.Dead) UpdateLair(l, dt);
      foreach (var h in Heroes.ToArray()) if (!h.Dead) UpdateHero(h, dt);
      foreach (var m in Monsters.ToArray()) if (!m.Dead) UpdateMonster(m, dt);
      foreach (var p in Projectiles.ToArray()) if (!p.Dead) UpdateProjectile(p, dt);
      CheckScoutBounties();
      Separate(dt);
      RemoveDead();
    }

    void RemoveDead()
    {
      Buildings.RemoveAll(e => e.Dead);
      Heroes.RemoveAll(e => e.Dead);
      Townsfolk.RemoveAll(e => e.Dead);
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
      foreach (var e in Townsfolk) if (e.Id == id) return e;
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
          float x = Map.Width / 2 + MathF.Cos(angle) * d, y = Map.Height / 2 + MathF.Sin(angle) * d * (far ? .72f : 1);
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
      if (u.ChilledUntil > Time) speed *= 1 - u.ChillBy;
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
          if (d < .01f) { float angle = a.Id * 2.399f; dx = MathF.Cos(angle); dy = MathF.Sin(angle); d = 1; }
          float push = (min - d) * strength, wa = Give(a), wb = Give(b), total = wa + wb;
          a.X = Map.ClampX(a.X - dx / d * push * wa / total, 10); a.Y = Map.ClampY(a.Y - dy / d * push * wa / total, 10);
          b.X = Map.ClampX(b.X + dx / d * push * wb / total, 10); b.Y = Map.ClampY(b.Y + dy / d * push * wb / total, 10);
        }
    }
    readonly List<Unit> moving = new List<Unit>();
    static float Give(Unit u) => u is Monster m && (m.Type.Behaviour == "ambush" || m.Type.Behaviour == "troll") ? .25f : 1;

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
    void Sound(string name, float x, float y) => Events.Add(new GameEvent { Kind = EventKind.Sound, X = x, Y = y, Text = name });
    void Log(Kingdom k, string text) => Events.Add(new GameEvent { Kind = EventKind.Log, Text = text, For = k });
    void Toast(Kingdom k, string text) => Events.Add(new GameEvent { Kind = EventKind.Toast, Text = text, For = k });
    void Announce(string log, string toast) { Log(null, log); Toast(null, toast); Sound("horn", 0, 0); }
  }
}
