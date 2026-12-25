using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Paints the ground of a region, and the soft shapes for shadows, smoke and rings.</summary>
  public static class Scenery
  {
    /// <summary>Map pixels per ground pixel.</summary>
    const int Grain = 3;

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

    /// <summary>A soft white disc for shadows and smoke.</summary>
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

    /// <summary>
    /// A small sharp white shape with a dark rim, so that it can be told from any ground once it is coloured.
    /// The edge is below 0 inside the shape and grows with the distance from it, on a square from -1 to 1 with y pointing up.
    /// </summary>
    public static Texture2D Sign(int size, float rim, System.Func<float, float, float> edge)
    {
      var p = new Color32[size * size];
      float pixel = 2f / size;
      for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
          float off = edge((x + .5f) * pixel - 1, (y + .5f) * pixel - 1), white = Mathf.Clamp01(.5f - off / pixel), all = Mathf.Clamp01(.5f + (rim - off) / pixel);
          byte shade = (byte)(255 * white);
          p[y * size + x] = new Color32(shade, shade, shade, (byte)(255 * all * (.7f + .3f * white)));
        }
      return Finish(p, size, size);
    }

    public static Texture2D Picture(Color32[] pixels, int w, int h) => Finish(pixels, w, h);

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
    static Color32 Blend(Color32 a, Color32 b, float t) => t <= 0 ? a : new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), 255);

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
