using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Paints the ground and trees of a region.</summary>
  public static class Scenery
  {
    /// <summary>Map pixels per ground pixel.</summary>
    const int Grain = 3;
    static readonly string[] PineNeedles = { "#2f4f3f", "#3a5f4c", "#46705a", "#7f9c93", "#c9d8dc" };

    public static Texture2D Ground(Region region, int seed)
    {
      int w = (int)Map.Width / Grain, h = (int)Map.Height / Grain;
      Color32 ground = Look.Hex(region.Ground);
      var blotches = Colors(region.Blotches);
      var sand = Colors(region.Sand ?? region.Blotches); // some regions have no bare earth of their own
      var specks = Colors(region.Specks);
      var random = new System.Random(seed);
      var broad = new Field(random, w, h, 46);
      var patches = new Field[blotches.Length];
      for (int i = 0; i < patches.Length; i++) patches[i] = new Field(random, w, h, 30 + i * 9);
      var fine = new Field(random, w, h, 7);
      var dirt = new Field(random, w, h, 60);
      var pixels = new Color32[w * h];
      for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
          Color32 c = ground;
          float rough = fine.At(x, y) * .22f;
          for (int i = 0; i < patches.Length; i++) c = Blend(c, blotches[i], Edge(patches[i].At(x, y) + rough, .62f, .74f) * .75f);
          // trodden earth around the Keep, and scattered bare patches in the wilds
          float dx = (x * Grain - Map.Width / 2) / 330f, dy = (y * Grain - Map.Height / 2) / 250f;
          float bare = Mathf.Max(Edge(1 - (dx * dx + dy * dy) + (dirt.At(x, y) - .5f) * 1.2f + rough, .25f, .6f) * .8f, Edge(dirt.At(x, y) + rough, .86f, .96f) * .7f);
          if (bare > 0) c = Blend(c, Between(sand, broad.At(x, y)), bare);
          int shade = (int)((broad.At(x, y) - .5f) * 16 + (fine.At(x, y) - .5f) * 10);
          if (random.Next(60) == 0) c = Blend(c, specks[random.Next(specks.Length)], .5f);
          pixels[(h - 1 - y) * w + x] = new Color32(Lift(c.r, shade), Lift(c.g, shade), Lift(c.b, shade), 255);
        }
      return Finish(pixels, w, h);
    }

    /// <summary>A tree of the region's kind: "oak", "pine" or "dead".</summary>
    public static Texture2D Tree(Region region, int seed)
    {
      const int w = 72, h = 96;
      var random = new System.Random(seed);
      var leaves = Colors(region.Leaves ?? PineNeedles);
      var p = new Color32[w * h];
      Color32 trunk = Look.Hex(region.Tree == "dead" ? "#2a201c" : "#5a4028");
      Disc(p, w, w / 2, 6, 22, 6, new Color32(0, 0, 0, 70));
      Limb(p, w, w / 2, 6, w / 2 + random.Next(-3, 4), region.Tree == "dead" ? 62 : 44, region.Tree == "dead" ? 4 : 5, trunk);
      if (region.Tree == "pine")
      {
        for (int layer = 0; layer < 5; layer++)
        {
          int bottom = 20 + layer * 13, half = 27 - layer * 5;
          for (int y = 0; y < 24; y++)
          {
            int reach = half * (24 - y) / 24;
            for (int x = -reach; x <= reach; x++) Set(p, w, w / 2 + x, bottom + y, Tint(leaves[layer % leaves.Length], (x < 0 ? 12 : -10) + random.Next(-7, 8)));
          }
        }
      }
      else if (region.Tree == "dead")
      {
        for (int i = 0; i < 8; i++)
        {
          int from = 26 + i * 5, side = i % 2 == 0 ? 1 : -1;
          Limb(p, w, w / 2, from, w / 2 + side * random.Next(12, 28), from + random.Next(10, 24), 2, Tint(trunk, 14));
        }
      }
      else
        for (int i = 0; i < 26; i++)
        {
          float a = (float)random.NextDouble() * Mathf.PI * 2, d = (float)random.NextDouble() * 19;
          int cx = w / 2 + (int)(Mathf.Cos(a) * d * 1.1f), cy = 60 + (int)(Mathf.Sin(a) * d);
          Disc(p, w, cx, cy, 12, 11, Tint(leaves[random.Next(leaves.Length)], (cy - 60) / 2 - (cx - w / 2) / 3));
        }
      return Finish(p, w, h);
    }

    /// <summary>A soft white disc for shadows, smoke, bolts and rings.</summary>
    public static Texture2D Dot(int size, float softness)
    {
      var p = new Color32[size * size];
      for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
          float dx = (x + .5f) / size * 2 - 1, dy = (y + .5f) / size * 2 - 1;
          p[y * size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01((1 - Mathf.Sqrt(dx * dx + dy * dy)) / softness)));
        }
      return Finish(p, size, size);
    }

    /// <summary>A soft white circle outline for blasts and god powers.</summary>
    public static Texture2D Circle(int size, float thickness)
    {
      var p = new Color32[size * size];
      for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
          float dx = (x + .5f) / size * 2 - 1, dy = (y + .5f) / size * 2 - 1, off = Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - (1 - thickness)) / thickness;
          p[y * size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(1.3f * (1 - off))));
        }
      return Finish(p, size, size);
    }

    /// <summary>What is left of a monster.</summary>
    public static Texture2D Bones()
    {
      const int w = 24, h = 14;
      var p = new Color32[w * h];
      Color32 bone = Look.Hex("#d8ceb4"), shade = Look.Hex("#8f8468");
      Limb(p, w, 3, 3, 20, 7, 2, shade);
      Limb(p, w, 3, 8, 20, 3, 2, bone);
      Disc(p, w, 11, 8, 4, 4, bone);
      Set(p, w, 9, 8, shade); Set(p, w, 13, 8, shade);
      return Finish(p, w, h);
    }

    /// <summary>Marks where a hero fell until there is a graveyard.</summary>
    public static Texture2D Headstone()
    {
      const int w = 16, h = 20;
      var p = new Color32[w * h];
      Color32 stone = Look.Hex("#a7a49a"), dark = Look.Hex("#7c796f");
      Disc(p, w, 8, 3, 7, 2, new Color32(0, 0, 0, 80));
      Disc(p, w, 8, 13, 5, 5, stone);
      for (int y = 3; y < 13; y++) for (int x = 3; x < 14; x++) Set(p, w, x, y, x > 11 ? dark : stone);
      for (int y = 7; y < 15; y++) Set(p, w, 8, y, dark);
      for (int x = 6; x < 11; x++) Set(p, w, x, 12, dark);
      return Finish(p, w, h);
    }

    static Texture2D Finish(Color32[] pixels, int w, int h)
    {
      var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
      t.SetPixels32(pixels);
      t.Apply(false, false);
      return t;
    }

    static Color32[] Colors(string[] list)
    {
      var c = new Color32[list.Length];
      for (int i = 0; i < c.Length; i++) c[i] = Look.Hex(list[i]);
      return c;
    }

    /// <summary>A colour from anywhere along the list, 0 to 1.</summary>
    static Color32 Between(Color32[] list, float at)
    {
      float place = Mathf.Clamp01(at) * (list.Length - 1);
      int i = Mathf.Min((int)place, list.Length - 1);
      return Blend(list[i], list[Mathf.Min(i + 1, list.Length - 1)], place - i);
    }

    static float Edge(float v, float from, float to) { v = Mathf.Clamp01((v - from) / (to - from)); return v * v * (3 - 2 * v); }
    static byte Lift(int v, int by) => (byte)Mathf.Clamp(v + by, 0, 255);
    static Color32 Tint(Color32 c, int by) => new Color32(Lift(c.r, by), Lift(c.g, by), Lift(c.b, by), c.a);
    static Color32 Blend(Color32 a, Color32 b, float t) => t <= 0 ? a : new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), 255);

    static void Set(Color32[] p, int w, int x, int y, Color32 c) { if (x >= 0 && x < w && y >= 0 && y * w + x < p.Length) p[y * w + x] = c; }

    static void Disc(Color32[] p, int w, int cx, int cy, int rx, int ry, Color32 c)
    {
      for (int y = -ry; y <= ry; y++)
        for (int x = -rx; x <= rx; x++)
          if (x * x * ry * ry + y * y * rx * rx <= rx * rx * ry * ry) Set(p, w, cx + x, cy + y, c);
    }

    static void Limb(Color32[] p, int w, int x0, int y0, int x1, int y1, int thick, Color32 c)
    {
      int steps = Mathf.Max(1, Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)));
      for (int i = 0; i <= steps; i++)
      {
        int r = Mathf.Max(1, thick - thick * i / (steps + 1) / 2);
        Disc(p, w, x0 + (x1 - x0) * i / steps, y0 + (y1 - y0) * i / steps, r, r, c);
      }
    }

    /// <summary>Smooth random bumps between 0 and 1, about one every "cell" pixels.</summary>
    sealed class Field
    {
      readonly float[] points;
      readonly int across, cell;

      public Field(System.Random random, int w, int h, int cell)
      {
        this.cell = cell;
        across = w / cell + 2;
        points = new float[across * (h / cell + 2)];
        for (int i = 0; i < points.Length; i++) points[i] = (float)random.NextDouble();
      }

      public float At(int x, int y)
      {
        int cx = x / cell, cy = y / cell, i = cy * across + cx;
        float u = (x - cx * cell) / (float)cell, v = (y - cy * cell) / (float)cell;
        u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        float top = points[i] + (points[i + 1] - points[i]) * u, bottom = points[i + across] + (points[i + across + 1] - points[i + across]) * u;
        return top + (bottom - top) * v;
      }
    }
  }
}
