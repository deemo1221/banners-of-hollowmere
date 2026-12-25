using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum Lettering { Regular, Medium, Bold, Title, Italic }

  /// <summary>
  /// The look of the browser game: its colours, lettering, rounded boxes and buttons, shared by the menus and the in-game interface.
  /// Everything is laid out for a screen 900 high. Only this class talks to Unity's GUI, and it turns every size into whole screen pixels first,
  /// because text that Unity scales by itself comes out blurry.
  /// </summary>
  public static class Look
  {
    public static readonly Color Background = Hex("#1d1611"), Wood = Hex("#33251a"), Wood2 = Hex("#45321f"), Line = Hex("#6b4f33"), Ink = Hex("#f3e8d2"), Dim = Hex("#c7b69a"), Gold = Hex("#e8b94a"), Red = Hex("#d0533c"), Green = Hex("#8fd06a"),
      Chosen = Hex("#6b4b22"), Edge = Hex("#120d09"), Dark = Hex("#0e1412"), Skill = Hex("#9fd4ff"), OnGold = Hex("#22180f"), Shade = new Color(0, 0, 0, .2f);

    public static float Scale { get; private set; } = 1;
    public static float Width => Screen.width / Scale;
    public static float Height => Screen.height / Scale;

    static readonly Dictionary<int, GUIStyle> styles = new Dictionary<int, GUIStyle>();
    static readonly GUIContent content = new GUIContent();
    static Font[] fonts;

    public static Color Hex(string text) => ColorUtility.TryParseHtmlString(text, out var c) ? c : Color.magenta;
    public static Color Alpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

    /// <summary>Fits the layout to the window. Call it before anything is laid out in a frame.</summary>
    public static void Measure()
    {
      float scale = Mathf.Max(.6f, Mathf.Min(Screen.height / 900f, Screen.width / 1300f));
      if (scale == Scale) return;
      Scale = scale;
      styles.Clear();
      broken.Clear();
    }

    /// <summary>The same rectangle in whole screen pixels.</summary>
    public static Rect Pixels(Rect r) => Rect.MinMaxRect(Mathf.Round(r.x * Scale), Mathf.Round(r.y * Scale), Mathf.Round(r.xMax * Scale), Mathf.Round(r.yMax * Scale));

    // ---------- the mouse ----------

    /// <summary>Where the mouse is, inside the part that scrolls if one is being drawn.</summary>
    public static Vector2 Pointer => Event.current.mousePosition / Scale;
    /// <summary>What can be seen of the part that scrolls, or null outside of one.</summary>
    static Rect? window;
    public static bool Over(Rect r) => r.Contains(Pointer) && (window == null || window.Value.Contains(Pointer));

    // ---------- shapes ----------

    public static void Fill(Rect r, Color c) => Shape(r, c, 0, 0);

    /// <summary>A filled shape with round corners, or only its outline if it has a width.</summary>
    public static void Shape(Rect r, Color c, float radius, float outline = 0)
    {
      if (Event.current.type != EventType.Repaint) return;
      float line = outline == 0 ? 0 : Mathf.Max(1, Mathf.Round(outline * Scale));
      GUI.DrawTexture(Pixels(r), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, line, radius * Scale);
    }

    public static void Box(Rect r, Color fill, Color line, float radius = 7, float outline = 1)
    {
      Shape(r, fill, radius);
      Shape(r, line, radius, outline);
    }

    public static void Panel(Rect r) => Box(r, Wood, Line, 10);

    /// <summary>A golden-edged card on top of everything else, for menus and choices.</summary>
    public static void Card(Rect r)
    {
      for (int i = 4; i > 0; i--) Shape(new Rect(r.x - i * 5, r.y - i * 5 + 8, r.width + i * 10, r.height + i * 10), new Color(0, 0, 0, .13f), 12 + i * 5);
      Box(r, Wood, Gold, 12, 2);
    }

    /// <summary>A darker strip with a golden edge on the left, for something worth noticing.</summary>
    public static void Quote(Rect r)
    {
      Shape(r, Shade, 4);
      Fill(new Rect(r.x, r.y, 3, r.height), Gold);
    }

    public static void Bar(Rect r, float share, Color c)
    {
      float radius = r.height / 2;
      Shape(r, new Color(0, 0, 0, .4f), radius);
      share = Mathf.Clamp01(share);
      if (share > 0) Shape(new Rect(r.x, r.y, Mathf.Max(r.height, r.width * share), r.height), c, radius);
    }

    /// <summary>A small bar over someone on the map.</summary>
    public static void MapBar(Rect r, float share, Color c)
    {
      Fill(new Rect(r.x - 1, r.y - 1, r.width + 2, r.height + 2), new Color(0, 0, 0, .67f));
      Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(share), r.height), c);
    }

    public static void Picture(Rect r, Texture t, float alpha = 1) => Picture(r, t, new Color(1, 1, 1, alpha), ScaleMode.ScaleToFit);

    public static void Picture(Rect r, Texture t, Color c, ScaleMode fit = ScaleMode.StretchToFill)
    {
      if (t == null || Event.current.type != EventType.Repaint) return;
      var before = GUI.color;
      GUI.color = c;
      GUI.DrawTexture(Pixels(r), t, fit);
      GUI.color = before;
    }

    // ---------- lettering ----------

    static GUIStyle Style(int size, TextAnchor align, Lettering letters)
    {
      int key = (size * 9 + (int)align) * 5 + (int)letters;
      if (styles.TryGetValue(key, out var s)) return s;
      if (fonts == null || fonts[0] == null) fonts = new[] { Load("AlegreyaSans-Regular"), Load("AlegreyaSans-Medium"), Load("AlegreyaSans-Bold"), Load("Cinzel-Bold"), Load("AlegreyaSans-Italic") };
      return styles[key] = new GUIStyle { font = fonts[(int)letters], fontSize = Mathf.Max(1, Mathf.RoundToInt(size * Scale)), alignment = align, wordWrap = false, clipping = TextClipping.Overflow, richText = false };
    }

    static Font Load(string name) => Resources.Load<Font>("Fonts/" + name);
    static GUIContent Words(string text) { content.text = text; return content; }

    public static float WidthOf(string text, int size, Lettering letters = Lettering.Regular) => Style(size, TextAnchor.UpperLeft, letters).CalcSize(Words(text)).x / Scale;

    /// <summary>Lines stand this far apart, in letter sizes. Unity has no setting for it, so paragraphs are broken into lines here.</summary>
    const float LineHeight = 1.36f;
    static readonly Dictionary<(string text, float width, int size, Lettering letters), string[]> broken = new Dictionary<(string, float, int, Lettering), string[]>();

    static string[] Lines(string text, float width, int size, Lettering letters)
    {
      var key = (text, width, size, letters);
      if (broken.TryGetValue(key, out var lines)) return lines;
      if (broken.Count > 600) broken.Clear();
      var list = new List<string>();
      string line = "";
      foreach (string word in text.Split(' '))
      {
        string longer = line == "" ? word : line + " " + word;
        if (line != "" && WidthOf(longer, size, letters) > width) { list.Add(line); line = word; }
        else line = longer;
      }
      list.Add(line);
      return broken[key] = list.ToArray();
    }

    public static float HeightOf(string text, float width, int size, Lettering letters = Lettering.Regular) => Lines(text, width, size, letters).Length * size * LineHeight;

    public static void Text(Rect r, string text, int size, Color c, TextAnchor align = TextAnchor.UpperLeft, Lettering letters = Lettering.Regular, bool wrap = true)
    {
      if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
      var s = Style(size, align, letters);
      s.normal.textColor = c;
      if (!wrap) { s.Draw(Pixels(r), Words(text), false, false, false, false); return; }
      var lines = Lines(text, r.width, size, letters);
      float high = size * LineHeight, row = (int)align / 3, y = row == 0 ? r.y : row == 1 ? r.center.y - lines.Length * high / 2 : r.yMax - lines.Length * high;
      foreach (string line in lines) { s.Draw(Pixels(new Rect(r.x, y, r.width, high)), Words(line), false, false, false, false); y += high; }
    }

    /// <summary>Text with a dark rim, readable on top of the map.</summary>
    public static void Rimmed(Rect r, string text, int size, Color c, TextAnchor align = TextAnchor.MiddleCenter)
    {
      var rim = new Color(.05f, .04f, .03f, c.a * .75f);
      foreach (var off in Rim) Text(new Rect(r.x + off.x, r.y + off.y, r.width, r.height), text, size, rim, align, Lettering.Bold, false);
      Text(r, text, size, c, align, Lettering.Bold, false);
    }
    static readonly Vector2[] Rim = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) };

    public static void Title(Rect r, string text, int size, Color c, TextAnchor align = TextAnchor.MiddleCenter)
    {
      Text(new Rect(r.x, r.y + 2, r.width, r.height), text, size, new Color(0, 0, 0, c.a), align, Lettering.Title);
      Text(r, text, size, c, align, Lettering.Title);
    }

    /// <summary>Writes a paragraph and returns the y just below it.</summary>
    public static float Paragraph(float x, float y, float width, string text, int size, Color c, Lettering letters = Lettering.Regular)
    {
      float h = HeightOf(text, width, size, letters);
      Text(new Rect(x, y, width, h + 2), text, size, c, TextAnchor.UpperLeft, letters);
      return y + h + 4;
    }

    // ---------- things to click ----------

    /// <summary>Whether a rectangle was clicked, without drawing anything.</summary>
    public static bool Clicked(Rect r, bool enabled = true)
    {
      var before = GUI.enabled;
      GUI.enabled = before && enabled;
      bool clicked = GUI.Button(Pixels(r), GUIContent.none, GUIStyle.none);
      GUI.enabled = before;
      return clicked;
    }

    /// <summary>A button without words, for those that draw their own.</summary>
    public static bool Plate(Rect r, bool on = false, bool enabled = true, bool bounty = false)
    {
      bool lit = enabled && GUI.enabled && Over(r);
      Box(r, Faded(on || bounty ? Chosen : Wood2, enabled), Faded(on || lit || bounty ? Gold : Line, enabled));
      if (on && bounty) Shape(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), Gold, 9, 2);
      return Clicked(r, enabled);
    }

    static Color Faded(Color c, bool enabled) => enabled ? c : Alpha(c, c.a * .45f);

    public static bool Button(Rect r, string text, bool on = false, bool enabled = true, int size = 15)
    {
      bool clicked = Plate(r, on, enabled);
      Text(r, text, size, Faded(on ? Color.white : Ink, enabled), TextAnchor.MiddleCenter, Lettering.Medium);
      return clicked;
    }

    /// <summary>How wide a button has to be for its words.</summary>
    public static float ButtonWidth(string text, int size = 15, float margin = 12) => Mathf.Ceil(WidthOf(text, size, Lettering.Medium)) + margin * 2 + 2;

    /// <summary>The golden button that moves a card along.</summary>
    public static bool Go(Rect r, string text, bool enabled = true, int size = 17)
    {
      bool lit = enabled && GUI.enabled && Over(r);
      Shape(r, Faded(lit ? Hex("#f4cc68") : Gold, enabled), 7);
      Text(r, text, size, Faded(OnGold, enabled), TextAnchor.MiddleCenter, Lettering.Bold);
      return Clicked(r, enabled);
    }

    /// <summary>A line the player can type in.</summary>
    public static string Input(Rect r, string text, int longest)
    {
      if (input == null)
      {
        input = new GUIStyle { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
        input.normal.textColor = input.focused.textColor = input.hover.textColor = input.active.textColor = Ink;
      }
      input.font = Style(18, TextAnchor.MiddleLeft, Lettering.Regular).font;
      input.fontSize = Mathf.RoundToInt(18 * Scale);
      Box(r, Background, Over(r) ? Gold : Line);
      GUI.skin.settings.cursorColor = Gold;
      return GUI.TextField(Pixels(new Rect(r.x + 10, r.y + 2, r.width - 20, r.height - 4)), text, longest, input);
    }
    static GUIStyle input;

    /// <summary>A line with a golden knob, from 0 to 1.</summary>
    public static float Slider(Rect r, float value)
    {
      const float knob = 15;
      int id = GUIUtility.GetControlID(SliderHint, FocusType.Passive);
      var e = Event.current;
      if (GUI.enabled && e.type == EventType.MouseDown && e.button == 0 && Over(r)) { GUIUtility.hotControl = id; Follow(); }
      else if (GUIUtility.hotControl == id && e.type == EventType.MouseDrag) Follow();
      else if (GUIUtility.hotControl == id && e.rawType == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
      float middle = r.y + r.height / 2, x = r.x + (r.width - knob) * value;
      Shape(new Rect(r.x, middle - 4, r.width, 8), Hex("#4a4038"), 4);
      Shape(new Rect(r.x, middle - 4, x - r.x + knob / 2, 8), Gold, 4);
      Shape(new Rect(x, middle - knob / 2, knob, knob), Gold, knob / 2);
      return value;

      void Follow() { value = Mathf.Clamp01((Pointer.x - r.x - knob / 2) / (r.width - knob)); e.Use(); }
    }
    static readonly int SliderHint = "Hollowmere slider".GetHashCode(), ScrollHint = "Hollowmere scroll".GetHashCode();

    // ---------- lists longer than their place ----------

    /// <summary>How far a list has been scrolled, and how long it was when last drawn.</summary>
    public sealed class Scroll { public float At, Length; internal Rect Place; internal float GrabbedAt; }

    /// <summary>Begins a part that scrolls. Inside, (0, 0) is its top left corner, and the content starts at y = -At.</summary>
    public static void BeginScroll(Rect r, Scroll s)
    {
      s.Place = r;
      var e = Event.current;
      float most = Mathf.Max(0, s.Length - r.height);
      if (GUI.enabled && e.type == EventType.ScrollWheel && r.Contains(Pointer)) { s.At += Mathf.Sign(e.delta.y) * Mathf.Clamp(Mathf.Abs(e.delta.y), 2, 6) * 16; e.Use(); }
      int id = GUIUtility.GetControlID(ScrollHint, FocusType.Passive);
      if (most > 0)
      {
        var rail = new Rect(r.xMax - 7, r.y, 7, r.height);
        float size = Mathf.Max(24, r.height * r.height / s.Length), room = r.height - size;
        if (GUI.enabled && e.type == EventType.MouseDown && e.button == 0 && rail.Contains(Pointer))
        {
          float from = r.y + room * s.At / most;
          s.GrabbedAt = Pointer.y >= from && Pointer.y <= from + size ? Pointer.y - from : size / 2;
          GUIUtility.hotControl = id;
          Drag();
        }
        else if (GUIUtility.hotControl == id && e.type == EventType.MouseDrag) Drag();
        void Drag() { s.At = (Pointer.y - r.y - s.GrabbedAt) / Mathf.Max(1, room) * most; e.Use(); }
        s.At = Mathf.Clamp(s.At, 0, most);
        Shape(new Rect(r.xMax - 5, r.y + room * s.At / most, 5, size), GUIUtility.hotControl == id || rail.Contains(Pointer) ? Dim : Line, 2.5f);
      }
      if (GUIUtility.hotControl == id && e.rawType == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
      s.At = Mathf.Round(Mathf.Clamp(s.At, 0, most) * Scale) / Scale;
      GUI.BeginGroup(Pixels(r));
      window = new Rect(0, 0, r.width, r.height);
    }

    public static void EndScroll(Scroll s, float length)
    {
      window = null;
      GUI.EndGroup();
      if (Event.current.type == EventType.Repaint) s.Length = length;
    }
  }
}
