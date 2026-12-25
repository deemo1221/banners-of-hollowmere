using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // The read-out behind the M key, as in the browser game: a graph of defence and attack over the whole game, and the numbers behind it.
  public sealed partial class Hud
  {
    const float ReadOutWidth = 500, ReadOutRow = 19.5f, GraphHeight = 170, AxisLeft = 34, AxisRight = 8, AxisTop = 8, AxisBottom = 20;
    static readonly Color DefenceBlue = Look.Hex("#3987e5"), AttackRed = Look.Hex("#e66767"), ReadOutBack = Look.Alpha(Look.Hex("#14100c"), .9f);
    static readonly int[] MinuteMarks = { 15, 30, 60, 120, 300, 600, 1200, 1800, 3600 };

    /// <summary>Stays as the player left it from one match to the next.</summary>
    bool directors;

    void DrawDirectors()
    {
      var watch = Kingdom.Watch;
      var left = HeroRows(watch);
      var right = MonsterRows(watch);
      const float above = 48 + GraphHeight + 6;
      float top = stage.y + 8 + (Several ? World.Kingdoms.Count * 24 + 16 : 0);
      var r = Cover(new Rect(stage.x + 8, top, ReadOutWidth, above + Mathf.Max(left.Count, right.Count) * ReadOutRow + 10));
      Look.Box(r, ReadOutBack, Look.Alpha(Look.Gold, .5f), 6);
      DrawGraph(new Rect(r.x + 12, r.y + 6, r.width - 24, above - 12), watch.History);
      float column = (r.width - 48) / 2;
      DrawRows(new Rect(r.x + 12, r.y + above, column, 0), left);
      DrawRows(new Rect(r.xMax - 12 - column, r.y + above, column, 0), right);
    }

    // ---------- the numbers ----------

    /// <summary>A line with a value, or a heading when it has none.</summary>
    static void DrawRows(Rect at, List<(string label, string value)> rows)
    {
      float y = at.y;
      foreach (var (label, value) in rows)
      {
        var line = new Rect(at.x, y, at.width, ReadOutRow);
        if (value == null) Look.Text(line, label, 14, Look.Gold, TextAnchor.MiddleLeft, Lettering.Bold, false);
        else
        {
          Look.Text(line, label, 14, Look.Ink, TextAnchor.MiddleLeft, Lettering.Regular, false);
          Look.Text(line, value, 14, Look.Ink, TextAnchor.MiddleRight, Lettering.Bold, false);
        }
        y += ReadOutRow;
      }
    }

    static string Tenths(float v) => v.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);

    List<(string, string)> HeroRows(TownWatch w)
    {
      string Share(float v) => Tenths(v) + (w.All > 0 ? " (" + Mathf.RoundToInt(v / w.All * 100) + "%)" : "");
      var balance = Sim.World.BalanceOf(Kingdom);
      return new List<(string, string)>
      {
        ("Hero director", null),
        ("Total strength", Tenths(w.All)),
        ("Away from town", Share(w.Away)),
        ("In town", Share(w.Ready + w.Resting)),
        ("   idle", Share(w.Idle)),
        ("   resting or running", Share(w.Resting)),
        ("Defending the town", Tenths(Kingdom.Defence)),
        ("   heroes", Tenths(w.Ready)),
        ("   guards and towers", Tenths(w.GuardsAndTowers)),
        ("Defence wanted", Tenths(Kingdom.DefenceWanted)),
        ("Balance", balance == TownBalance.TooFewHome ? "Too few at home" : balance == TownBalance.TooManyIdle ? "Too many idle" : "Even")
      };
    }

    List<(string, string)> MonsterRows(TownWatch w)
    {
      var rows = new List<(string, string)>
      {
        ("Monster director", null),
        ("Total strength", Tenths(w.Monsters)),
        ("Attacking the town", Tenths(Kingdom.Attack)),
        ("   at the buildings", Tenths(w.AtBuildings)),
        ("   on the way", Tenths(w.OnTheWay))
      };
      if (World.Setup.Mode == MatchMode.Rivals && Several) rows.Add(("   rival heroes", Tenths(w.Rivals)));
      rows.Add(("Hunting heroes", Tenths(w.Hunting)));
      rows.Add(("Attack and spawn speed", "\u00d7" + World.LairSpeed.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)));
      rows.Add(("Attacks", null));
      foreach (var a in World.AttackPlans()) rows.Add((a.Name, a.Sent + " sent" + (a.Next == null ? "" : a.Next <= 0 ? ", due" : ", next " + Mathf.CeilToInt(a.Next.Value) + " s")));
      return rows;
    }

    // ---------- the graph ----------

    void DrawGraph(Rect r, List<WatchPoint> points)
    {
      Look.Text(new Rect(r.x, r.y, r.width, 20), "Defence and attack", 14, Look.Gold, TextAnchor.MiddleLeft, Lettering.Bold, false);
      if (points.Count < 2) { Look.Text(new Rect(r.x, r.y + 20, r.width, 20), "The graph starts once the game is running.", 14, Look.Ink, TextAnchor.MiddleLeft, Lettering.Regular, false); return; }
      var plot = Rect.MinMaxRect(r.x + AxisLeft, r.yMax - GraphHeight + AxisTop, r.xMax - AxisRight, r.yMax - AxisBottom);
      float end = points[points.Count - 1].At, highest = 4;
      foreach (var p in points) highest = Mathf.Max(highest, p.Defence, p.Attack);
      float step = NiceStep(highest / 4), most = Mathf.Ceil(highest / step) * step;
      float X(float time) => plot.x + plot.width * time / end;
      float Y(float strength) => plot.yMax - plot.height * strength / most;

      for (int i = 0; i * step <= most + .01f; i++)
      {
        float y = Y(i * step);
        Look.Fill(new Rect(plot.x, y, plot.width, 1), Look.Alpha(Look.Ink, i == 0 ? .35f : .12f));
        Look.Text(new Rect(r.x, y - 10, AxisLeft - 6, 20), (i * step).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture), 12, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);
      }
      float mark = 7200;
      foreach (int m in MinuteMarks) if (end / m <= 6) { mark = m; break; }
      for (float t = mark; t <= end; t += mark) Look.Text(new Rect(Mathf.Min(X(t), plot.xMax - 12) - 30, plot.yMax + 2, 60, 18), Clock(t), 12, Look.Dim, TextAnchor.MiddleCenter, Lettering.Regular, false);
      Look.Picture(plot, GraphPicture(points, plot, end, most), Color.white);

      var shown = points[points.Count - 1];
      bool pointing = new Rect(r.x, plot.y - AxisTop, r.width, GraphHeight).Contains(pointer);
      if (pointing)
      {
        float time = (pointer.x - plot.x) / plot.width * end;
        foreach (var p in points) if (Mathf.Abs(p.At - time) < Mathf.Abs(shown.At - time)) shown = p;
        Look.Fill(new Rect(X(shown.At) - .5f, plot.y, 1, plot.height), Look.Alpha(Look.Ink, .5f));
        Dot(shown.Defence, DefenceBlue);
        Dot(shown.Attack, AttackRed);
      }
      float x = r.x;
      Legend("Defending the town", shown.Defence, DefenceBlue);
      Legend("Attacking monsters", shown.Attack, AttackRed);
      Look.Text(new Rect(r.x, r.y + 20, r.width, 20), pointing ? "at " + Clock(shown.At) : "now", 14, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);

      void Dot(float strength, Color c)
      {
        Look.Shape(new Rect(X(shown.At) - 6, Y(strength) - 6, 12, 12), ReadOutBack, 6);
        Look.Shape(new Rect(X(shown.At) - 4, Y(strength) - 4, 8, 8), c, 4);
      }
      void Legend(string text, float strength, Color c)
      {
        Look.Shape(new Rect(x, r.y + 28.5f, 14, 3), c, 1.5f);
        x += 20;
        Write(text, Lettering.Regular, 4);
        Write(Tenths(strength), Lettering.Bold, 16);
      }
      void Write(string text, Lettering letters, float after)
      {
        float width = Look.WidthOf(text, 14, letters);
        Look.Text(new Rect(x, r.y + 20, width + 4, 20), text, 14, Look.Ink, TextAnchor.MiddleLeft, letters, false);
        x += width + after;
      }
    }

    /// <summary>1, 2 or 5 with some zeros, and at least this much.</summary>
    static float NiceStep(float least)
    {
      float ten = Mathf.Pow(10, Mathf.Floor(Mathf.Log10(least)));
      foreach (int n in new[] { 1, 2, 5 }) if (n * ten >= least) return n * ten;
      return 10 * ten;
    }

    Texture2D graph;
    Color32[] graphPixels;
    (List<WatchPoint> of, int count, float end) graphShows;

    /// <summary>Both lines, drawn once for every new point, at the resolution of the screen.</summary>
    Texture2D GraphPicture(List<WatchPoint> points, Rect plot, float end, float most)
    {
      var size = Look.Pixels(plot);
      int width = (int)size.width, height = (int)size.height;
      var shows = (points, points.Count, end);
      bool fits = graph != null && graph.width == width && graph.height == height;
      if (fits && shows.Equals(graphShows)) return graph;
      if (!fits)
      {
        if (graph != null) Object.Destroy(graph);
        graphPixels = new Color32[width * height];
        graph = Scenery.Picture(graphPixels, width, height);
      }
      graphShows = shows;
      System.Array.Clear(graphPixels, 0, graphPixels.Length);
      float thick = Mathf.Max(1, Look.Scale);
      for (int line = 0; line < 2; line++)
        for (int i = 1; i < points.Count; i++) Stroke(At(points[i - 1], line), At(points[i], line), line == 0 ? DefenceBlue : AttackRed, thick, width, height);
      graph.SetPixels32(graphPixels);
      graph.Apply(false, false);
      return graph;

      // pictures begin at the bottom left, and the whole line stays inside
      Vector2 At(WatchPoint p, int line) => new Vector2(p.At / end * width, Mathf.Clamp((line == 0 ? p.Defence : p.Attack) / most * height, thick, height - thick));
    }

    /// <summary>A line with soft edges and round ends. Thick is half its width, in pixels.</summary>
    void Stroke(Vector2 a, Vector2 b, Color c, float thick, int width, int height)
    {
      int left = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - thick - 1)), right = Mathf.Min(width - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + thick + 1));
      int low = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - thick - 1)), high = Mathf.Min(height - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + thick + 1));
      var way = b - a;
      float length = Mathf.Max(.0001f, way.sqrMagnitude);
      for (int y = low; y <= high; y++)
        for (int x = left; x <= right; x++)
        {
          var p = new Vector2(x + .5f, y + .5f);
          float cover = Mathf.Clamp01(thick + .5f - Vector2.Distance(p, a + way * Mathf.Clamp01(Vector2.Dot(p - a, way) / length)));
          if (cover <= 0) continue;
          var under = (Color)graphPixels[y * width + x];
          float alpha = cover + under.a * (1 - cover);
          var mixed = (c * cover + under * (under.a * (1 - cover))) / alpha;
          graphPixels[y * width + x] = new Color(mixed.r, mixed.g, mixed.b, Mathf.Max(under.a, cover));
        }
    }
  }
}
