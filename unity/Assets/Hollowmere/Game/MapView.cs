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
  public sealed class MapView
  {
    /// <summary>Land nobody has watched for this long goes dim, and monsters there are hidden.</summary>
    const float ForgetAfter = 180;
    const float SwingTime = .28f, BurstTime = .5f, SightTime = 2.5f, FallHeight = 420, GuardSize = .29f, WorkerSize = .27f, VillagerSize = .125f;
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
    readonly Sprite softDot, circle;
    readonly Dictionary<int, Figure> figures = new Dictionary<int, Figure>();
    readonly List<int> gone = new List<int>();
    /// <summary>Pictures of bolts, bones and circles. They are used again every frame instead of being made anew.</summary>
    readonly List<SpriteRenderer> spares = new List<SpriteRenderer>();
    int sparesUsed;
    readonly List<Blast> blasts = new List<Blast>();
    readonly List<Sight> sights = new List<Sight>();
    readonly List<Puff> puffs = new List<Puff>();
    readonly List<SpriteRenderer> trees = new List<SpriteRenderer>();
    readonly List<Object> made = new List<Object>();
    GameObject root;
    Color32[] fog;
    float fogIn;
    int frame, treesCheckedFor;

    sealed class Figure { public Transform Body; public SpriteRenderer Picture, Shadow; public float X, Y; public int Seen; public string Name; }
    sealed class Blast { public float X, Y, Radius, Age; public Color Color; }
    /// <summary>What a god power leaves on the ground for a moment.</summary>
    sealed class Sight { public float X, Y, Radius, Age; public Sprite Picture; }
    sealed class Puff { public SpriteRenderer Picture; public float Age; }

    public MapView(Camera camera)
    {
      this.camera = camera;
      softDot = Art.Middle(Scenery.Dot(32, 1));
      circle = Art.Middle(Scenery.Circle(256, .03f));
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
      made.Clear(); figures.Clear(); spares.Clear(); blasts.Clear(); sights.Clear(); puffs.Clear(); trees.Clear(); Floaters.Clear();
      root = null; World = null; Kingdom = null; GroundTexture = FogTexture = null;
      camera.backgroundColor = Look.Background;
    }

    // ---------- camera ----------

    public float Zoom => camera.orthographicSize;
    public Vector2 Center => new Vector2(camera.transform.position.x * Art.PixelsPerUnit, -camera.transform.position.y * Art.PixelsPerUnit);
    /// <summary>Map pixels per screen pixel.</summary>
    float Ratio => camera.orthographicSize * 2 * Art.PixelsPerUnit / Screen.height;
    public Vector2 ViewSize => new Vector2(Screen.width * Ratio, Screen.height * Ratio);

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

    public Vector2 ToMap(Vector2 pointer) => Center + new Vector2(pointer.x - Screen.width / 2f, pointer.y - Screen.height / 2f) * Ratio;
    public Vector2 ToScreen(float x, float y) => (new Vector2(x, y) - Center) / Ratio + new Vector2(Screen.width / 2f, Screen.height / 2f);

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
        // a power that lasts is drawn for as long as it does, see DrawPowers
        var picture = e.Text == null || World.PowersAtWork.Exists(p => p.Type.Key == e.Text && p.X == e.X && p.Y == e.Y) ? null : Art.Centered(Art.PowerName(e.Text));
        if (picture != null) sights.Add(new Sight { X = e.X, Y = e.Y, Radius = e.Radius, Picture = picture });
      }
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
      PaintFog(dt);
      FellTrees();
      sparesUsed = 0;
      foreach (var c in World.Corpses) if (Visible(c.X, c.Y)) Stamp(Art.Centered(Art.RemainsName(c.Type)), c.X, c.Y, Mathf.Clamp(c.Type.Radius * 2.4f, 20, 48), OrderOf(c.Y) - 20, new Color(1, 1, 1, Mathf.Clamp01((c.Until - World.Time) / 5)));
      foreach (var g in Kingdom.Unburied) if (Visible(g.X, g.Y)) Stamp(Art.Centered(Art.HeadstoneName(g)), g.X, g.Y, 24, OrderOf(g.Y), Color.white);
      foreach (var b in World.Buildings) if (Visible(b)) DrawBuilding(b);
      foreach (var p in World.Places) if (Visible(p)) DrawPlace(p);
      foreach (var l in World.Lairs) if (Visible(l)) DrawLair(l);
      foreach (var h in World.Heroes) if (!h.Inside && Visible(h)) DrawHero(h);
      foreach (var p in World.Pets) if (Visible(p)) { Flag(p); DrawUnit(p, Art.PetName(p), p.Type.SpriteSize, 7); }
      foreach (var t in World.Townsfolk) if (!t.Inside && Visible(t)) DrawUnit(t, Art.TownsmanName(t, Swinging(t)), t.Role == TownRole.Guard ? GuardSize : t.Role == TownRole.Peasant ? WorkerSize : VillagerSize, 6);
      foreach (var m in World.Monsters) if (Visible(m)) DrawMonster(m);
      foreach (var pair in figures) if (pair.Value.Seen != frame) gone.Add(pair.Key);
      foreach (int id in gone) { Object.Destroy(figures[id].Body.gameObject); figures.Remove(id); }
      gone.Clear();
      DrawBolts();
      DrawPowers();
      DrawSights(dt);
      DrawBlasts(dt);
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
      if (f.Name != picture) { f.Name = picture; f.Picture.sprite = Art.Sprite(picture); }
      f.Seen = frame;
      return f;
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

    void DrawBuilding(Building b)
    {
      var f = FigureFor(b, Art.BuildingName(b));
      float width = b.Type.Radius * b.Type.SpriteWidth * Sim.World.BuildingScale;
      f.Body.localPosition = At(b.X, b.Y);
      Stand(f, width, width * .24f, width * .95f);
      f.Picture.sortingOrder = OrderOf(b.Y + width * .12f);
      Color c = b.Ruin ? new Color(.4f, .35f, .32f, .6f + .3f * b.Progress) : b.Done ? Color.white : new Color(.8f, .75f, .65f, .35f + .5f * b.Progress);
      if (b.BurnFor > 0) c = Color.Lerp(c, new Color(1, .5f, .2f), .3f + .2f * Mathf.Sin(World.Time * 12));
      f.Picture.color = Tint(b, c);
    }

    void DrawLair(Lair l)
    {
      var f = FigureFor(l, Art.LairName(l.Type.Key, l.Size));
      float width = l.Size > 0 ? 30 * (2.6f + l.Size * .55f) : l.Radius * l.Type.SpriteWidth;
      f.Body.localPosition = At(l.X, l.Y);
      Stand(f, width, width * .22f, width * .9f);
      f.Picture.sortingOrder = OrderOf(l.Y + width * .1f);
      f.Picture.color = Tint(l, Color.white);
    }

    void DrawPlace(Place p)
    {
      var f = FigureFor(p, Art.PlaceName(p, World.Time));
      float width = p.Radius * 3.2f;
      f.Body.localPosition = At(p.X, p.Y);
      Stand(f, width, width * .24f, 0);
      f.Picture.sortingOrder = OrderOf(p.Y + p.Radius * .4f);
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
      else if (h.ShieldUntil > World.Time) Mark(h, new Color(.85f, .76f, .58f, .9f));
      else if (h.BuffUntil > World.Time) Mark(h, new Color(.7f, .75f, 1, .8f));
      DrawUnit(h, Art.HeroName(h, Swinging(h)), Art.HeroSize(h), 8);
    }

    /// <summary>A circle at the feet of someone under a spell.</summary>
    void Mark(Unit u, Color c) => Stamp(circle, u.X, u.Y + 6, u.Radius * 2 + 14, MarkOrder, c, .5f);

    void DrawMonster(Monster m)
    {
      if (m.MarkedUntil > World.Time) Mark(m, new Color(1, .85f, .35f, .9f));
      string name = Art.MonsterName(m.Type, Swinging(m));
      var sprite = Art.Sprite(name);
      float w = sprite == null ? 1 : sprite.rect.width, h = sprite == null ? 1 : sprite.rect.height;
      DrawUnit(m, name, m.Type.SpriteSize * m.Radius / Mathf.Max(w * .8f, h), m.Radius);
    }

    void DrawUnit(Unit u, string name, float scale, float foot)
    {
      var f = FigureFor(u, name);
      // the rules move things 30 times a second; ease between those steps
      float gap = Mathf.Abs(u.X - f.X) + Mathf.Abs(u.Y - f.Y), ease = gap > 80 ? 1 : 1 - Mathf.Exp(-Time.deltaTime * 22);
      f.X += (u.X - f.X) * ease;
      f.Y += (u.Y - f.Y) * ease;
      f.Body.localPosition = At(f.X, f.Y);
      float width = f.Picture.sprite == null ? 0 : f.Picture.sprite.rect.width * scale;
      Stand(f, width, foot, u.Radius * 2.6f);
      float step = u.Moving ? Mathf.Sin(u.Walked * 11 + u.Id) : 0, swing = Swinging(u) ? Mathf.Sin((World.Time - u.LastAttack) / SwingTime * Mathf.PI) : 0;
      f.Picture.transform.localPosition += new Vector3(swing * u.Facing * 3 / Art.PixelsPerUnit, Mathf.Abs(step) * 2.2f / Art.PixelsPerUnit, 0);
      f.Picture.transform.localRotation = Quaternion.Euler(0, 0, step * 3 - swing * 9 * u.Facing);
      f.Picture.flipX = u.Facing < 0;
      f.Picture.sortingOrder = OrderOf(f.Y + foot);
      f.Picture.color = Tint(u, Under(u));
    }

    /// <summary>The colour of what ails someone, or white.</summary>
    Color Under(Unit u)
    {
      if (u is Monster m && m.MadUntil > World.Time) return new Color(1, .5f, 1);
      if (u.StunnedUntil > World.Time) return new Color(.7f, .7f, .6f);
      if (u.Suffers(AfflictionKind.Chill, World.Time) > 0) return new Color(.65f, .85f, 1);
      return u.Suffers(AfflictionKind.Rot, World.Time) > 0 ? new Color(.7f, 1, .6f) : Color.white;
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
    void DrawPowers()
    {
      foreach (var p in World.PowersAtWork)
      {
        if (!Visible(p.X, p.Y)) continue;
        Color c = Look.Hex(p.Type.Color);
        float beat = .5f + .5f * Mathf.Sin(World.Time * 5), left = p.StartsAt - World.Time;
        Stamp(softDot, p.X, p.Y, p.Type.Radius * 2.2f, MarkOrder - 1, Look.Alpha(c, .3f + .12f * beat));
        Stamp(circle, p.X, p.Y, p.Type.Radius * 2, MarkOrder, Look.Alpha(c, .6f + .4f * beat));
        if (left > 0) Stamp(softDot, p.X + left * 120, p.Y - left / p.Type.Delay * FallHeight, 46, AirOrder, c);
        else
        {
          Stamp(circle, p.X, p.Y, p.Type.Radius * 2 * (1 - World.Time % 1), MarkOrder, Look.Alpha(c, .5f));
          var picture = Art.Centered(Art.PowerName(p.Type.Key));
          if (picture != null) Stamp(picture, p.X, p.Y, PowerWidth(p.Type.Radius), MarkOrder, new Color(1, 1, 1, Mathf.Clamp01((p.EndsAt - World.Time) * 2)));
        }
      }
    }

    /// <summary>The ring in these pictures is a little smaller than the whole picture, see POWER_HALF in tools/unity/cut-sheets.py.</summary>
    static float PowerWidth(float radius) => radius * 2 * 105 / 92;

    void DrawSights(float dt)
    {
      for (int i = sights.Count - 1; i >= 0; i--)
      {
        var s = sights[i];
        if ((s.Age += dt) >= SightTime) { sights.RemoveAt(i); continue; }
        Stamp(s.Picture, s.X, s.Y, PowerWidth(s.Radius), MarkOrder, new Color(1, 1, 1, Mathf.Min(1, s.Age * 8, (SightTime - s.Age) * 1.2f)));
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
        Stamp(circle, b.X, b.Y, width, AirOrder - 1, Look.Alpha(b.Color, 1 - t));
      }
    }

    void DrawBolts()
    {
      foreach (var p in World.Projectiles)
      {
        if (!Visible(p.X, p.Y)) continue;
        float angle = Mathf.Atan2(p.Y + 6 - p.Target.Y, p.Target.X - p.X) * Mathf.Rad2Deg;
        Stamp(Art.Centered(Art.ShotName(p)), p.X, p.Y, p.Magic ? 30 : 25, AirOrder, Art.ShotColor(p), 1, angle);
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
