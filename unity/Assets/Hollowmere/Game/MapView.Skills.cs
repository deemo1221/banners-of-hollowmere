using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // What a skill looks like when it is used, and lines between two who do something to each other. The pictures are those of the browser game (drawSk).
  public sealed partial class MapView
  {
    const float LinkTime = .45f;
    const int CastsAtOnce = 40, LinksAtOnce = 60;
    /// <summary>Circles on the ground are drawn this much flatter than they are wide.</summary>
    const float Lying = .55f;
    /// <summary>The strongest part of a skill colour is at least this bright.</summary>
    const float Brightest = .75f;
    const float Turn = Mathf.PI * 2;

    sealed class Cast { public string Picture; public float X, Y, ToX, ToY, Radius, Size, Age, Lasts; public int Facing; public Color Color; }
    sealed class LinkLine { public float X, Y, ToX, ToY, Age; public Color Color; public bool Lightning; }
    readonly List<Cast> casts = new List<Cast>();
    readonly List<LinkLine> links = new List<LinkLine>();

    void ShowCast(GameEvent e)
    {
      if (casts.Count >= CastsAtOnce || !InView(e.X, e.Y) && !InView(e.ToX, e.ToY)) return;
      string picture = e.Skill.Picture ?? UsualPicture(e.Skill.Ability);
      if (picture != null) casts.Add(new Cast { Picture = picture, X = e.X, Y = e.Y, ToX = e.ToX, ToY = e.ToY, Radius = e.Radius, Size = e.Skill.PictureSize, Lasts = LastsFor(picture), Facing = e.ToX < e.X ? -1 : 1, Color = Bright(Look.Hex(e.Color)) });
    }

    /// <summary>A dark colour would show as nothing but its rim.</summary>
    static Color Bright(Color c)
    {
      float most = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
      return most >= Brightest || most <= 0 ? c : new Color(c.r * Brightest / most, c.g * Brightest / most, c.b * Brightest / most, c.a);
    }

    void ShowLink(GameEvent e)
    {
      if (links.Count >= LinksAtOnce || !Visible(e.ToX, e.ToY) || !InView(e.X, e.Y) && !InView(e.ToX, e.ToY)) return;
      links.Add(new LinkLine { X = e.X, Y = e.Y - 9, ToX = e.ToX, ToY = e.ToY - 7, Color = Look.Hex(e.Color), Lightning = e.Text == "lightning" });
    }

    /// <summary>For skills the browser game has no picture for.</summary>
    static string UsualPicture(Ability a)
    {
      switch (a.Kind)
      {
        case AbilityKind.Strike: return "slash";
        case AbilityKind.Area: return a.AtFoe ? "burst" : "nova";
        case AbilityKind.Curse: return "cloud";
        case AbilityKind.Volley: return "fan";
        case AbilityKind.HealSelf: case AbilityKind.HealGroup: return "heal";
        case AbilityKind.Shield: return "shield";
        case AbilityKind.Buff: return "banner";
        case AbilityKind.Save: return "pillar";
        case AbilityKind.Taunt: return "roar";
        case AbilityKind.Leap: return "blink";
        default: return null;
      }
    }

    static float LastsFor(string picture)
    {
      switch (picture)
      {
        case "cloud": return 1.2f;
        case "vines": case "dome": return 1;
        case "rain": case "pillar": case "banner": case "heal": return .9f;
        default: return .5f;
      }
    }

    void DrawCasts(float dt)
    {
      for (int i = casts.Count - 1; i >= 0; i--)
      {
        var c = casts[i];
        if ((c.Age += dt) >= c.Lasts) { casts.RemoveAt(i); continue; }
        DrawCast(c, c.Age / c.Lasts);
      }
    }

    void DrawLinks(float dt)
    {
      for (int i = links.Count - 1; i >= 0; i--)
      {
        var l = links[i];
        if ((l.Age += dt) >= LinkTime) { links.RemoveAt(i); continue; }
        var c = Look.Alpha(l.Color, Mathf.Clamp01(2 * (1 - l.Age / LinkTime)));
        if (l.Lightning) Lightning(l, c); else Line(l.X, l.Y, l.ToX, l.ToY, 2, c);
        Stamp(softDot, l.ToX, l.ToY, 22, EffectOrder - 1, Look.Alpha(c, .5f * c.a));
      }
    }

    /// <summary>It flickers: the kinks change many times a second, but stand still while the game does.</summary>
    void Lightning(LinkLine l, Color c)
    {
      const int pieces = 5;
      float dx = l.ToX - l.X, dy = l.ToY - l.Y, length = Mathf.Max(1, Mathf.Sqrt(dx * dx + dy * dy)), x = l.X, y = l.Y;
      int flicker = (int)(l.Age * 20);
      for (int i = 1; i <= pieces; i++)
      {
        float t = i / (float)pieces, aside = i == pieces ? 0 : (i % 2 * 2 - 1) * (5 + 3 * Mathf.Sin(i * 12.9f + flicker * 7.7f + l.X));
        float nextX = l.X + dx * t - dy / length * aside, nextY = l.Y + dy * t + dx / length * aside;
        Line(x, y, nextX, nextY, 2.5f, c);
        x = nextX; y = nextY;
      }
    }

    // ---------- strokes ----------

    void Line(float x, float y, float toX, float toY, float thick, Color c)
    {
      float dx = toX - x, dy = toY - y, length = Mathf.Sqrt(dx * dx + dy * dy);
      if (length < .1f) return;
      thick *= SignSize;
      Stamp(stroke, (x + toX) / 2, (y + toY) / 2, length, EffectOrder, c, thick * 1.8f / length, Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg); // the rim takes up the rest
    }

    void Arc(float x, float y, float wide, float high, float from, float to, float thick, Color c)
    {
      int pieces = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(to - from) * 5), 3, 24);
      for (int i = 0; i < pieces; i++)
      {
        float a = Mathf.Lerp(from, to, i / (float)pieces), b = Mathf.Lerp(from, to, (i + 1) / (float)pieces);
        Line(x + Mathf.Cos(a) * wide, y + Mathf.Sin(a) * high, x + Mathf.Cos(b) * wide, y + Mathf.Sin(b) * high, thick, c);
      }
    }

    void Hoop(float x, float y, float radius, float flat, Color c) => Stamp(radius < 45 ? band : circle, x, y, radius * 2, EffectOrder, c, flat);
    void Glow(float x, float y, float radius, Color c, float flat = 1) => Stamp(softDot, x, y, radius * 2.4f, EffectOrder - 1, c, flat);
    /// <summary>Light falling on a spot, soft at the sides.</summary>
    void Beam(float x, float bottom, float height, float width, Color c)
    {
      Stamp(softDot, x, bottom - height * .45f, width * 2, EffectOrder - 1, Look.Alpha(c, c.a * .7f), height * 1.15f / (width * 2));
      Stamp(softDot, x, bottom - height * .45f, width, EffectOrder - 1, c, height * 1.15f / width);
    }
    void Cross(float x, float y, float size, Color c) { Line(x - size, y, x + size, y, 2, c); Line(x, y - size, x, y + size, 2, c); }

    // ---------- pictures ----------

    /// <summary>p goes from 0 to 1 over its time. Angles go clockwise, because y points down.</summary>
    void DrawCast(Cast s, float p)
    {
      float shown = Mathf.Clamp01((1 - p) * 1.6f), size = s.Size, r = s.Radius, x = s.X, y = s.Y, tx = s.ToX, ty = s.ToY;
      Color c = Look.Alpha(s.Color, shown), faint = Look.Alpha(s.Color, shown * .45f);
      switch (s.Picture)
      {
        case "slash":
        {
          float from = s.Facing > 0 ? -1.6f : Mathf.PI + 1.6f, sweep = s.Facing * 2.4f * Mathf.Min(1, p * 2);
          Arc(x, y - 6, 18 * size, 18 * size, from, from + sweep, 3 * size, c);
          break;
        }
        case "spin":
          for (int i = 0; i < 3; i++) { float a = p * 12 + i * Turn / 3; Arc(x, y - 4, r * .9f, r * .5f, a, a + 1.2f, 3, c); }
          break;
        case "stars":
          for (int i = 0; i < 6; i++) { float a = i * Turn / 6 + p * 3, away = 9 + p * 18; Cross(tx + Mathf.Cos(a) * away, ty - 8 + Mathf.Sin(a) * away * .6f, 5, c); }
          break;
        case "heal":
          for (int i = 0; i < 10; i++)
          {
            float a = i * Turn / 10, away = r * .8f * (i % 3 + 1) / 3;
            Cross(x + Mathf.Cos(a) * away, y + Mathf.Sin(a) * away * .5f - p * 30 * size, 4, c);
          }
          break;
        case "roar":
          for (int i = 0; i < 3; i++) { float q = (p + i / 3f) % 1; Hoop(x, y - 6, r * q * size, Lying, Look.Alpha(c, shown * (1 - q * q))); }
          break;
        case "smite":
        {
          float high = 120 * (1 - p * .3f);
          Beam(tx, ty, high, 12 * size, c);
          Glow(tx, ty, 18 * size * (.5f + p), c, .45f);
          Hoop(tx, ty, 18 * size * (.5f + p), .45f, c);
          break;
        }
        case "banner":
          Glow(x, y, r, Look.Alpha(c, shown * .3f), Lying);
          Hoop(x, y, r, Lying, faint);
          for (int i = 0; i < 5; i++) Chevron(x + (i - 2) * r * .35f, y - 10 - p * 40 - i % 2 * 8);
          break;
        case "shield":
        {
          float wide = 20 + Mathf.Sin(p * 20) * 1.5f;
          Glow(x, y - 8, wide, Look.Alpha(c, shown * .45f));
          Arc(x, y - 4, wide, wide, Mathf.PI, Turn, 3.5f, c);
          break;
        }
        case "shock":
          Hoop(x, y + 2, r * p, .5f, c);
          for (int i = 0; i < 6; i++)
          {
            float a = i * Turn / 6 + .3f, midX = x + Mathf.Cos(a) * r * p * .5f, midY = y + 2 + Mathf.Sin(a) * r * p * .25f;
            Line(x, y + 2, midX, midY, 2.5f, c);
            Line(midX, midY, x + Mathf.Cos(a + .2f) * r * p, y + 2 + Mathf.Sin(a + .2f) * r * p * .5f, 2.5f, c);
          }
          break;
        case "bolt":
          Line(x, y - 10, tx, ty - 8, 4 * size, c);
          Glow(tx, ty - 8, 8 + p * 10, c);
          break;
        case "frost":
          for (int i = 0; i < 7; i++)
          {
            float a = i * Turn / 7 + p, away = 10 + i % 3 * 4, at = tx + Mathf.Cos(a) * away, down = ty - 6 + Mathf.Sin(a) * away * .5f;
            Line(at, down - 6, at, down + 6, 2.5f, c);
            Line(at - 2.5f, down, at + 2.5f, down, 2, c);
          }
          break;
        case "burst":
        {
          float away = r * size * (.3f + p * .8f);
          Glow(tx, ty, away, faint);
          for (int i = 0; i < 10; i++) { float a = i * Turn / 10; Line(tx + Mathf.Cos(a) * away * .4f, ty + Mathf.Sin(a) * away * .3f, tx + Mathf.Cos(a) * away, ty + Mathf.Sin(a) * away * .7f, 2, c); }
          break;
        }
        case "blink":
        {
          // from where it stood to where it went
          Glow(x, y - 6, 12, faint);
          const int dashes = 6;
          for (int i = 0; i < dashes; i++) { float a = i / (float)dashes, b = (i + .55f) / dashes; Line(Mathf.Lerp(x, tx, a), Mathf.Lerp(y, ty, a) - 6, Mathf.Lerp(x, tx, b), Mathf.Lerp(y, ty, b) - 6, 2, c); }
          break;
        }
        case "rain":
          for (int i = 0; i < 18 * size; i++)
          {
            float at = tx + Mathf.Sin(i * 12.9f) * r, fall = (p * 2 + i * .13f) % 1, down = ty + Mathf.Cos(i * 7.3f) * r * .5f - 60 * (1 - fall);
            Line(at, down, at - 2, down + 10, 1.5f, c);
          }
          break;
        case "pierce": case "pin":
        {
          float dx = tx - x, dy = ty - y, d = Mathf.Max(1, Mathf.Sqrt(dx * dx + dy * dy));
          Line(x, y - 8, tx + dx / d * 40 * size, ty - 8 + dy / d * 40 * size, 3 * size, c);
          if (s.Picture == "pin") Line(tx - 6, ty + 4, tx + 6, ty - 4, 2, c);
          break;
        }
        case "fan":
        {
          float middle = Mathf.Atan2(ty - y, tx - x), away = 18 + p * 30;
          for (int i = -2; i <= 2; i++) { float a = middle + i * .18f; Line(x + Mathf.Cos(a) * 8, y - 8 + Mathf.Sin(a) * 8, x + Mathf.Cos(a) * away, y - 8 + Mathf.Sin(a) * away, 2.5f, c); }
          break;
        }
        case "dome":
          Glow(x, y, r, Look.Alpha(c, shown * .3f), Lying);
          Hoop(x, y, r, Lying, c);
          Arc(x, y, r * .6f, r * .6f, Mathf.PI, Turn, 2, c);
          break;
        case "flash":
          Glow(x, y - 6, r * (.3f + p), Look.Alpha(c, shown * .8f));
          Glow(x, y - 6, r * .35f, Look.Alpha(Color.white, shown * (1 - p)));
          for (int i = 0; i < 8; i++) { float a = i * Turn / 8, near = r * (.25f + p * .3f), far = r * (.4f + p * .6f); Line(x + Mathf.Cos(a) * near, y - 6 + Mathf.Sin(a) * near * .7f, x + Mathf.Cos(a) * far, y - 6 + Mathf.Sin(a) * far * .7f, 2.5f, c); }
          break;
        case "nova":
          Glow(tx, ty, r * p * size, Look.Alpha(c, shown * .4f), Lying);
          Hoop(tx, ty, r * p * size, Lying, c);
          break;
        case "pillar":
          Beam(x, y, 160, 30 * size, Look.Alpha(c, shown * .7f));
          Glow(x, y, 30 * size * p, c, .47f);
          break;
        case "cloud":
          for (int i = 0; i < 8 * size; i++)
          {
            float a = i * Turn / 8 + p, away = r * .6f * (i % 3 + 1) / 3;
            Glow(tx + Mathf.Cos(a) * away, ty - 4 + Mathf.Sin(a) * away * .5f - p * 8, 10 + p * 10, faint);
          }
          break;
        case "vines":
          for (int i = 0; i < 7; i++)
          {
            float a = i * Turn / 7, at = tx + Mathf.Cos(a) * r * .7f, down = ty + Mathf.Sin(a) * r * .4f, up = 18 * Mathf.Min(1, p * 2);
            Line(at, down, at + 3, down - up * .55f, 2.5f, c);
            Line(at + 3, down - up * .55f, at - 2, down - up, 2.5f, c);
          }
          break;
        case "bite":
        {
          float open = 10 * size * (1 - Mathf.Min(1, p * 2));
          Arc(tx, ty - 8 - open, 10 * size, 10 * size, Mathf.PI + .3f, Turn - .3f, 3, c);
          Arc(tx, ty - 4 + open, 10 * size, 10 * size, .3f, Mathf.PI - .3f, 3, c);
          break;
        }
      }

      void Chevron(float at, float down) { Line(at - 5, down + 5, at, down, 2.5f, c); Line(at, down, at + 5, down + 5, 2.5f, c); }
    }
  }
}
