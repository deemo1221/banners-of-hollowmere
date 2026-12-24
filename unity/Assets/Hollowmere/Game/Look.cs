using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Colours, text styles and small drawing helpers shared by the menus and the in-game interface.</summary>
  public static class Look
  {
    public static readonly Color Background = Hex("#1d1611"), Wood = Hex("#33251a"), Wood2 = Hex("#45321f"), Line = Hex("#6b4f33"), Ink = Hex("#f3e8d2"), Dim = Hex("#c7b69a"), Gold = Hex("#e8b94a"), Red = Hex("#d0533c"), Green = Hex("#8fd06a");

    /// <summary>The interface is laid out for a screen 900 high and scaled to fit the real one.</summary>
    public static float Scale { get; private set; } = 1;
    public static float Width => Screen.width / Scale;
    public static float Height => Screen.height / Scale;

    static readonly Dictionary<int, GUIStyle> styles = new Dictionary<int, GUIStyle>();
    static GUIStyle button, buttonOn, smallButton, smallButtonOn;

    public static Color Hex(string text) => ColorUtility.TryParseHtmlString(text, out var c) ? c : Color.magenta;
    public static Color Alpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

    public static void Begin()
    {
      Scale = Mathf.Max(.6f, Mathf.Min(Screen.height / 900f, Screen.width / 1300f));
      GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Scale, Scale, 1));
    }

    static Texture2D Flat(Color c)
    {
      var t = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
      t.SetPixel(0, 0, c);
      t.Apply();
      return t;
    }

    static GUIStyle MakeButton(Color back, Color hover, Color ink, bool small)
    {
      var s = new GUIStyle { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = !small, padding = small ? new RectOffset(0, 0, 0, 0) : new RectOffset(8, 8, 4, 4) };
      s.normal.background = Flat(back); s.normal.textColor = ink;
      s.hover.background = Flat(hover); s.hover.textColor = Color.white;
      s.active.background = Flat(Line); s.active.textColor = Color.white;
      return s;
    }

    public static bool Button(Rect r, string text, bool on = false, bool enabled = true, int size = 16)
    {
      if (button == null || button.normal.background == null)
      {
        Color lit = Hex("#5a4229"), chosen = Hex("#6b4b22"), chosenLit = Hex("#7d5a2b");
        button = MakeButton(Wood2, lit, Ink, false);
        buttonOn = MakeButton(chosen, chosenLit, Color.white, false);
        smallButton = MakeButton(Wood2, lit, Ink, true);
        smallButtonOn = MakeButton(chosen, chosenLit, Color.white, true);
      }
      bool small = r.width < 50; // no room for a margin
      var s = small ? on ? smallButtonOn : smallButton : on ? buttonOn : button;
      s.fontSize = size;
      var before = GUI.enabled;
      GUI.enabled = before && enabled;
      Edge(r, on ? Gold : Line);
      if (!GUI.enabled) Fill(r, Background); // it is drawn half see-through, and has to look darker, not lit up
      bool clicked = GUI.Button(r, text, s);
      GUI.enabled = before;
      return clicked;
    }

    /// <summary>A line the player can type in.</summary>
    public static string Input(Rect r, string text, int longest)
    {
      if (input == null || input.normal.background == null)
      {
        input = MakeButton(Background, Background, Ink, true);
        input.fontSize = 18; input.alignment = TextAnchor.MiddleLeft; input.padding = new RectOffset(10, 10, 4, 4); input.clipping = TextClipping.Clip;
        input.focused.background = Flat(Hex("#2c2117")); input.focused.textColor = Color.white;
      }
      Edge(r, Line);
      return GUI.TextField(r, text, longest, input);
    }
    static GUIStyle input;

    /// <summary>A border at least one screen pixel wide, or parts of it would vanish in a small window.</summary>
    static void Edge(Rect r, Color c)
    {
      float wide = Mathf.Max(1, 1 / Scale);
      Fill(new Rect(r.x - wide, r.y - wide, r.width + 2 * wide, r.height + 2 * wide), c);
    }

    public static void Fill(Rect r, Color c)
    {
      if (Event.current.type != EventType.Repaint) return;
      var before = GUI.color;
      GUI.color = c;
      GUI.DrawTexture(r, Texture2D.whiteTexture);
      GUI.color = before;
    }

    public static void Panel(Rect r)
    {
      Fill(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), Line);
      Fill(r, Alpha(Wood, .97f));
    }

    public static GUIStyle Style(int size, TextAnchor align = TextAnchor.UpperLeft, bool bold = false)
    {
      int key = size * 100 + (int)align * 2 + (bold ? 1 : 0);
      if (!styles.TryGetValue(key, out var s)) styles[key] = s = new GUIStyle { fontSize = size, alignment = align, wordWrap = true, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
      return s;
    }

    public static void Text(Rect r, string text, int size, Color c, TextAnchor align = TextAnchor.UpperLeft, bool bold = false, bool shadow = false)
    {
      var s = Style(size, align, bold);
      if (shadow)
      {
        s.normal.textColor = new Color(0, 0, 0, c.a * .8f);
        GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), text, s);
      }
      s.normal.textColor = c;
      GUI.Label(r, text, s);
    }

    /// <summary>Writes a paragraph and returns the y just below it.</summary>
    public static float Paragraph(float x, float y, float width, string text, int size, Color c, bool bold = false)
    {
      float h = Style(size, TextAnchor.UpperLeft, bold).CalcHeight(new GUIContent(text), width);
      Text(new Rect(x, y, width, h + 2), text, size, c, TextAnchor.UpperLeft, bold);
      return y + h + 4;
    }

    public static void Bar(Rect r, float share, Color c)
    {
      Fill(r, new Color(0, 0, 0, .6f));
      Fill(new Rect(r.x + 1, r.y + 1, (r.width - 2) * Mathf.Clamp01(share), r.height - 2), c);
    }

    public static void Picture(Rect r, Texture t, float alpha = 1)
    {
      if (t == null || Event.current.type != EventType.Repaint) return;
      var before = GUI.color;
      GUI.color = new Color(1, 1, 1, alpha);
      GUI.DrawTexture(r, t, ScaleMode.ScaleToFit);
      GUI.color = before;
    }
  }
}
