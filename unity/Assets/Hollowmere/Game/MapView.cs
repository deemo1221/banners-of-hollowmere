using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Text drifting up from something that just happened.</summary>
  public sealed class Floater
  {
    public float X, Y, Age;
    public string Text;
    public Color Color;
    /// <summary>Plain damage and healing numbers. Hits in quick succession are added up into one of these.</summary>
    public bool Number;
    public int Amount;
    /// <summary>How far it was pushed up to make room for newer text, in interface pixels.</summary>
    public float Lift;
  }

  /// <summary>Draws a world: ground, trees, buildings, people, monsters and fog. It only reads the world and never changes it.</summary>
  public sealed partial class MapView
  {
    /// <summary>Land nobody has watched for this long goes dim, and monsters there are hidden.</summary>
    const float ForgetAfter = 180;
    const float SwingTime = .28f, BurstTime = .5f, SightTime = 2.5f, FallTime = .9f, BounceTime = .6f, ArriveTime = .25f, FallHeight = 420, GuardSize = .29f, WorkerSize = .27f, VillagerSize = .125f;
    const int GroundOrder = -32000, FogOrder = 32000, MarkOrder = -20001, ShadowOrder = -20000, AirOrder = 30000, NightOrder = 31000;
    const float AddUpWithin = .45f, AddUpReach = 22;
    public const float MinZoom = 5, MaxZoom = 34;

    public World World { get; private set; }
    public Kingdom Kingdom { get; private set; }
    public readonly List<Floater> Floaters = new List<Floater>();
    public Texture2D GroundTexture { get; private set; }
    public Texture2D FogTexture { get; private set; }
    readonly Night night = new Night();

    readonly Camera camera;
    /// <summary>The band is a thicker circle for small sizes, where the thin one can't be seen.</summary>
    readonly Sprite softDot, circle, ring, band;
    public static readonly Color ChosenGold = Look.Hex("#ffe28a"), PartyBlue = Look.Hex("#4f86b8");
    /// <summary>What the player has selected. A ring lies around it, and around the rest of its party.</summary>
    public Entity Chosen;
    readonly Dictionary<int, Figure> figures = new Dictionary<int, Figure>();
    readonly List<int> gone = new List<int>();
    /// <summary>Pictures of bolts, bones and circles. They are used again every frame instead of being made anew.</summary>
    readonly List<SpriteRenderer> spares = new List<SpriteRenderer>();
    int sparesUsed;
    readonly List<Blast> blasts = new List<Blast>();
    readonly List<Sight> sights = new List<Sight>();
    readonly List<Falling> falling = new List<Falling>();
    readonly List<Projectile> flying = new List<Projectile>();
    readonly Motes motes = new Motes();
    readonly Motes.Drawer drawMote;
    /// <summary>Seconds the map has been moving. It stops with the game.</summary>
    float clock, passed;
    Rect inView;
    readonly List<Puff> puffs = new List<Puff>();
    readonly List<SpriteRenderer> trees = new List<SpriteRenderer>();
    readonly List<Object> made = new List<Object>();
    GameObject root;
    Color32[] fog;
    float fogIn;
    int frame, treesCheckedFor;

    sealed class Figure
    {
      public Entity Entity;
      public Transform Body;
      public SpriteRenderer Picture, Shadow;
      public readonly List<SpriteRenderer> Parts = new List<SpriteRenderer>();
      public float X, Y;
      public int Seen;
      public string Name;
      /// <summary>Whether the building stood finished when last drawn, and how far into its first bounce it is.</summary>
      public bool Finished, Unfinished;
      public float Bounce = 1;
      /// <summary>Creatures fade and grow into sight: 0 when first drawn, 1 when all there.</summary>
      public float Arrived;
      /// <summary>Hexes when last drawn, and when the newest one landed.</summary>
      public int Hexes;
      public float HexedAt = -9;
    }
    /// <summary>Someone who just died, or a building coming down.</summary>
    sealed class Falling { public Figure Figure; public float Age, Height; }
    sealed class Blast { public float X, Y, Radius, Age; public Color Color; }
    /// <summary>A god power's picture. The rules say when a lasting one ends, the others show for SightTime.</summary>
    sealed class Sight { public PowerPicture Picture; public float Age; public PowerAtWork Lasting; }
    sealed class Puff { public SpriteRenderer Picture; public float Age; }

    public MapView(Camera camera)
    {
      this.camera = camera;
      drawMote = (x, y, size, color) => Stamp(softDot, x, y, size, AirOrder + 1, color);
      softDot = Art.Middle(Scenery.Dot(32, 1));
      circle = Art.Middle(Scenery.Circle(256, .03f));
      ring = Art.Middle(Scenery.Circle(256, .022f));
      band = Art.Middle(Scenery.Circle(128, .08f));
      MakeSigns();
    }

    static Vector3 At(float x, float y) => new Vector3(x / Art.PixelsPerUnit, -y / Art.PixelsPerUnit, 0);
    static int OrderOf(float y) => (int)(y * 4);

    // ---------- starting and stopping ----------

    public void Show(World world, Kingdom kingdom)
    {
      World = world;
      Kingdom = kingdom;
      root = new GameObject("Map");
      GroundTexture = Scenery.Ground(world.Region, world.Setup.Seed);
      Sheet(GroundTexture, GroundOrder);
      FogTexture = new Texture2D(Sim.Map.Columns, Sim.Map.Rows, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
      fog = new Color32[Sim.Map.Columns * Sim.Map.Rows];
      var f = world.Region.Fog;
      for (int i = 0; i < fog.Length; i++) fog[i] = new Color32((byte)f[0], (byte)f[1], (byte)f[2], 255);
      Sheet(FogTexture, FogOrder);
      fogIn = 0;
      PaintFog(1000);
      PlantTrees();
      camera.backgroundColor = new Color32((byte)f[0], (byte)f[1], (byte)f[2], 255);
      camera.orthographicSize = 11;
      LookAt(kingdom.Keep.X, kingdom.Keep.Y);
      night.Begin(NewPicture("Night", null, NightOrder));
    }

    /// <summary>Goes on with another copy of the same match, looking at the same spot.</summary>
    public void CarryOn(World world, Kingdom kingdom)
    {
      World = world;
      Kingdom = kingdom;
      treesCheckedFor = 0;
    }

    /// <summary>A picture that covers the whole map.</summary>
    void Sheet(Texture2D t, int order)
    {
      made.Add(t);
      var sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 1), t.width / (Sim.Map.Width / Art.PixelsPerUnit), 0, SpriteMeshType.FullRect);
      made.Add(sprite);
      NewPicture("Sheet", sprite, order);
    }

    SpriteRenderer NewPicture(string name, Sprite sprite, int order, Transform parent = null)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent == null ? root.transform : parent, false);
      var r = go.AddComponent<SpriteRenderer>();
      r.sprite = sprite;
      r.sortingOrder = order;
      return r;
    }

    void PlantTrees()
    {
      var random = new System.Random(World.Setup.Seed + 1);
      for (int i = 0; i < World.Region.TreeCount; i++)
      {
        float x = 20 + (float)random.NextDouble() * (Sim.Map.Width - 40), y = 20 + (float)random.NextDouble() * (Sim.Map.Height - 40);
        if (World.Kingdoms.Exists(k => k.Keep.Distance(x, y) < 260) || World.Lairs.Exists(l => l.Distance(x, y) < l.Radius + 60) || World.Places.Exists(p => p.Distance(x, y) < p.Radius * 1.3f + 20)) continue;
        var picture = Art.Sprite(Art.TreeName(World.Region, random.Next(100)));
        var r = NewPicture("Tree", picture, OrderOf(y));
        r.transform.localPosition = At(x, y);
        float size = (56 + (float)random.NextDouble() * 38) / picture.rect.height;
        r.transform.localScale = new Vector3(size, size, 1);
        r.flipX = random.Next(2) == 0;
        trees.Add(r);
      }
      treesCheckedFor = 0;
    }

    /// <summary>Trees standing where a building or gnarling hut goes up are felled.</summary>
    void FellTrees()
    {
      int newest = 0;
      foreach (var b in World.Buildings) newest = Mathf.Max(newest, b.Id);
      foreach (var l in World.Lairs) newest = Mathf.Max(newest, l.Id);
      if (newest == treesCheckedFor) return;
      treesCheckedFor = newest;
      foreach (var t in trees)
      {
        if (!t.enabled) continue;
        var p = t.transform.localPosition;
        float x = p.x * Art.PixelsPerUnit, y = -p.y * Art.PixelsPerUnit;
        if (World.Buildings.Exists(b => b.Distance(x, y) < b.Radius + 26) || World.Lairs.Exists(l => l.Distance(x, y) < l.Radius + 26)) t.enabled = false;
      }
    }

    public void Clear()
    {
      if (root != null) Object.Destroy(root);
      night.End();
      foreach (var o in made) Object.Destroy(o);
      made.Clear(); figures.Clear(); spares.Clear(); blasts.Clear(); sights.Clear(); falling.Clear(); flying.Clear(); motes.Clear(); puffs.Clear(); casts.Clear(); links.Clear(); trees.Clear(); Floaters.Clear();
      Chosen = null; root = null; World = null; Kingdom = null; GroundTexture = FogTexture = null;
      camera.backgroundColor = Look.Background;
    }

    // ---------- camera ----------

    public float Zoom => camera.orthographicSize;
    public Vector2 Center => new Vector2(camera.transform.position.x * Art.PixelsPerUnit, -camera.transform.position.y * Art.PixelsPerUnit);
    /// <summary>The part of the screen the map is drawn in, in pixels from the top left. The interface takes the rest.</summary>
    Rect place = new Rect(0, 0, Screen.width, Screen.height);

    public void PlaceAt(Rect pixels)
    {
      place = pixels;
      camera.rect = new Rect(pixels.x / Screen.width, 1 - pixels.yMax / Screen.height, pixels.width / Screen.width, pixels.height / Screen.height);
    }

    /// <summary>Map pixels per screen pixel.</summary>
    float Ratio => camera.orthographicSize * 2 * Art.PixelsPerUnit / place.height;
    public Vector2 ViewSize => place.size * Ratio;

    public void LookAt(float x, float y) => camera.transform.position = new Vector3(Mathf.Clamp(x, 0, Sim.Map.Width) / Art.PixelsPerUnit, -Mathf.Clamp(y, 0, Sim.Map.Height) / Art.PixelsPerUnit, -10);

    public void Pan(float screenX, float screenY) => LookAt(Center.x + screenX * Ratio, Center.y + screenY * Ratio);

    /// <summary>Zooms while keeping the spot under the pointer in place. The pointer is in screen pixels from the top left.</summary>
    public void ZoomBy(float factor, Vector2 pointer)
    {
      var before = ToMap(pointer);
      camera.orthographicSize = Mathf.Clamp(camera.orthographicSize * factor, MinZoom, MaxZoom);
      var after = ToMap(pointer);
      LookAt(Center.x + before.x - after.x, Center.y + before.y - after.y);
    }

    public Vector2 ToMap(Vector2 pointer) => Center + (pointer - place.center) * Ratio;
    public Vector2 ToScreen(float x, float y) => (new Vector2(x, y) - Center) / Ratio + place.center;

    /// <summary>How loud something is from where the player is looking: 1 in view, fading to 0 far away.</summary>
    public float Loudness(GameEvent e)
    {
      if (e.X == 0 && e.Y == 0) return 1;
      if (!Visible(e.X, e.Y)) return 0;
      float far = Vector2.Distance(Center, new Vector2(e.X, e.Y)) / Mathf.Max(300, ViewSize.x * .6f);
      return Mathf.Clamp01(1.6f - far) * Mathf.Clamp(14 / Zoom, .35f, 1);
    }

    // ---------- what is where ----------

    /// <summary>A player who is out of the game may watch all of it.</summary>
    bool Watching => Kingdom.Lost && !World.Over;
    public bool Visible(float x, float y) => Watching || Kingdom.Seen(x, y) && World.Time - Kingdom.LastSeen[Sim.Map.Tile(x, y)] < ForgetAfter;
    public bool Visible(Entity e) => e.Kingdom == Kingdom || Watching || (e is Lair || e is Place || e is Building ? Kingdom.Seen(e.X, e.Y) : Visible(e.X, e.Y));

    /// <summary>The thing at a spot on the map, or null. A filter narrows it to what is wanted.</summary>
    public Entity Find(Vector2 at, System.Predicate<Entity> wanted = null)
    {
      Entity best = null;
      float bestScore = 1;
      Consider(World.Heroes, 14); Consider(World.Monsters, 12); Consider(World.Pets, 8); Consider(World.Townsfolk, 10); Consider(World.Lairs, 8); Consider(World.Buildings, 4); Consider(World.Places, 4);
      return best;

      void Consider<T>(List<T> list, float grace) where T : Entity
      {
        if (best != null) return;
        foreach (var e in list)
        {
          if (e.Dead || e is Unit u && u.Inside || !Visible(e) || wanted != null && !wanted(e)) continue;
          float height = e is Building || e is Lair || e is Place ? e.Radius * .5f : 8;
          float score = e.Distance(at.x, at.y + height) / (e.Radius + grace);
          if (score < bestScore) { bestScore = score; best = e; }
        }
      }
    }

    // ---------- drawing ----------

    public void Show(GameEvent e)
    {
      if (!Visible(e.X, e.Y)) return;
      if (e.Kind == EventKind.Text) AddText(e);
      else if (e.Kind == EventKind.Burst)
      {
        if (blasts.Count < 60) blasts.Add(new Blast { X = e.X, Y = e.Y, Radius = e.Radius, Color = Look.Hex(e.Color) });
        if (e.Text == null && InView(e.X, e.Y)) SkillSparks(e.X, e.Y, e.Radius, Look.Hex(e.Color)); // god powers bring their own
        // a power that lasts is drawn for as long as it does, see DrawPowers
        if (e.Text != null && !World.PowersAtWork.Exists(p => p.Type.Key == e.Text && p.X == e.X && p.Y == e.Y)) ShowPower(e.Text, e.X, e.Y, e.Radius);
      }
      else if (e.Kind == EventKind.Cast) ShowCast(e);
      else if (e.Kind == EventKind.Link) ShowLink(e);
      else if (e.Kind == EventKind.Puff && puffs.Count < 60)
      {
        var r = NewPicture("Puff", softDot, AirOrder);
        r.transform.localPosition = At(e.X, e.Y - 6);
        puffs.Add(new Puff { Picture = r });
      }
    }

    /// <summary>Numbers of one colour that pop up in the same spot within a moment become one running total, so a big fight stays readable.</summary>
    void AddText(GameEvent e)
    {
      var c = Look.Hex(e.Color);
      bool number = int.TryParse(e.Text, out int amount);
      if (number)
        foreach (var f in Floaters)
        {
          if (!f.Number || f.Age > AddUpWithin || f.Color != c || Mathf.Abs(f.X - e.X) + Mathf.Abs(f.Y - e.Y) > AddUpReach) continue;
          f.Amount += amount;
          f.Text = (e.Text[0] == '+' ? "+" : "") + f.Amount;
          return;
        }
      // a crowd shouting the same thing is shown once
      else if (Floaters.Exists(f => f.Text == e.Text && f.Age < .8f && Mathf.Abs(f.X - e.X) + Mathf.Abs(f.Y - e.Y) < 120)) return;
      if (Floaters.Count < 80) Floaters.Add(new Floater { X = e.X, Y = e.Y, Text = e.Text, Color = c, Number = number, Amount = amount });
    }

    public void Draw(float dt)
    {
      if (World == null) return;
      frame++;
      clock += dt;
      passed = dt;
      inView = new Rect(Center - ViewSize / 2 - new Vector2(120, 120), ViewSize + new Vector2(240, 240));
      PaintFog(dt);
      FellTrees();
      SwayTrees();
      sparesUsed = 0;
      DrawRings();
      DrawGround();
      foreach (var c in World.Corpses) if (Visible(c.X, c.Y)) Stamp(Art.Centered(Art.RemainsName(c.Type)), c.X, c.Y, Mathf.Clamp(c.Type.Radius * 2.4f, 20, 48), OrderOf(c.Y) - 20, new Color(1, 1, 1, Mathf.Clamp01(Mathf.Min((c.Until - World.Time) / 5, (Sim.World.CorpseLasts - c.Until + World.Time) * 2 - .5f))));
      foreach (var g in Kingdom.Unburied) if (Visible(g.X, g.Y)) Stamp(Art.Centered(Art.HeadstoneName(g)), g.X, g.Y, 24, OrderOf(g.Y), Color.white);
      foreach (var b in World.Buildings) if (Visible(b)) DrawBuilding(b, dt);
      foreach (var p in World.Places) if (Visible(p)) DrawPlace(p, dt);
      foreach (var l in World.Lairs) if (Visible(l)) DrawLair(l, dt);
      foreach (var h in World.Heroes) if (!h.Inside && Visible(h)) DrawHero(h);
      foreach (var p in World.Pets) if (Visible(p)) { Flag(p); DrawUnit(p, Art.PetName(p), Art.PetSize(p), 7); }
      foreach (var t in World.Townsfolk) if (!t.Inside && Visible(t)) DrawUnit(t, Art.TownsmanName(t, Swinging(t)), t.Role == TownRole.Guard ? GuardSize : t.Role == TownRole.Peasant ? WorkerSize : VillagerSize, 6);
      foreach (var m in World.Monsters) if (Visible(m)) DrawMonster(m);
      foreach (var pair in figures) if (pair.Value.Seen != frame) gone.Add(pair.Key);
      foreach (int id in gone) { LetGo(figures[id]); figures.Remove(id); }
      gone.Clear();
      DrawFalling(dt);
      DrawBolts(dt);
      DrawPowers(dt);
      DrawSights(dt);
      DrawBlasts(dt);
      DrawCasts(dt);
      DrawLinks(dt);
      motes.Draw(dt, drawMote);
      night.Draw(World, Center, ViewSize, Visible);
      for (int i = sparesUsed; i < spares.Count; i++) spares[i].enabled = false;
      for (int i = puffs.Count - 1; i >= 0; i--)
      {
        var p = puffs[i];
        p.Age += dt * 2;
        if (p.Age >= 1) { Object.Destroy(p.Picture.gameObject); puffs.RemoveAt(i); continue; }
        float size = .5f + p.Age * 1.6f;
        p.Picture.transform.localScale = new Vector3(size, size, 1);
        p.Picture.color = new Color(.85f, .8f, .72f, .7f * (1 - p.Age));
      }
      for (int i = Floaters.Count - 1; i >= 0; i--) if ((Floaters[i].Age += dt) > 1.3f) Floaters.RemoveAt(i);
    }

    bool Swinging(Unit u) => World.Time - u.LastAttack < SwingTime;

    Figure FigureFor(Entity e, string picture)
    {
      if (!figures.TryGetValue(e.Id, out var f))
      {
        var body = new GameObject(e.Name).transform;
        body.SetParent(root.transform, false);
        f = new Figure { Body = body, Picture = NewPicture("Picture", null, 0, body), Shadow = NewPicture("Shadow", softDot, ShadowOrder, body), X = e.X, Y = e.Y };
        f.Shadow.color = new Color(0, 0, 0, .45f);
        figures[e.Id] = f;
      }
      if (f.Name != picture) Dress(f, picture);
      f.Entity = e;
      f.Seen = frame;
      return f;
    }

    void Dress(Figure f, string picture)
    {
      f.Name = picture;
      foreach (var r in f.Parts) Object.Destroy(r.gameObject);
      f.Parts.Clear();
      var parts = MovingParts.Of(picture);
      f.Picture.sprite = Art.Sprite(parts.Length > 0 ? picture + "_still" : picture);
      foreach (var p in parts) f.Parts.Add(NewPicture("Part", Art.Part(p), 0, f.Picture.transform));
    }

    /// <summary>Shows a picture at a width in map pixels, standing on the given y.</summary>
    static void Stand(Figure f, float width, float bottom, float shadowWidth)
    {
      if (f.Picture.sprite == null) return;
      float scale = width / f.Picture.sprite.rect.width;
      f.Picture.transform.localScale = new Vector3(scale, scale, 1);
      f.Picture.transform.localPosition = new Vector3(0, -bottom / Art.PixelsPerUnit, 0);
      f.Shadow.transform.localPosition = new Vector3(0, -(bottom - shadowWidth * .1f) / Art.PixelsPerUnit, 0);
      f.Shadow.transform.localScale = new Vector3(shadowWidth / Art.PixelsPerUnit, shadowWidth * .4f / Art.PixelsPerUnit, 1);
    }

    static Color Tint(Entity e, Color normal) => e.Flash > 0 ? Color.Lerp(normal, new Color(1, .45f, .35f, normal.a), .8f) : normal;

    /// <summary>Whether a spot is on the screen or close to it. Nothing has to move where nobody looks.</summary>
    bool InView(float x, float y) => inView.Contains(new Vector2(x, y));

    /// <summary>Wind goes over the map from the west, and every tree also moves a little on its own.</summary>
    void SwayTrees()
    {
      foreach (var t in trees)
      {
        var p = t.transform.localPosition;
        if (!t.enabled || !InView(p.x * Art.PixelsPerUnit, -p.y * Art.PixelsPerUnit)) continue;
        float gust = Mathf.Max(0, Mathf.Sin(clock * .7f - p.x * .12f));
        t.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(clock * 1.7f + p.x * 3 + p.y) * (.7f + gust) - gust * 1.6f);
      }
    }

    /// <summary>Smoke, flames and sparkles of a picture that stands with its feet at the given place.</summary>
    void Enliven(string picture, float x, float bottom, float width, int order, float dt)
    {
      var spots = LivelySpots.Of(picture);
      if (spots.Length == 0 || !InView(x, bottom)) return;
      var sprite = Art.Sprite(picture);
      float height = width * sprite.rect.height / sprite.rect.width;
      for (int i = 0; i < spots.Length; i++)
      {
        float sx = x + (spots[i].X - .5f) * width, sy = bottom - (1 - spots[i].Y) * height;
        switch (spots[i].Kind)
        {
          case SpotKind.Smoke:
            for (int n = Motes.Due(2.2f, dt); n > 0; n--) motes.Smoke(sx, sy);
            break;
          case SpotKind.Fire:
            float flicker = Mathf.PerlinNoise(clock * 7 + i * 10, x);
            Stamp(softDot, sx, sy, 15 + 11 * flicker, order + 1, new Color(1, .62f, .2f, .2f + .35f * flicker));
            for (int n = Motes.Due(1.4f, dt); n > 0; n--) motes.Ember(sx, sy);
            break;
          case SpotKind.Sparkle:
            Stamp(softDot, sx, sy, 24, order + 1, Look.Alpha(spots[i].Color, .16f + .12f * Mathf.Sin(clock * 2.4f + i)));
            for (int n = Motes.Due(1.8f, dt); n > 0; n--) motes.Twinkle(sx, sy, 11, spots[i].Color);
            break;
          case SpotKind.Mist:
            for (int n = Motes.Due(1.6f, dt); n > 0; n--) motes.Mist(sx, sy, width * .3f, spots[i].Color);
            break;
        }
      }
    }

    /// <summary>A hit makes walls tremble.</summary>
    float Tremble(Entity e) => e.Flash > 0 ? Mathf.Sin(clock * 85) * 1.6f : 0;

    void DrawBuilding(Building b, float dt)
    {
      var f = FigureFor(b, Art.BuildingName(b));
      float width = b.Type.Radius * b.Type.SpriteWidth * Sim.World.BuildingScale;
      f.Body.localPosition = At(b.X + Tremble(b), b.Y);
      Stand(f, width, width * .24f, width * .95f);
      if (b.Done && !f.Finished) { if (f.Unfinished) f.Bounce = 0; f.Finished = true; }
      else if (!b.Done) { f.Finished = false; f.Unfinished = true; }
      if (f.Bounce < 1)
      {
        f.Bounce = Mathf.Min(1, f.Bounce + dt / BounceTime);
        float up = Mathf.Sin(f.Bounce * Mathf.PI * 3) * (1 - f.Bounce) * .14f;
        f.Picture.transform.localScale = Vector3.Scale(f.Picture.transform.localScale, new Vector3(1 - up * .6f, 1 + up, 1));
      }
      f.Picture.sortingOrder = OrderOf(b.Y + width * .12f);
      Color c = b.Ruin ? new Color(.4f, .35f, .32f, .6f + .3f * b.Progress) : b.Done ? Color.white : new Color(.8f, .75f, .65f, .35f + .5f * b.Progress);
      if (b.BurnFor > 0) c = Color.Lerp(c, new Color(1, .5f, .2f), .3f + .2f * Mathf.Sin(World.Time * 12));
      f.Picture.color = Tint(b, c);
      MoveParts(f, b.Standing);
      if (b.Standing) Enliven(f.Name, b.X, b.Y + width * .24f, width, f.Picture.sortingOrder + 1, dt);
      if ((!b.Done || b.Order != null) && InView(b.X, b.Y)) for (int n = Motes.Due(2, dt); n > 0; n--) motes.Dust(b.X, b.Y + width * .15f, width * .4f);
      if (b.BurnFor > 0) for (int n = Motes.Due(9, dt); n > 0; n--) motes.Ember(b.X + Random.Range(-.3f, .3f) * width, b.Y - Random.Range(0, .4f) * width);
    }

    /// <summary>Flags wave, eyes blink and sails turn. They hang on the picture, so they go wherever it goes.</summary>
    void MoveParts(Figure f, bool alive)
    {
      var parts = MovingParts.Of(f.Name);
      for (int i = 0; i < f.Parts.Count; i++)
      {
        var r = f.Parts[i];
        r.sortingOrder = f.Picture.sortingOrder + 1;
        r.color = f.Picture.color;
        var whole = f.Picture.sprite.rect;
        r.transform.localPosition = new Vector3((parts[i].X - whole.width / 2) / Art.PixelsPerUnit, (whole.height - parts[i].Y) / Art.PixelsPerUnit, 0);
        parts[i].Move(r.transform, alive ? clock : 0, f.Entity.Id + i * 1.3f);
      }
    }

    void DrawLair(Lair l, float dt)
    {
      var f = FigureFor(l, Art.LairName(l.Type.Key, l.Size));
      float width = l.Size > 0 ? 30 * (2.6f + l.Size * .55f) : l.Radius * l.Type.SpriteWidth;
      f.Body.localPosition = At(l.X + Tremble(l), l.Y);
      Stand(f, width, width * .22f, width * .9f);
      f.Picture.sortingOrder = OrderOf(l.Y + width * .1f);
      f.Picture.color = Tint(l, Color.white);
      MoveParts(f, true);
      Enliven(f.Name, l.X, l.Y + width * .22f, width, f.Picture.sortingOrder, dt);
    }

    void DrawPlace(Place p, float dt)
    {
      var f = FigureFor(p, Art.PlaceName(p, World.Time));
      float width = p.Radius * 3.2f;
      f.Body.localPosition = At(p.X, p.Y);
      Stand(f, width, width * .24f, 0);
      f.Picture.sortingOrder = OrderOf(p.Y + p.Radius * .4f);
      MoveParts(f, true);
      Enliven(f.Name, p.X, p.Y + width * .24f, width, f.Picture.sortingOrder, dt);
      if (p.Type.Key == "shrine" && p.ReadyAt <= World.Time) Stamp(softDot, p.X, p.Y - width * .36f, 34, OrderOf(p.Y + p.Radius * .4f) + 1, new Color(.56f, .88f, 1, .3f + .15f * Mathf.Sin(World.Time * 3)));
    }

    /// <summary>What each player's realm is coloured in, in player order.</summary>
    static readonly Color[] PlayerColors = { Look.Hex("#58a6e8"), Look.Hex("#e0604c"), Look.Hex("#6cc06a"), Look.Hex("#c08af0"), Look.Hex("#e8a040"), Look.Hex("#50c8c0"), Look.Hex("#e880b8"), Look.Hex("#b8b8a0") };
    public static Color ColorOf(int player) => PlayerColors[player % PlayerColors.Length];
    public static Color ColorOf(Kingdom k) => ColorOf(k.Id - 1);

    /// <summary>With several players, a spot of their colour at the feet shows who someone fights for.</summary>
    void Flag(Unit u) { if (World.Kingdoms.Count > 1) Stamp(softDot, u.X, u.Y + 6, u.Radius * 2 + 20, MarkOrder - 1, Look.Alpha(ColorOf(u.Kingdom), .75f), .5f); }

    void DrawHero(Hero h)
    {
      Flag(h);
      if (h.DeathlessUntil > World.Time) Mark(h, new Color(.78f, 1, .82f, .9f));
      else if (h.BloodUntil > World.Time) Mark(h, new Color(.85f, .25f, .3f, .9f));
      else if (h.Feels(EffectKind.Shield, World.Time) > 0) Mark(h, new Color(.85f, .76f, .58f, .9f));
      else if (h.Feels(EffectKind.Fury, World.Time) > 0 || h.Feels(EffectKind.Guard, World.Time) > 0) Mark(h, new Color(.7f, .75f, 1, .8f));
      DrawTwists(h);
      DrawUnit(h, Art.HeroName(h, Swinging(h)), Art.HeroSize(h), 8);
    }

    static readonly Color Ward = new Color(.6f, .85f, 1, 1), Starlight = new Color(1, .9f, .6f, 1), Stage = new Color(.95f, .82f, .35f, 1);
    /// <summary>How far a show and its song reach, as in World.Player.cs.</summary>
    const float StageReach = 110, SongReach = 200;

    /// <summary>What a subclass is up to: its shield, its light, its show.</summary>
    void DrawTwists(Hero h)
    {
      if (h.Wards.Count > 0)
      {
        float left = 0;
        foreach (var w in h.Wards) left += w.Left;
        Stamp(band, h.X, h.Y - h.Radius * .9f, h.Radius * 2 + 22, OrderOf(h.Y) + 2, Look.Alpha(Ward, .35f + .55f * Mathf.Clamp01(left / h.MaxHp * 3)));
      }
      if (h.ShineUntil > World.Time)
      {
        float beat = .5f + .5f * Mathf.Sin(clock * 6 + h.Id);
        Stamp(softDot, h.X, h.Y - 8, 120 + 14 * beat, MarkOrder - 1, Look.Alpha(Starlight, .45f));
        Stamp(softDot, h.X, h.Y - 14, 58 + 8 * beat, OrderOf(h.Y) + 2, Look.Alpha(Starlight, .4f));
        if (InView(h.X, h.Y)) for (int n = Motes.Due(9, passed); n > 0; n--) motes.Twinkle(h.X, h.Y - 14, 18, Starlight);
      }
      if (h.Show != null) Stamp(circle, h.X, h.Y + 6, StageReach * 2, MarkOrder, Look.Alpha(Stage, .55f + .2f * Mathf.Sin(clock * 4)), .6f);
      if (h.SongUntil > World.Time)
      {
        float reach = h.Skills.Exists(s => s.Skill.Name == "Cloud Waves") ? SongReach : StageReach;
        Stamp(circle, h.X, h.Y + 6, reach * 2 * (clock * .6f % 1), MarkOrder, Look.Alpha(Stage, .6f * (1 - clock * .6f % 1)), .6f);
      }
    }

    /// <summary>Ground that a hero's skill changed for a while.</summary>
    void DrawGround()
    {
      foreach (var p in World.Patches)
      {
        if (!Visible(p.X, p.Y)) continue;
        float beat = .5f + .5f * Mathf.Sin(World.Time * 3 + p.X), left = Mathf.Clamp01(p.Until - World.Time);
        Color c = GroundColor(p.Kind);
        Stamp(softDot, p.X, p.Y, p.Radius * 2.3f, MarkOrder - 2, Look.Alpha(c, (.42f + .08f * beat) * left), .7f);
        Stamp(circle, p.X, p.Y, p.Radius * 2, MarkOrder - 1, Look.Alpha(c, (.5f + .25f * beat) * left), .7f);
        if (p.Kind == PatchKind.NorthStar) Stamp(softDot, p.X, p.Y - 20, 44 + 8 * beat, OrderOf(p.Y) + 1, Look.Alpha(c, .8f * left));
        if (InView(p.X, p.Y) && p.Kind != PatchKind.BrokenGround) for (int n = Motes.Due(5, passed); n > 0; n--) motes.Twinkle(p.X, p.Y, p.Radius * .7f, c);
      }
    }

    static Color GroundColor(PatchKind kind)
    {
      switch (kind)
      {
        case PatchKind.BrokenGround: return new Color(.45f, .35f, .25f);
        case PatchKind.HighPool: return new Color(.45f, .8f, 1);
        case PatchKind.LowPool: return new Color(.3f, .4f, .85f);
        case PatchKind.RuneCircle: return new Color(.7f, .55f, 1);
        case PatchKind.Crater: return new Color(1, .5f, .2f);
        default: return Starlight;
      }
    }

    /// <summary>A circle at the feet of someone under a spell.</summary>
    void Mark(Unit u, Color c)
    {
      float beat = 1 + .08f * Mathf.Sin(clock * 5 + u.Id);
      Stamp(band, u.X, u.Y + 6, (u.Radius * 2 + 14) * beat, MarkOrder, c, .5f);
      Stamp(softDot, u.X, u.Y + 6, (u.Radius * 2 + 20) * beat, MarkOrder - 1, Look.Alpha(c, .22f), .5f);
      if (!InView(u.X, u.Y)) return;
      for (int n = Motes.Due(5, passed); n > 0; n--) motes.Add(u.X + Random.Range(-1f, 1f) * (u.Radius + 6), u.Y + 6 + Random.Range(-3f, 3f), 0, Random.Range(-32f, -18f), .8f, 4, 2, c);
    }

    void DrawMonster(Monster m)
    {
      if (m.Feels(EffectKind.Mark, World.Time) > 0) Mark(m, new Color(1, .85f, .35f, .9f));
      if (m.MadUntil > World.Time && m.Turncoat) Mark(m, new Color(.45f, 1, .75f, .9f));
      // the audience has a mask-yellow spotlight on it
      if (m.Seat != null) Stamp(softDot, m.X, m.Y - m.Radius * .5f, m.Radius * 2 + 34, MarkOrder - 1, Look.Alpha(Stage, .5f));
      string name = Art.MonsterName(m.Type, Swinging(m));
      var sprite = Art.Sprite(name);
      float w = sprite == null ? 1 : sprite.rect.width, h = sprite == null ? 1 : sprite.rect.height;
      DrawUnit(m, name, m.Type.SpriteSize * m.Radius / Mathf.Max(w * .8f, h), m.Radius);
    }

    const float LeapHeight = 90;

    void DrawUnit(Unit u, string name, float scale, float foot)
    {
      var f = FigureFor(u, name);
      // the rules move things 30 times a second; ease between those steps
      var flight = (u as Hero)?.Flight;
      float gap = Mathf.Abs(u.X - f.X) + Mathf.Abs(u.Y - f.Y), ease = gap > 80 && flight == null ? 1 : 1 - Mathf.Exp(-Time.deltaTime * 22);
      f.X += (u.X - f.X) * ease;
      f.Y += (u.Y - f.Y) * ease;
      f.Body.localPosition = At(f.X, f.Y);
      float width = f.Picture.sprite == null ? 0 : f.Picture.sprite.rect.width * scale;
      Stand(f, width, foot, u.Radius * 2.6f);
      var gait = Gaits.Of(u);
      var pose = Gaits.At(gait, u.Moving, u.Walked, clock, u.Id);
      float swing = Swinging(u) ? Swing((World.Time - u.LastAttack) / SwingTime) : 0, dizzy = u.StunnedUntil > World.Time ? Mathf.Sin(clock * 6 + u.Id) * 5 : 0;
      if (u.Flash > 0) pose.Tall = -.08f; // a flinch
      if (flight != null) pose.Lift += LeapHeight * Mathf.Sin(Mathf.Clamp01((World.Time - flight.LeftAt) / (flight.LandsAt - flight.LeftAt)) * Mathf.PI);
      f.Arrived = Mathf.Min(1, f.Arrived + passed / ArriveTime);
      f.Picture.transform.localPosition += new Vector3(swing * u.Facing * 3 / Art.PixelsPerUnit, pose.Lift / Art.PixelsPerUnit, 0);
      f.Picture.transform.localRotation = Quaternion.Euler(0, 0, pose.Turn - swing * 9 * u.Facing + dizzy);
      f.Picture.transform.localScale = Vector3.Scale(f.Picture.transform.localScale, new Vector3(1 - pose.Tall * .7f, 1 + pose.Tall, 1) * (.6f + .4f * f.Arrived));
      if (InView(f.X, f.Y))
      {
        for (int n = Motes.Due(Art.Shed(u, out var shed), passed); n > 0; n--) motes.Twinkle(f.X, f.Y - u.Radius, u.Radius * .8f, Look.Alpha(shed, .75f));
        if (gait == Gait.Stomp && u.Moving) for (int n = Motes.Due(3, passed); n > 0; n--) motes.Dust(f.X, f.Y + foot, u.Radius * .7f);
        ShowAilments(u, f);
        DrawSigns(u, f, foot);
      }
      if (Swinging(u) && (u is Hero h ? h.Class.Magic : u is Monster m && m.Type.Magic))
        for (int n = Motes.Due(24, passed); n > 0; n--) motes.Twinkle(f.X + u.Facing * 11, f.Y - 14, 5, Art.MagicColor(u));
      f.Picture.flipX = u.Facing < 0;
      f.Picture.sortingOrder = OrderOf(f.Y + foot);
      f.Picture.color = Look.Alpha(Tint(u, Under(u)), f.Arrived * (u is Hero hidden && hidden.HiddenUntil > World.Time ? .4f : 1));
    }

    /// <summary>A short wind-up, then the blow. Goes from 0 to 1 in time.</summary>
    static float Swing(float t) => t < .22f ? -.45f * Mathf.Sin(t / .22f * Mathf.PI) : Mathf.Sin((t - .22f) / .78f * Mathf.PI);

    /// <summary>Frost and rot can be seen on whoever suffers them.</summary>
    void ShowAilments(Unit u, Figure f)
    {
      if (u.Feels(EffectKind.Chill, World.Time) > 0) for (int n = Motes.Due(4, passed); n > 0; n--) motes.Twinkle(f.X, f.Y - u.Radius, u.Radius, new Color(.8f, .95f, 1, .9f));
      if (u.Feels(EffectKind.Rot, World.Time) > 0) for (int n = Motes.Due(4, passed); n > 0; n--) motes.Twinkle(f.X, f.Y - u.Radius, u.Radius, new Color(.6f, .9f, .35f, .8f));
    }

    /// <summary>What happens to the picture of something that is no longer drawn: the slain topple over, buildings come down, the rest just goes.</summary>
    void LetGo(Figure f)
    {
      var e = f.Entity;
      if (e.Dead && e.Hp <= 0 && f.Picture.sprite != null && InView(e.X, e.Y))
      {
        falling.Add(new Falling { Figure = f, Height = f.Picture.transform.localScale.y });
        f.Shadow.enabled = false;
        if (!(e is Unit)) for (int i = 0; i < 14; i++) motes.Dust(e.X, e.Y + e.Radius * .3f, e.Radius);
      }
      else Object.Destroy(f.Body.gameObject);
    }

    void DrawFalling(float dt)
    {
      for (int i = falling.Count - 1; i >= 0; i--)
      {
        var f = falling[i];
        float t = (f.Age += dt) / FallTime;
        if (t >= 1) { Object.Destroy(f.Figure.Body.gameObject); falling.RemoveAt(i); continue; }
        var picture = f.Figure.Picture;
        picture.color = new Color(.85f, .75f, .7f, Mathf.Clamp01((1 - t) * 2));
        foreach (var r in f.Figure.Parts) r.color = picture.color;
        if (f.Figure.Entity is Unit u) picture.transform.localRotation = Quaternion.Euler(0, 0, u.Facing * 88 * Mathf.Min(1, t * t * 6));
        else
        {
          var size = picture.transform.localScale;
          picture.transform.localScale = new Vector3(size.x, f.Height * (1 - t * t), 1);
          f.Figure.Body.localPosition = At(f.Figure.Entity.X + Mathf.Sin(clock * 70) * 2, f.Figure.Entity.Y);
        }
      }
    }

    /// <summary>The colour of what ails someone, or white.</summary>
    Color Under(Unit u)
    {
      if (u is Monster m && m.MadUntil > World.Time) return m.Turncoat ? new Color(.6f, 1, .85f) : new Color(1, .5f, 1);
      if (u is Hero h && h.StoneUntil > World.Time) return new Color(.55f, .55f, .58f);
      if (u is Hero s && s.Form == BeastForm.Stag) return new Color(1, .95f, .7f);
      if (u is Pet p && p.Type.Key == "decoy") return new Color(.6f, .6f, .75f);
      if (u is Pet q && q.Type.Key == "deathknight") return new Color(.75f, .7f, 1);
      if (u.StunnedUntil > World.Time) return new Color(.7f, .7f, .6f);
      if (u.Feels(EffectKind.Chill, World.Time) > 0) return new Color(.65f, .85f, 1);
      return u.Feels(EffectKind.Rot, World.Time) > 0 ? new Color(.7f, 1, .6f) : Color.white;
    }

    void DrawRings()
    {
      if (Chosen == null || Chosen.Dead || Chosen is Unit u && u.Inside) return;
      if (Chosen is Hero h && h.Party != null) foreach (var o in h.Party.Members) if (o != h && !o.Inside && Visible(o)) Ring(o, PartyBlue);
      Ring(Chosen, ChosenGold);

      void Ring(Entity e, Color c) => Stamp(ring, e.X, e.Y + (e is Unit ? 6 : e.Radius * .25f), (e is Unit ? e.Radius + 9 : e.Radius * 1.15f + 8) * 2, MarkOrder, c, .6f);
    }

    /// <summary>Shows a picture for this frame only, at a width in map pixels, turned by an angle in degrees.</summary>
    void Stamp(Sprite picture, float x, float y, float width, int order, Color c, float flat = 1, float turned = 0)
    {
      if (sparesUsed == spares.Count) spares.Add(NewPicture("Spare", picture, order));
      var r = spares[sparesUsed++];
      r.enabled = true;
      r.sprite = picture;
      r.sortingOrder = order;
      r.transform.localPosition = At(x, y);
      r.transform.localRotation = Quaternion.Euler(0, 0, turned);
      r.flipY = Mathf.Abs(turned) > 90; // nothing flies upside down
      width /= Art.PixelsPerUnit; // these pictures are one unit wide
      r.transform.localScale = new Vector3(width, width * flat, 1);
      r.color = c;
    }

    /// <summary>God powers on their way down, and the ones that last.</summary>
    void DrawPowers(float dt)
    {
      foreach (var p in World.PowersAtWork)
      {
        if (!Visible(p.X, p.Y)) continue;
        Color c = Look.Hex(p.Type.Color);
        float beat = .5f + .5f * Mathf.Sin(World.Time * 5), left = p.StartsAt - World.Time;
        Stamp(softDot, p.X, p.Y, p.Type.Radius * 2.2f, MarkOrder - 1, Look.Alpha(c, .3f + .12f * beat));
        Stamp(circle, p.X, p.Y, p.Type.Radius * 2, MarkOrder, Look.Alpha(c, .6f + .4f * beat));
        if (left > 0)
        {
          float x = p.X + left * 120, y = p.Y - left / p.Type.Delay * FallHeight;
          Stamp(softDot, x, y, 60, AirOrder - 1, Look.Alpha(c, .5f));
          Stamp(Art.Centered("shot_magic"), x, y, 120, AirOrder, c, 1, Mathf.Atan2(-FallHeight / p.Type.Delay, -120) * Mathf.Rad2Deg);
          for (int n = Motes.Due(45, dt); n > 0; n--) motes.Twinkle(x, y, 14, c);
        }
        else
        {
          Stamp(circle, p.X, p.Y, p.Type.Radius * 2 * (1 - World.Time % 1), MarkOrder, Look.Alpha(c, .5f));
          var sight = sights.Find(s => s.Lasting != null && s.Picture.Power == p.Type.Key && s.Picture.X == p.X && s.Picture.Y == p.Y);
          if (sight == null) sight = ShowPower(p.Type.Key, p.X, p.Y, p.Type.Radius);
          if (sight != null) sight.Lasting = p;
        }
      }
    }

    /// <summary>The ring in these pictures is a little smaller than the whole picture, see POWER_HALF in tools/unity/cut-sheets.py. Powers for one hero or monster are drawn larger than they reach.</summary>
    static float PowerWidth(float radius) => Mathf.Max(90, radius * 2 * 105 / 92);

    Sight ShowPower(string power, float x, float y, float radius)
    {
      var sprite = Art.Centered(Art.PowerName(power));
      if (sprite == null) return null;
      var sight = new Sight { Picture = new PowerPicture(power, x, y, radius, PowerWidth(radius), NewPicture("Picture", sprite, MarkOrder)) };
      sights.Add(sight);
      return sight;
    }

    void DrawSights(float dt)
    {
      for (int i = sights.Count - 1; i >= 0; i--)
      {
        var s = sights[i];
        s.Age = s.Lasting != null ? World.Time - s.Lasting.StartsAt : s.Age + dt;
        float left = s.Lasting != null ? s.Lasting.EndsAt - World.Time : SightTime - s.Age;
        if (left <= 0) { s.Picture.Remove(); sights.RemoveAt(i); continue; }
        s.Picture.Draw(s.Age, left, dt, motes);
      }
    }

    /// <summary>Sparks thrown out as far as a skill reaches, and some that rise from the middle, like those of the god powers.</summary>
    void SkillSparks(float x, float y, float radius, Color c)
    {
      int count = 6 + (int)(radius / 6);
      for (int i = 0; i < count; i++)
      {
        float angle = (i + Random.value) / count * Mathf.PI * 2, speed = radius * Random.Range(1.1f, 1.8f);
        motes.Add(x, y, Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed * .7f, .5f, 6, 2.5f, c);
        if (i % 3 == 0) motes.Add(x + Random.Range(-.4f, .4f) * radius, y + Random.Range(-.25f, .25f) * radius, 0, Random.Range(-45f, -25f), .8f, 5, 2, c);
      }
    }

    void DrawBlasts(float dt)
    {
      for (int i = blasts.Count - 1; i >= 0; i--)
      {
        var b = blasts[i];
        float t = (b.Age += dt) / BurstTime;
        if (t >= 1) { blasts.RemoveAt(i); continue; }
        float width = b.Radius * 2 * (.3f + .7f * Mathf.Sqrt(t));
        Stamp(softDot, b.X, b.Y, width, AirOrder - 1, Look.Alpha(b.Color, .4f * (1 - t)));
        Stamp(b.Radius < 45 ? band : circle, b.X, b.Y, width, AirOrder - 1, Look.Alpha(b.Color, 1 - t));
      }
    }

    void DrawBolts(float dt)
    {
      foreach (var p in flying)
        if (p.Dead && Visible(p.X, p.Y) && InView(p.X, p.Y))
          if (Art.ShotTrail(p, out var spark)) motes.Splash(p.X, p.Y, 6, spark); else motes.Splash(p.X, p.Y, 2, new Color(.95f, .9f, .75f, .7f));
      flying.Clear();
      flying.AddRange(World.Projectiles);
      foreach (var p in World.Projectiles)
      {
        if (!Visible(p.X, p.Y)) continue;
        float angle = Mathf.Atan2(p.Y + 6 - p.Target.Y, p.Target.X - p.X) * Mathf.Rad2Deg;
        bool sheds = Art.ShotTrail(p, out var trail);
        // flames, ice and magic flare as they fly, arrows quiver
        float beat = Mathf.Sin(clock * 26 + p.Damage);
        Stamp(Art.Centered(Art.ShotName(p)), p.X, p.Y, (p.Magic ? 30 : 25) * (sheds ? 1 + .09f * beat : 1), AirOrder, Art.ShotColor(p), sheds ? 1 - .1f * beat : 1, angle + (sheds ? 0 : beat * 2));
        if (sheds && InView(p.X, p.Y)) for (int n = Motes.Due(20, dt); n > 0; n--) motes.Twinkle(p.X, p.Y, 4, trail);
      }
    }

    /// <summary>Unexplored land is hidden, land nobody has watched for a while is dim, and both change gradually.</summary>
    void PaintFog(float dt)
    {
      if ((fogIn -= dt) > 0) return;
      fogIn = .1f;
      int step = dt > 100 ? 255 : 14;
      for (int row = 0; row < Sim.Map.Rows; row++)
        for (int column = 0; column < Sim.Map.Columns; column++)
        {
          int tile = row * Sim.Map.Columns + column, at = (Sim.Map.Rows - 1 - row) * Sim.Map.Columns + column;
          int want = Watching ? 0 : Kingdom.Explored[tile] == 0 ? 255 : World.Time - Kingdom.LastSeen[tile] < ForgetAfter ? 0 : 120;
          fog[at].a = (byte)(fog[at].a < want ? Mathf.Min(want, fog[at].a + step) : Mathf.Max(want, fog[at].a - step));
        }
      FogTexture.SetPixels32(fog);
      FogTexture.Apply(false);
    }
  }
}
