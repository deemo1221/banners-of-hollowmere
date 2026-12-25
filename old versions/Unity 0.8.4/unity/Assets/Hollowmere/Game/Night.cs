using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>The dark that lies over the map at night, with light around buildings, heroes, guards and shrines. It is one small picture stretched over the view.</summary>
  public sealed class Night
  {
    const int Columns = 224, Rows = 128;
    const float Darkest = .54f, Glow = .16f;
    static readonly Color Sky = new Color32(8, 14, 42, 255), Fire = new Color32(255, 170, 80, 255);

    readonly Color32[] pixels = new Color32[Columns * Rows];
    /// <summary>For each pixel, how much of the dark is left and how warm the light is.</summary>
    readonly float[] dark = new float[Columns * Rows], warm = new float[Columns * Rows];
    Texture2D texture;
    Sprite sprite;
    SpriteRenderer picture;
    float left, top, cell;

    public void Begin(SpriteRenderer renderer)
    {
      picture = renderer;
      texture = new Texture2D(Columns, Rows, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
      sprite = Sprite.Create(texture, new Rect(0, 0, Columns, Rows), new Vector2(0, 1), 1, 0, SpriteMeshType.FullRect);
      picture.sprite = sprite;
      picture.enabled = false;
    }

    public void End()
    {
      if (texture == null) return;
      Object.Destroy(sprite);
      Object.Destroy(texture);
      texture = null; sprite = null; picture = null;
    }

    public void Draw(World w, Vector2 center, Vector2 view, System.Predicate<Entity> seen)
    {
      picture.enabled = w.Dark > .02f;
      if (!picture.enabled) return;
      // the picture moves in whole pixels, or lights would shimmer while the camera pans
      cell = Mathf.Max(view.x / (Columns - 3), view.y / (Rows - 3));
      left = Mathf.Floor((center.x - view.x / 2) / cell - 1) * cell;
      top = Mathf.Floor((center.y - view.y / 2) / cell - 1) * cell;
      for (int i = 0; i < dark.Length; i++) { dark[i] = Darkest * w.Dark; warm[i] = 0; }
      foreach (var b in w.Buildings)
      {
        if (b.Dead || b.Ruin || !b.Done || b.Type.Unlit || !seen(b)) continue;
        bool house = b.Type.Key == "house";
        float reach = b.Type.Key == "keep" ? 230 : house ? 60 : b.Radius * 1.5f + 50;
        Light(b.X, b.Y - b.Radius * .5f, reach, house ? .75f : 1);
        Warm(b.X, b.Y - b.Radius * .5f, reach * .7f, Glow * w.Dark * (.85f + .3f * Mathf.PerlinNoise(w.Time * 2.2f, b.Id * 7.3f))); // firelight is never still
      }
      foreach (var h in w.Heroes) if (!h.Inside && seen(h)) Light(h.X, h.Y - 8, 80, .9f);
      foreach (var t in w.Townsfolk) if (!t.Inside && seen(t)) Light(t.X, t.Y - 6, 45, .7f);
      foreach (var p in w.Places) if (p.Type.Key == "shrine" && p.ReadyAt <= w.Time) Light(p.X, p.Y - 20, 60, .8f);
      for (int i = 0; i < pixels.Length; i++)
      {
        float d = dark[i] * (1 - warm[i]), a = d + warm[i];
        int column = i % Columns, row = Rows - 1 - i / Columns;
        // the fog that hides the land is not darkened, so neither is the empty space around the map
        if (X(column) < 0 || Y(row) < 0 || X(column) > Sim.Map.Width || Y(row) > Sim.Map.Height) a = 0;
        Color c = a <= 0 ? Sky : (Sky * d + Fire * warm[i]) / a;
        c.a = a;
        pixels[i] = c;
      }
      texture.SetPixels32(pixels);
      texture.Apply(false);
      float size = cell / Art.PixelsPerUnit;
      picture.transform.localPosition = new Vector3(left / Art.PixelsPerUnit, -top / Art.PixelsPerUnit, 0);
      picture.transform.localScale = new Vector3(size, size, 1);
    }

    /// <summary>Takes dark away: most in the middle, 60% of that just past halfway, nothing at the edge.</summary>
    void Light(float x, float y, float reach, float strength)
    {
      for (int row = First(y, top, reach); row < Rows && Y(row) < y + reach; row++)
        for (int column = First(x, left, reach); column < Columns && X(column) < x + reach; column++)
        {
          float t = Far(column, row, x, y) / reach;
          if (t < 1) dark[At(column, row)] *= 1 - strength * (t < .55f ? 1 - .4f * t / .55f : .6f * (1 - t) / .45f);
        }
    }

    void Warm(float x, float y, float reach, float strength)
    {
      for (int row = First(y, top, reach); row < Rows && Y(row) < y + reach; row++)
        for (int column = First(x, left, reach); column < Columns && X(column) < x + reach; column++)
        {
          float t = Far(column, row, x, y) / reach;
          if (t < 1) warm[At(column, row)] += (1 - warm[At(column, row)]) * strength * (1 - t);
        }
    }

    float X(int column) => left + (column + .5f) * cell;
    float Y(int row) => top + (row + .5f) * cell;
    int First(float middle, float start, float reach) => Mathf.Max(0, (int)((middle - reach - start) / cell));
    float Far(int column, int row, float x, float y) { float dx = X(column) - x, dy = Y(row) - y; return Mathf.Sqrt(dx * dx + dy * dy); }
    static int At(int column, int row) => (Rows - 1 - row) * Columns + column;
  }
}
