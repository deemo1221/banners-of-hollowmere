using System;
using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>What the game was like, once it is over: totals and tales, monsters and classes, and the ledger of every hero.</summary>
  public sealed class EndScreen
  {
    static readonly string[] Pages = { "Overview", "Monsters and classes", "Hero ledger" };
    static readonly string[] LedgerColumns = { "Hero", "Class", "Level", "Kills", "What became of them" };
    static readonly float[] LedgerAt = { 0, 270, 450, 520, 600 };
    const float Row = 32, Rail = 14;

    static readonly Color Fallen = Look.Hex("#ff9a7a"), Patch = Look.Hex("#6f5a42");

    World world;
    Kingdom kingdom;
    Epilogue story;
    int page, sortBy;
    bool backwards;
    readonly List<Epilogue.HeroRow> ledger = new List<Epilogue.HeroRow>();
    readonly Look.Scroll left = new Look.Scroll(), right = new Look.Scroll(), heroes = new Look.Scroll();

    /// <summary>Draws the pages into this rectangle. The story is put together the first time a finished game is shown.</summary>
    public void Draw(Rect r, World world, Kingdom kingdom)
    {
      if (this.world != world || this.kingdom != kingdom) Open(world, kingdom);
      const float tab = 220, gap = 8;
      float x = r.x + (r.width - Pages.Length * tab - (Pages.Length - 1) * gap) / 2;
      for (int i = 0; i < Pages.Length; i++) if (Look.Button(new Rect(x + i * (tab + gap), r.y, tab, 34), Pages[i], page == i, size: 16)) page = i;
      var body = new Rect(r.x, r.y + 48, r.width, r.height - 48);
      if (page == 0) DrawOverview(body); else if (page == 1) DrawCounts(body); else DrawLedger(body);
    }

    void Open(World world, Kingdom kingdom)
    {
      this.world = world;
      this.kingdom = kingdom;
      story = new Epilogue(world, kingdom);
      page = 0;
      left.At = right.At = heroes.At = 0;
      SortBy(3);
    }

    static void Halves(Rect r, out Rect a, out Rect b)
    {
      const float gap = 36;
      float half = (r.width - gap) / 2;
      a = new Rect(r.x, r.y, half, r.height);
      b = new Rect(r.x + half + gap, r.y, half, r.height);
    }

    static void Heading(Rect r, string text) => Look.Text(new Rect(r.x, r.y, r.width, 26), text, 18, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);

    static Texture2D Face(HeroClass c) => Art.Texture("h_" + c.Key + "_base");
    static Texture2D Face(Hero h) => h.Subclass == null ? Face(h.Class) : Art.Texture("h_" + h.Class.Key + (h.Subclass == h.Class.Subclasses[0] ? "_s1" : "_s2"));

    /// <summary>A picture on a lighter patch, because some heroes and monsters are nearly black.</summary>
    static void Framed(Rect r, Texture picture)
    {
      if (picture == null) return;
      Look.Shape(r, Patch, 5);
      Look.Picture(r, picture);
    }

    // ---------- overview ----------

    void DrawOverview(Rect r)
    {
      Halves(r, out var a, out var b);
      float y = a.y + 32;
      Heading(a, "The realm");
      Stat("Time", Hud.Clock(world.Time) + ", day " + world.Day);
      Stat("Heroes hired", kingdom.HeroesHired.ToString());
      Stat("Heroes fallen", kingdom.HeroesFallen.ToString());
      Stat("Townsfolk lost", story.TownsfolkLost.ToString());
      Stat("Monsters slain", story.MonstersSlain.ToString());
      Stat("Slain by your heroes", story.SlainByHeroes.ToString());
      Stat("Lairs destroyed", story.LairsDestroyed + " of " + (story.LairsDestroyed + world.LairsLeft));
      Stat("Tax gathered", kingdom.Banked + " gold");
      Stat("Spent by heroes in shops", story.SpentInShops + " gold");
      y += 12;
      Heading(new Rect(a.x, y, a.width, 26), "Greatest heroes");
      y += 34;
      for (int i = 0; i < 4 && i < story.Heroes.Count; i++)
      {
        var h = story.Heroes[i].Hero;
        Line(new Rect(a.x, y, a.width, 42), Face(h), h.Name + (h.Fell ? " (fallen)" : ""), "Level " + h.Level + " " + h.Title, h.Kills + (h.Kills == 1 ? " kill" : " kills"));
        y += 46;
      }

      Heading(b, "Tales");
      var list = new Rect(b.x, b.y + 34, b.width, b.height - 34);
      Look.BeginScroll(list, right);
      float at = -right.At;
      foreach (var t in story.Tales)
      {
        var picture = t.Monster != null ? Art.Texture(Art.MonsterName(t.Monster, false)) : t.Item != null ? Art.Texture(Art.ItemName(t.Item)) : t.Hero != null ? Face(t.Hero) : t.Class != null ? Face(t.Class) : null;
        Line(new Rect(0, at, list.width - Rail, 42), picture, t.Title, t.About, t.Detail, true);
        at += 46;
      }
      Look.EndScroll(right, at + right.At);

      void Stat(string name, string value)
      {
        Look.Text(new Rect(a.x, y, a.width, 25), name, 17, Look.Dim, TextAnchor.MiddleLeft);
        Look.Text(new Rect(a.x, y, a.width, 25), value, 17, Look.Ink, TextAnchor.MiddleRight);
        y += 25;
      }
    }

    /// <summary>A picture, two lines beside it and a figure on the right. The big line is the first, or the second below a label.</summary>
    static void Line(Rect r, Texture picture, string first, string second, string figure, bool labelled = false)
    {
      Look.Shape(r, Look.Shade, 6);
      float x = picture == null ? r.x + 10 : r.x + 52;
      Framed(new Rect(r.x + 6, r.y + 3, 36, 36), picture);
      Look.Text(new Rect(x, r.y + (labelled ? 18 : 2), r.width - 60, 21), labelled ? second : first, 17, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold, false);
      Look.Text(new Rect(x, r.y + (labelled ? 2 : 21), r.width - 60, 18), labelled ? first : second, 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      Look.Text(new Rect(r.x, r.y, r.width - 10, r.height), figure, 16, Look.Gold, TextAnchor.MiddleRight, Lettering.Regular, false);
    }

    // ---------- monsters and classes ----------

    void DrawCounts(Rect r)
    {
      Halves(r, out var a, out var b);
      Heading(a, "Monsters");
      Table(a, left, story.Monsters.Count, "No monster died.", new[] { "Slain", "By heroes", "Heroes killed" }, i =>
      {
        var m = story.Monsters[i];
        return (Art.Texture(Art.MonsterName(m.Type, false)), m.Name, new[] { m.Slain, m.ByHeroes, m.HeroesKilled });
      });
      Heading(b, "Hero classes");
      Table(b, right, story.Classes.Count, "No hero was hired.", new[] { "Hired", "Died", "Kills" }, i =>
      {
        var c = story.Classes[i];
        return (Face(c.Class), c.Class.Name, new[] { c.Hired, c.Fallen, c.Kills });
      });
    }

    static void Table(Rect r, Look.Scroll scroll, int count, string none, string[] columns, Func<int, (Texture2D picture, string name, int[] figures)> row)
    {
      const float column = 84;
      float wide = r.width - Rail, first = wide - columns.Length * column - 6;
      for (int c = 0; c < columns.Length; c++) Look.Text(new Rect(r.x + first + c * column, r.y + 30, column, 22), columns[c], 14, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);
      var list = new Rect(r.x, r.y + 56, r.width, r.height - 56);
      if (count == 0) { Look.Text(list, none, 16, Look.Dim); return; }
      Look.BeginScroll(list, scroll);
      for (int i = 0; i < count; i++)
      {
        var line = new Rect(0, i * Row - scroll.At, wide, Row);
        if (line.yMax < 0 || line.y > list.height) continue;
        var (picture, name, figures) = row(i);
        if (i % 2 == 0) Look.Shape(line, Look.Shade, 4);
        Framed(new Rect(6, line.y + 2, 28, 28), picture);
        Look.Text(new Rect(42, line.y, first - 42, Row), name, 16, Look.Ink, TextAnchor.MiddleLeft, Lettering.Regular, false);
        for (int c = 0; c < figures.Length; c++) Look.Text(new Rect(first + c * column, line.y, column, Row), figures[c].ToString(), 16, figures[c] == 0 ? Look.Dim : Look.Ink, TextAnchor.MiddleRight, Lettering.Regular, false);
      }
      Look.EndScroll(scroll, count * Row);
    }

    // ---------- the ledger ----------

    /// <summary>Clicking the same column again turns the order around. Figures start with the highest.</summary>
    void SortBy(int column)
    {
      backwards = column == sortBy && ledger.Count > 0 && !backwards;
      sortBy = column;
      ledger.Clear();
      ledger.AddRange(story.Heroes);
      var place = new Dictionary<Epilogue.HeroRow, int>();
      for (int i = 0; i < ledger.Count; i++) place[ledger[i]] = i;
      ledger.Sort((a, b) =>
      {
        int order = Compare(a, b);
        return order != 0 ? backwards ? -order : order : place[a] - place[b]; // the most kills first in a draw
      });
      heroes.At = 0;

      int Compare(Epilogue.HeroRow a, Epilogue.HeroRow b)
      {
        switch (column)
        {
          case 0: return string.CompareOrdinal(a.Hero.Name, b.Hero.Name);
          case 1: return string.CompareOrdinal(a.Hero.Title, b.Hero.Title);
          case 2: return b.Hero.Level - a.Hero.Level;
          case 3: return b.Hero.Kills - a.Hero.Kills;
          default: return string.CompareOrdinal(a.Fate, b.Fate);
        }
      }
    }

    void DrawLedger(Rect r)
    {
      if (story.Heroes.Count == 0) { Look.Text(r, "No hero was hired.", 16, Look.Dim, TextAnchor.UpperCenter); return; }
      float wide = r.width - Rail;
      for (int c = 0; c < LedgerColumns.Length; c++)
      {
        float end = c + 1 < LedgerAt.Length ? LedgerAt[c + 1] - 6 : wide;
        var head = new Rect(r.x + LedgerAt[c], r.y, end - LedgerAt[c], 28);
        if (Look.Plate(head, sortBy == c)) SortBy(c);
        Look.Text(new Rect(head.x + 8, head.y, head.width - 8, head.height), LedgerColumns[c], 15, sortBy == c ? Color.white : Look.Ink, TextAnchor.MiddleLeft, Lettering.Medium, false);
      }
      var list = new Rect(r.x, r.y + 36, r.width, r.height - 36);
      Look.BeginScroll(list, heroes);
      for (int i = 0; i < ledger.Count; i++)
      {
        var line = new Rect(0, i * Row - heroes.At, wide, Row);
        if (line.yMax < 0 || line.y > list.height) continue;
        var row = ledger[i];
        var h = row.Hero;
        if (i % 2 == 0) Look.Shape(line, Look.Shade, 4);
        Framed(new Rect(6, line.y + 2, 28, 28), Face(h));
        Cell(0, h.Name, Look.Ink, 42);
        Cell(1, h.Title, Look.Ink);
        Cell(2, h.Level.ToString(), Look.Ink);
        Cell(3, h.Kills.ToString(), h.Kills == 0 ? Look.Dim : Look.Gold);
        Cell(4, row.Fate + (row.Day > 0 ? ", day " + row.Day : ""), h.Dead ? Fallen : Look.Green);

        void Cell(int column, string text, Color c, float inset = 8) => Look.Text(new Rect(LedgerAt[column] + inset, line.y, 400, Row), text, 16, c, TextAnchor.MiddleLeft, Lettering.Regular, false);
      }
      Look.EndScroll(heroes, ledger.Count * Row);
    }
  }
}
