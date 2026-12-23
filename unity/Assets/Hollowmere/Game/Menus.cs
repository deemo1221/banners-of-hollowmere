using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>The main menu, settings, map selection, pause menu and end screen.</summary>
  public sealed class Menus
  {
    readonly GameRoot game;
    bool settings;

    public Menus(GameRoot game) { this.game = game; }

    public void Reset() => settings = false;

    static void Backdrop(float alpha) => Look.Fill(new Rect(0, 0, Look.Width, Look.Height), Look.Alpha(Look.Background, alpha));

    static bool EscapePressed()
    {
      var e = Event.current;
      if (e.type != EventType.KeyDown || e.keyCode != KeyCode.Escape) return false;
      e.Use();
      return true;
    }

    /// <summary>A panel with a title and one wide button per line. Returns the button pressed, or -1.</summary>
    static int ButtonColumn(string title, params string[] labels)
    {
      const float width = 340, line = 62;
      float height = 90 + labels.Length * line, x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 18, width, 44), title, 28, Look.Gold, TextAnchor.MiddleCenter, true);
      int pressed = -1;
      for (int i = 0; i < labels.Length; i++)
        if (Look.Button(new Rect(x + 30, y + 78 + i * line, width - 60, 48), labels[i], size: 20)) pressed = i;
      return pressed;
    }

    public void DrawMain()
    {
      Backdrop(1);
      if (settings) { DrawSettings(); return; }
      float mid = Look.Width / 2;
      Look.Text(new Rect(0, Look.Height / 2 - 300, Look.Width, 70), "Banners of Hollowmere", 52, Look.Gold, TextAnchor.MiddleCenter, true, true);
      Look.Text(new Rect(mid - 330, Look.Height / 2 - 230, 660, 60), "Build a town, hire heroes and tempt them with gold. They decide the rest.", 19, Look.Dim, TextAnchor.UpperCenter);
      Look.Picture(new Rect(mid - 480, Look.Height / 2 - 90, 250, 220), Art.Texture("b_keep3"));
      Look.Picture(new Rect(mid + 230, Look.Height / 2 - 90, 250, 220), Art.Texture("l_warren5"));
      switch (ButtonColumn("Main menu", "Play", "Settings", "Quit"))
      {
        case 0: game.ShowMapSelection(); break;
        case 1: settings = true; break;
        case 2: GameRoot.QuitGame(); break;
      }
    }

    public void DrawPause()
    {
      Backdrop(.65f);
      if (settings) { DrawSettings(); return; }
      if (EscapePressed()) { game.Resume(); return; }
      switch (ButtonColumn("Paused", "Resume", "Settings", "Restart", "Quit"))
      {
        case 0: game.Resume(); break;
        case 1: settings = true; break;
        case 2: game.ShowMapSelection(); break;
        case 3: GameRoot.QuitGame(); break;
      }
    }

    void DrawSettings()
    {
      const float width = 420, height = 270;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 18, width, 44), "Settings", 28, Look.Gold, TextAnchor.MiddleCenter, true);
      var sounds = game.Sounds;
      Look.Text(new Rect(x + 30, y + 84, 120, 30), "Sound", 18, Look.Ink, TextAnchor.MiddleLeft);
      sounds.Volume = GUI.HorizontalSlider(new Rect(x + 130, y + 92, 190, 20), sounds.Volume, 0, 1);
      Look.Text(new Rect(x + 330, y + 84, 60, 30), Mathf.RoundToInt(sounds.Volume * 100) + "%", 18, Look.Dim, TextAnchor.MiddleRight);
      if (Look.Button(new Rect(x + 30, y + 132, width - 60, 42), sounds.Muted ? "Sound is off" : "Sound is on", !sounds.Muted)) { sounds.Muted = !sounds.Muted; sounds.Play("coins", 1); }
      if (Look.Button(new Rect(x + 30, y + 200, width - 60, 42), "Back") || EscapePressed()) { sounds.Save(); settings = false; }
    }

    public void DrawMapSelection()
    {
      Backdrop(1);
      Look.Text(new Rect(0, 60, Look.Width, 60), "Choose a map", 40, Look.Gold, TextAnchor.MiddleCenter, true, true);
      var regions = GameData.Regions;
      const float cardWidth = 280, cardHeight = 470, gap = 20;
      float x = (Look.Width - regions.Length * (cardWidth + gap) + gap) / 2, y = (Look.Height - cardHeight) / 2;
      foreach (var region in regions)
      {
        var card = new Rect(x, y, cardWidth, cardHeight);
        Look.Panel(card);
        var scene = new Rect(x + 14, y + 14, cardWidth - 28, 150);
        Look.Fill(scene, Look.Hex(region.Ground));
        Look.Picture(new Rect(scene.x + 20, scene.y + 20, scene.width - 40, scene.height - 40), Art.Texture(Art.LairName(region.Lairs[0], 3)));
        Look.Text(new Rect(x + 14, y + 176, cardWidth - 28, 34), region.Name, 22, Look.Gold, TextAnchor.MiddleLeft, true);
        float below = Look.Paragraph(x + 14, y + 216, cardWidth - 28, region.Description, 16, Look.Ink);
        Look.Paragraph(x + 14, below + 6, cardWidth - 28, "Lairs: " + LairList(region), 14, Look.Dim);
        if (Look.Button(new Rect(x + 14, y + cardHeight - 58, cardWidth - 28, 44), "Start here", size: 18)) { game.StartMatch(region.Key); return; }
        x += cardWidth + gap;
      }
      float mid = Look.Width / 2;
      if (Look.Button(new Rect(mid - 230, y + cardHeight + 30, 220, 46), "Random map", size: 18)) { game.StartMatch(null); return; }
      if (Look.Button(new Rect(mid + 10, y + cardHeight + 30, 220, 46), "Back", size: 18) || EscapePressed()) game.ShowMainMenu();
    }

    static string LairList(Region region)
    {
      var names = new List<string>();
      foreach (var key in region.Lairs) if (!names.Contains(GameData.Lairs[key].Name)) names.Add(GameData.Lairs[key].Name);
      return string.Join(", ", names);
    }

    public void DrawEnd(World world, Kingdom kingdom)
    {
      Backdrop(.7f);
      const float width = 520, height = 500;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 20, width, 50), world.Won ? "Victory" : "Hollowmere has fallen", 34, world.Won ? Look.Gold : Look.Red, TextAnchor.MiddleCenter, true);
      Look.Text(new Rect(x + 30, y + 72, width - 60, 30), world.Won ? "Every lair in " + world.Region.Name + " is destroyed." : "The Crown Keep was destroyed.", 17, Look.Ink, TextAnchor.MiddleCenter);
      int kills = 0;
      foreach (var h in kingdom.Roll) kills += h.Kills;
      float line = y + 118;
      Stat("Time", Hud.Clock(world.Time)); Stat("Heroes hired", kingdom.HeroesHired.ToString()); Stat("Heroes fallen", kingdom.HeroesFallen.ToString());
      Stat("Monsters slain by heroes", kills.ToString()); Stat("Tax gathered", kingdom.Banked + " gold");
      var best = new List<Hero>(kingdom.Roll);
      best.Sort((a, b) => b.Kills.CompareTo(a.Kills));
      line += 10;
      Look.Text(new Rect(x + 40, line, width - 80, 26), "Greatest heroes", 18, Look.Gold, TextAnchor.MiddleLeft, true);
      line += 28;
      for (int i = 0; i < 3 && i < best.Count; i++) Stat(best[i].Name + ", level " + best[i].Level + " " + best[i].Title + (best[i].Dead ? " (fallen)" : ""), best[i].Kills + " kills");
      if (Look.Button(new Rect(x + 30, y + height - 62, 220, 44), "Choose a map", size: 18)) { game.ShowMapSelection(); return; }
      if (Look.Button(new Rect(x + width - 250, y + height - 62, 220, 44), "Main menu", size: 18)) game.ShowMainMenu();

      void Stat(string name, string value)
      {
        Look.Text(new Rect(x + 40, line, width - 80, 26), name, 17, Look.Dim, TextAnchor.MiddleLeft);
        Look.Text(new Rect(x + 40, line, width - 80, 26), value, 17, Look.Ink, TextAnchor.MiddleRight);
        line += 27;
      }
    }
  }
}
