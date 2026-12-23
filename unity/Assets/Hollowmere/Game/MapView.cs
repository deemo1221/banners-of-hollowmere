using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Text drifting up from something that just happened.</summary>
  public sealed class Floater { public float X, Y, Age; public string Text; public Color Color; }

  /// <summary>Draws a world: ground, trees, buildings, people, monsters and fog. It only reads the world and never changes it.</summary>
  public sealed class MapView
  {
    /// <summary>Land nobody has watched for this long goes dim, and monsters there are hidden.</summary>
    const float ForgetAfter = 180;
    const float SwingTime = .28f, HeroSize = .33f, GuardSize = .29f, WorkerSize = .27f;
    const int GroundOrder = -32000, FogOrder = 32000, ShadowOrder = -20000, AirOrder = 30000;
    public const float MinZoom = 5, MaxZoom = 34;

    public World World { get; private set; }
    public Kingdom Kingdom { get; private set; }
    public readonly List<Floater> Floaters = new List<Floater>();
    public Texture2D GroundTexture { get; private set; }
    public Texture2D FogTexture { get; private set; }

    readonly Camera camera;
    readonly Sprite dot, softDot;
    readonly Dictionary<int, Figure> figures = new Dictionary<int, Figure>();
    readonly List<int> gone = new List<int>();
    readonly List<SpriteRenderer> bolts = new List<SpriteRenderer>();
    readonly List<Puff> puffs = new List<Puff>();
    readonly List<SpriteRenderer> trees = new List<SpriteRenderer>();
    readonly List<Object> made = new List<Object>();
    GameObject root;
    Color32[] fog;
    float fogIn;
    int frame, treesCheckedFor;

    sealed class Figure { public Transform Body; public SpriteRenderer Picture, Shadow; public float X, Y; public int Seen; public string Name; }
    sealed class Puff { public SpriteRenderer Picture; public float Age; }

    public MapView(Camera camera)
    {
      this.camera = camera;
      dot = Middle(Scenery.Dot(16, .35f));
      softDot = Middle(Scenery.Dot(32, 1));
    }

    static Sprite Middle(Texture2D t) => Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), t.width, 0, SpriteMeshType.FullRect);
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
      var kinds = new Sprite[6];
      for (int i = 0; i < kinds.Length; i++)
      {
        var t = Scenery.Tree(World.Region, World.Setup.Seed + 10 + i);
        made.Add(t);
        made.Add(kinds[i] = Art.Standing(t));
      }
      for (int i = 0; i < World.Region.TreeCount; i++)
      {
        float x = 20 + (float)random.NextDouble() * (Sim.Map.Width - 40), y = 20 + (float)random.NextDouble() * (Sim.Map.Height - 40);
        if (Kingdom.Keep.Distance(x, y) < 260 || World.Lairs.Exists(l => l.Distance(x, y) < l.Radius + 60)) continue;
        var r = NewPicture("Tree", kinds[random.Next(kinds.Length)], OrderOf(y));
        r.transform.localPosition = At(x, y);
        float size = .5f + (float)random.NextDouble() * .4f;
        r.transform.localScale = new Vector3(size, size, 1);
        trees.Add(r);
      }
      treesCheckedFor = 0;
    }

    /// <summary>Trees standing where a building goes up are felled.</summary>
    void FellTrees()
    {
      int newest = 0;
      foreach (var b in World.Buildings) newest = Mathf.Max(newest, b.Id);
      if (newest == treesCheckedFor) return;
      treesCheckedFor = newest;
      foreach (var t in trees)
      {
        if (!t.enabled) continue;
        var p = t.transform.localPosition;
        float x = p.x * Art.PixelsPerUnit, y = -p.y * Art.PixelsPerUnit;
        if (World.Buildings.Exists(b => b.Distance(x, y) < b.Radius + 26)) t.enabled = false;
      }
    }

    public void Clear()
    {
      if (root != null) Object.Destroy(root);
      foreach (var o in made) Object.Destroy(o);
      made.Clear(); figures.Clear(); bolts.Clear(); puffs.Clear(); trees.Clear(); Floaters.Clear();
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

    public bool Visible(float x, float y) => Kingdom.Seen(x, y) && World.Time - Kingdom.LastSeen[Sim.Map.Tile(x, y)] < ForgetAfter;
    public bool Visible(Entity e) => e.Kingdom == Kingdom || (e is Lair ? Kingdom.Seen(e.X, e.Y) : Visible(e.X, e.Y));

    public Entity Find(Vector2 at)
    {
      Entity best = null;
      float bestScore = 1;
      Consider(World.Heroes, 14); Consider(World.Monsters, 12); Consider(World.Townsfolk, 10); Consider(World.Lairs, 8); Consider(World.Buildings, 4);
      return best;

      void Consider<T>(List<T> list, float grace) where T : Entity
      {
        if (best != null) return;
        foreach (var e in list)
        {
          if (e.Dead || e is Unit u && u.Inside || !Visible(e)) continue;
          float height = e is Building || e is Lair ? e.Radius * .5f : 8;
          float score = e.Distance(at.x, at.y + height) / (e.Radius + grace);
          if (score < bestScore) { bestScore = score; best = e; }
        }
      }
    }

    // ---------- drawing ----------

    public void Show(GameEvent e)
    {
      if (!Visible(e.X, e.Y)) return;
      if (e.Kind == EventKind.Text) { if (Floaters.Count < 80) Floaters.Add(new Floater { X = e.X, Y = e.Y, Text = e.Text, Color = Look.Hex(e.Color) }); }
      else if (e.Kind == EventKind.Puff && puffs.Count < 60)
      {
        var r = NewPicture("Puff", softDot, AirOrder);
        r.transform.localPosition = At(e.X, e.Y - 6);
        puffs.Add(new Puff { Picture = r });
      }
    }

    public void Draw(float dt)
    {
      if (World == null) return;
      frame++;
      PaintFog(dt);
      FellTrees();
      foreach (var b in World.Buildings) DrawBuilding(b);
      foreach (var l in World.Lairs) if (Visible(l)) DrawLair(l);
      foreach (var h in World.Heroes) if (!h.Inside) DrawUnit(h, Art.HeroName(h, Swinging(h)), HeroSize, 8);
      foreach (var t in World.Townsfolk) if (!t.Inside) DrawUnit(t, Art.TownsmanName(t, Swinging(t)), t.Role == TownRole.Guard ? GuardSize : WorkerSize, 6);
      foreach (var m in World.Monsters) if (Visible(m)) DrawMonster(m);
      foreach (var pair in figures) if (pair.Value.Seen != frame) gone.Add(pair.Key);
      foreach (int id in gone) { Object.Destroy(figures[id].Body.gameObject); figures.Remove(id); }
      gone.Clear();
      DrawBolts();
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
    static void Place(Figure f, float width, float bottom, float shadowWidth)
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
      var f = FigureFor(b, Art.BuildingName(b.Type.Key, b.Type.Shop ? b.Kingdom.ShopTiers[b.Type.Key] : b.Kingdom.KeepTier, b.Kingdom.Faith, b.Armed));
      float width = b.Type.Radius * b.Type.SpriteWidth * Sim.World.BuildingScale;
      f.Body.localPosition = At(b.X, b.Y);
      Place(f, width, width * .24f, width * .95f);
      f.Picture.sortingOrder = OrderOf(b.Y + width * .12f);
      Color c = b.Ruin ? new Color(.4f, .35f, .32f, .6f + .3f * b.Progress) : b.Done ? Color.white : new Color(.8f, .75f, .65f, .35f + .5f * b.Progress);
      if (b.BurnFor > 0) c = Color.Lerp(c, new Color(1, .5f, .2f), .3f + .2f * Mathf.Sin(World.Time * 12));
      f.Picture.color = Tint(b, c);
    }

    void DrawLair(Lair l)
    {
      int size = 0;
      if (l.Type.Key == "warren") foreach (var m in World.Monsters) if (m.Home == l && !m.Raiding) size++;
      size = 1 + size / 2;
      var f = FigureFor(l, Art.LairName(l.Type.Key, size));
      float width = l.Type.Key == "warren" ? 30 * (2.6f + size * .55f) : l.Radius * l.Type.SpriteWidth;
      f.Body.localPosition = At(l.X, l.Y);
      Place(f, width, width * .22f, width * .9f);
      f.Picture.sortingOrder = OrderOf(l.Y + width * .1f);
      f.Picture.color = Tint(l, Color.white);
    }

    void DrawMonster(Monster m)
    {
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
      Place(f, width, foot, u.Radius * 2.6f);
      float step = u.Moving ? Mathf.Sin(u.Walked * 11 + u.Id) : 0, swing = Swinging(u) ? Mathf.Sin((World.Time - u.LastAttack) / SwingTime * Mathf.PI) : 0;
      f.Picture.transform.localPosition += new Vector3(swing * u.Facing * 3 / Art.PixelsPerUnit, Mathf.Abs(step) * 2.2f / Art.PixelsPerUnit, 0);
      f.Picture.transform.localRotation = Quaternion.Euler(0, 0, step * 3 - swing * 9 * u.Facing);
      f.Picture.flipX = u.Facing < 0;
      f.Picture.sortingOrder = OrderOf(f.Y + foot);
      Color c = u.StunnedUntil > World.Time ? new Color(.7f, .7f, .6f) : u.ChilledUntil > World.Time ? new Color(.65f, .85f, 1) : Color.white;
      f.Picture.color = Tint(u, c);
    }

    void DrawBolts()
    {
      int used = 0;
      foreach (var p in World.Projectiles)
      {
        if (!Visible(p.X, p.Y)) continue;
        if (used == bolts.Count) bolts.Add(NewPicture("Bolt", dot, AirOrder));
        var r = bolts[used++];
        r.enabled = true;
        r.transform.localPosition = At(p.X, p.Y);
        float size = p.Magic ? .3f : .15f;
        r.transform.localScale = new Vector3(size, size, 1);
        r.color = p.Source is Monster ? new Color(1, .5f, .3f) : p.Magic ? new Color(.78f, .62f, 1) : new Color(.95f, .9f, .75f);
      }
      for (int i = used; i < bolts.Count; i++) bolts[i].enabled = false;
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
          int want = Kingdom.Explored[tile] == 0 ? 255 : World.Time - Kingdom.LastSeen[tile] < ForgetAfter ? 0 : 120;
          fog[at].a = (byte)(fog[at].a < want ? Mathf.Min(want, fog[at].a + step) : Mathf.Max(want, fog[at].a - step));
        }
      FogTexture.SetPixels32(fog);
      FogTexture.Apply(false);
    }
  }
}
