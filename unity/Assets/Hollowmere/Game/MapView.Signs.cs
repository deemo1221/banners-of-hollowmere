using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // Small signs on and around someone that show what is at work on them: hexes piling up, afflictions, marks, Momentum. The same ones as in the browser game.
  public sealed partial class MapView
  {
    /// <summary>Above the night, so that signs, skills and links stay bright in the dark, and below the fog.</summary>
    const int EffectOrder = 31400, SignOrder = 31500;
    /// <summary>The hex that bursts, as in World.Casters.cs.</summary>
    const int HexesToBurst = 3;
    const float HexPops = .3f, HexSize = 9;

    static readonly Color HexViolet = Look.Hex("#c9a2ff"), HexEmpty = new Color(.3f, .24f, .4f, .75f), MarkRed = Look.Hex("#ff4a3a"), MadPink = Look.Hex("#ff5aff"), StunYellow = Look.Hex("#ffe28a"), MomentumRed = Look.Hex("#ff6a4a"),
      TideHigh = Look.Hex("#6accff"), TideLow = Look.Hex("#2f6ae0");
    static readonly (EffectKind Kind, Color Color)[] AfflictionColors =
    {
      (EffectKind.Rot, Look.Hex("#7aff5a")), (EffectKind.Wither, Look.Hex("#b070ff")), (EffectKind.Frailty, Look.Hex("#ff6a8a")), (EffectKind.Chill, Look.Hex("#9fdcff")),
    };

    Sprite bead, pip, flame, crosshair, stroke;

    void MakeSigns()
    {
      bead = Art.Middle(Scenery.Sign(32, .22f, (x, y) => Mathf.Sqrt(x * x + y * y) - .68f));
      pip = Art.Middle(Scenery.Sign(32, .24f, (x, y) => Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) - .66f));
      flame = Art.Middle(Scenery.Sign(32, .16f, (x, y) => Mathf.Max(-.62f - y, Mathf.Abs(x) * .9f + (y - .7f) * .435f)));
      crosshair = Art.Middle(Scenery.Sign(64, .09f, (x, y) =>
      {
        float away = Mathf.Sqrt(x * x + y * y), tick = Mathf.Max(Mathf.Min(Mathf.Abs(x), Mathf.Abs(y)) - .06f, Mathf.Abs(away - .6f) - .28f);
        return Mathf.Min(Mathf.Abs(away - .56f) - .07f, tick);
      }));
      // the ends are cut off straight, so that pieces of a curve join
      stroke = Art.Middle(Scenery.Sign(16, .3f, (x, y) => Mathf.Abs(y) - .55f));
    }

    /// <summary>Signs grow a little on a map that is zoomed out, so that they can still be made out.</summary>
    float SignSize => Mathf.Clamp(1.3f * Ratio * Look.Scale, 1, 1.8f);

    void DrawSigns(Unit u, Figure f, float foot)
    {
      float now = World.Time, size = SignSize, top = f.Y - (u is Hero ? 30 : u is Monster ? u.Radius * 2 + 12 : 24); // where the health bar is
      if (u.Effects.Count > 0) DrawAfflictions(u, f, size);
      if (u.StunnedUntil > now) Circling(f.X, top - 8 * size, StunYellow, 6, size);
      if (u is Hero h) DrawHeroSigns(h, f, top, size);
      if (!(u is Monster m)) return;
      if (m.Feels(EffectKind.Mark, now) > 0) Stamp(crosshair, f.X, top - 11 * size, 17 * size, SignOrder, MarkRed);
      if (m.MadUntil > now && !m.Turncoat) Circling(f.X, top - 8 * size, MadPink, 5, size);
      DrawHexes(m, f, f.Y + foot + 6 * size, size);
    }

    /// <summary>Three places below the feet that fill up. When the last one fills, the hexes burst.</summary>
    void DrawHexes(Monster m, Figure f, float y, float size)
    {
      if (m.Hexes > f.Hexes) f.HexedAt = clock;
      f.Hexes = m.Hexes;
      if (m.Hexes == 0) return;
      float pop = 1 + .5f * Mathf.Clamp01(1 - (clock - f.HexedAt) / HexPops);
      for (int i = 0; i < HexesToBurst; i++)
        Stamp(pip, f.X + (i - (HexesToBurst - 1) / 2f) * HexSize * size, y, HexSize * size * (i == m.Hexes - 1 ? pop : 1), SignOrder + (i < m.Hexes ? 1 : 0), i < m.Hexes ? HexViolet : HexEmpty);
    }

    /// <summary>One bead for each affliction circles whoever suffers it.</summary>
    void DrawAfflictions(Unit u, Figure f, float size)
    {
      int n = 0;
      foreach (var a in AfflictionColors)
      {
        if (u.Feels(a.Kind, World.Time) <= 0) continue;
        float angle = clock * 2 + n++ * 1.6f + u.Id;
        Stamp(bead, f.X + Mathf.Cos(angle) * (u.Radius + 5), f.Y - u.Radius * .6f + Mathf.Sin(angle * 1.3f) * 3, 5.5f * size, SignOrder, a.Color);
      }
    }

    void DrawHeroSigns(Hero h, Figure f, float top, float size)
    {
      float apart = 5.5f * size;
      for (int i = 0; i < h.Momentum; i++) Stamp(flame, f.X + (i - (h.Momentum - 1) / 2f) * apart, top - 5 * size, 7 * size, SignOrder, MomentumRed);
      if (h.Class.Key == "tide") Stamp(band, f.X, f.Y + 6, h.Radius * 2 + 10, MarkOrder, Look.Alpha(h.BothTidesUntil > World.Time || World.HighTide(h) ? TideHigh : TideLow, .95f), .45f);
    }

    /// <summary>Three beads going round above a head.</summary>
    void Circling(float x, float y, Color c, float speed, float size)
    {
      for (int i = 0; i < 3; i++)
      {
        float angle = clock * speed + i * Mathf.PI * 2 / 3;
        Stamp(bead, x + Mathf.Cos(angle) * 8 * size, y + Mathf.Sin(angle) * 2.5f * size, 4.5f * size, SignOrder, c);
      }
    }
  }
}
