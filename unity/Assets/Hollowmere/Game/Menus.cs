using System.Collections.Generic;
using Hollowmere.Net;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>The main menu, settings, map selection, pause menu and end screen.</summary>
  public sealed class Menus
  {
    readonly GameRoot game;
    bool settings;
    enum Slots { Closed, Saving, Loading }
    Slots slots;
    /// <summary>The slot that needs a second click, because it already holds a game.</summary>
    int sure = -1;
    string message;

    public Menus(GameRoot game) { this.game = game; online = new Online(game); }

    readonly Online online;

    public void Reset() { settings = false; CloseSlots(); }
    void OpenSlots(Slots what) { slots = what; sure = -1; message = null; Saves.Refresh(); }
    void CloseSlots() { slots = Slots.Closed; sure = -1; message = null; }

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
      if (slots != Slots.Closed) { DrawSlots(); return; }
      float mid = Look.Width / 2;
      Look.Text(new Rect(0, Look.Height / 2 - 340, Look.Width, 70), "Banners of Hollowmere", 52, Look.Gold, TextAnchor.MiddleCenter, true, true);
      Look.Text(new Rect(mid - 330, Look.Height / 2 - 270, 660, 60), "Build a town, hire heroes and tempt them with gold. They decide the rest.", 19, Look.Dim, TextAnchor.UpperCenter);
      Look.Picture(new Rect(mid - 480, Look.Height / 2 - 90, 250, 220), Art.Texture("b_keep3"));
      Look.Picture(new Rect(mid + 230, Look.Height / 2 - 90, 250, 220), Art.Texture("l_warren5"));
      bool saves = Saves.Any;
      int pressed = saves ? ButtonColumn("Main menu", "Play", "Multiplayer", "Load game", "Settings", "Quit") : ButtonColumn("Main menu", "Play", "Multiplayer", "Settings", "Quit");
      if (!saves && pressed > 1) pressed++;
      switch (pressed)
      {
        case 0: game.ShowMapSelection(); break;
        case 1: online.Reset(); game.ShowOnline(); break;
        case 2: OpenSlots(Slots.Loading); break;
        case 3: settings = true; break;
        case 4: GameRoot.QuitGame(); break;
      }
    }

    public void DrawPause()
    {
      Backdrop(.65f);
      if (settings) { DrawSettings(); return; }
      if (slots != Slots.Closed) { DrawSlots(); return; }
      if (EscapePressed()) { game.Resume(); return; }
      if (game.Online != null) { DrawOnlinePause(); return; }
      switch (ButtonColumn("Paused", "Resume", "Save game", "Load game", "Settings", "Restart", "Quit"))
      {
        case 0: game.Resume(); break;
        case 1: OpenSlots(Slots.Saving); break;
        case 2: OpenSlots(Slots.Loading); break;
        case 3: settings = true; break;
        case 4: game.ShowMapSelection(); break;
        case 5: GameRoot.QuitGame(); break;
      }
    }

    /// <summary>Online there is no saving, and the game goes on behind the menu.</summary>
    void DrawOnlinePause()
    {
      switch (ButtonColumn("Menu", "Resume", "Settings", game.Online.IsHost ? "End the game for everyone" : "Leave the game", "Quit"))
      {
        case 0: game.Resume(); break;
        case 1: settings = true; break;
        case 2: game.ShowMainMenu(); break;
        case 3: GameRoot.QuitGame(); break;
      }
    }

    public void DrawOnline()
    {
      Backdrop(1);
      online.Draw(EscapePressed());
    }

    /// <summary>The list of saves, to save into or to load from.</summary>
    void DrawSlots()
    {
      const float width = 620, row = 78;
      bool saving = slots == Slots.Saving;
      float height = 180 + Saves.Slots.Length * row, x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 14, width, 44), saving ? "Save game" : "Load game", 28, Look.Gold, TextAnchor.MiddleCenter, true);
      for (int i = 0; i < Saves.Slots.Length; i++)
      {
        var r = new Rect(x + 24, y + 70 + i * row, width - 48, row - 10);
        var save = Saves.Summary(i);
        string problem = Saves.Problem(i);
        Look.Fill(r, Look.Wood2);
        Look.Text(new Rect(r.x + 12, r.y + 6, 160, 26), Saves.Slots[i], 18, Look.Ink, TextAnchor.MiddleLeft, true);
        if (save != null) Look.Text(new Rect(r.x + 180, r.y + 6, r.width - 340, 26), save.SavedAt.ToLocalTime().ToString("d MMM, HH:mm"), 14, Look.Dim, TextAnchor.MiddleRight);
        Look.Text(new Rect(r.x + 12, r.y + 34, r.width - 170, 26), save == null ? problem ?? "Empty" : save.Region + ", day " + save.Day + " (" + Hud.Clock(save.Time) + "), " + Count(save.Heroes, "hero", "heroes") + ", " + Count(save.LairsLeft, "lair", "lairs") + " left", 14, save == null ? Look.Dim : Look.Ink, TextAnchor.MiddleLeft);
        if (saving && i == Saves.Auto) continue;
        // saving over a game asks for a second click
        bool asks = saving && (save != null || problem != null);
        if (!Look.Button(new Rect(r.x + r.width - 142, r.y + 13, 130, 42), sure == i ? "Overwrite?" : saving ? "Save" : "Load", sure == i, saving || save != null, 17)) continue;
        if (asks && sure != i) { sure = i; message = null; return; }
        sure = -1;
        message = saving ? game.Save(i) ?? "Saved in " + Saves.Slots[i] + "." : game.Load(i);
        if (!saving && message == null) CloseSlots();
        return;
      }
      Look.Text(new Rect(x + 24, y + height - 108, width - 48, 40), message ?? "The game also saves itself every two minutes and when you leave.", 15, message == null ? Look.Dim : Look.Gold, TextAnchor.MiddleCenter);
      if (Look.Button(new Rect(x + width / 2 - 110, y + height - 58, 220, 42), "Back") || EscapePressed()) CloseSlots();
    }

    static string Count(int n, string one, string many) => n + " " + (n == 1 ? one : many);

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

    /// <summary>What there is to say once the match, or this player's part in it, is over.</summary>
    public void DrawOutcome(World world, Kingdom kingdom)
    {
      if (world.Over) DrawEnd(world, kingdom);
      else if (game.Online?.Ended != null) DrawCutOff(game.Online.Ended);
      else if (kingdom.Lost && watching != game.Online) DrawFallen(world);
    }

    /// <summary>The game whose player has fallen and wants to see the rest.</summary>
    IOnlineGame watching;

    void DrawCutOff(string why)
    {
      Backdrop(.7f);
      bool back = game.Online is GuestGame guest && guest.CanReturn;
      if (Notice("The game has stopped", why + (back ? " You can come back to it under the same name." : ""), back ? "Join again" : "Multiplayer", "Main menu", out bool first)) { if (first) { online.Reset(); game.ShowOnline(); } else game.ShowMainMenu(); }
    }

    void DrawFallen(World world)
    {
      if (Notice("Your Keep has fallen", world.Rivalry ? "You are out of the game, but you can watch how it ends." : "Your allies fight on. They can still win this for all of you.", "Watch", "Leave", out bool first)) { if (first) watching = game.Online; else game.ShowMainMenu(); }
    }

    /// <summary>A short message with two answers. True when one was picked.</summary>
    static bool Notice(string title, string text, string yes, string no, out bool first)
    {
      const float width = 520, height = 230;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 18, width, 44), title, 28, Look.Gold, TextAnchor.MiddleCenter, true);
      Look.Text(new Rect(x + 30, y + 72, width - 60, 80), text, 17, Look.Ink, TextAnchor.UpperCenter);
      first = Look.Button(new Rect(x + 30, y + height - 62, 220, 44), yes, size: 18);
      return Look.Button(new Rect(x + width - 250, y + height - 62, 220, 44), no, size: 18) || first;
    }

    static string Outcome(World world, Kingdom kingdom, bool won)
    {
      if (!world.Rivalry) return won ? "Every lair in " + world.Region.Name + " is destroyed." : world.Kingdoms.Count > 1 ? "Every Crown Keep was destroyed." : "The Crown Keep was destroyed.";
      if (won) return "Every other Crown Keep has fallen.";
      var winner = world.Kingdoms.Find(world.WonBy);
      return winner == null ? "No Crown Keep is left standing." : winner.Name + " is the last one standing.";
    }

    void DrawEnd(World world, Kingdom kingdom)
    {
      bool won = world.WonBy(kingdom);
      Backdrop(.7f);
      const float width = 520, height = 500;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Panel(new Rect(x, y, width, height));
      Look.Text(new Rect(x, y + 20, width, 50), won ? "Victory" : world.Rivalry ? "Defeat" : "Hollowmere has fallen", 34, won ? Look.Gold : Look.Red, TextAnchor.MiddleCenter, true);
      Look.Text(new Rect(x + 30, y + 72, width - 60, 30), Outcome(world, kingdom, won), 17, Look.Ink, TextAnchor.MiddleCenter);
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
      if (Look.Button(new Rect(x + 30, y + height - 62, 220, 44), game.Online != null ? "Play online again" : "Choose a map", size: 18)) { if (game.Online != null) { online.Reset(); game.ShowOnline(); } else game.ShowMapSelection(); return; }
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
