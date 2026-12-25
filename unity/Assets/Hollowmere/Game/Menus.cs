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
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 18, width, 44), title, 28, Look.Gold);
      int pressed = -1;
      for (int i = 0; i < labels.Length; i++)
        {
          // the first button is the one most people want
          var r = new Rect(x + 30, y + 78 + i * line, width - 60, 48);
          if (i == 0 ? Look.Go(r, labels[i], size: 20) : Look.Button(r, labels[i], size: 19)) pressed = i;
        }
      return pressed;
    }

    public void DrawMain()
    {
      Backdrop(1);
      if (settings) { DrawSettings(); return; }
      if (slots != Slots.Closed) { DrawSlots(); return; }
      float mid = Look.Width / 2;
      Look.Title(new Rect(0, Look.Height / 2 - 340, Look.Width, 70), "Banners of Hollowmere", 54, Look.Gold);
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
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 14, width, 44), saving ? "Save game" : "Load game", 28, Look.Gold);
      for (int i = 0; i < Saves.Slots.Length; i++)
      {
        var r = new Rect(x + 24, y + 70 + i * row, width - 48, row - 10);
        var save = Saves.Summary(i);
        string problem = Saves.Problem(i);
        Look.Box(r, Look.Shade, Look.Line);
        Look.Text(new Rect(r.x + 12, r.y + 6, 160, 26), Saves.Slots[i], 18, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold);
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
      const float width = 420, height = 374;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 18, width, 44), "Settings", 28, Look.Gold);
      var sounds = game.Sounds;
      Look.Text(new Rect(x + 30, y + 84, 120, 30), "Sound", 18, Look.Ink, TextAnchor.MiddleLeft);
      sounds.Volume = Look.Slider(new Rect(x + 130, y + 84, 190, 30), sounds.Volume);
      Look.Text(new Rect(x + 330, y + 84, 60, 30), Mathf.RoundToInt(sounds.Volume * 100) + "%", 18, Look.Dim, TextAnchor.MiddleRight);
      if (Look.Button(new Rect(x + 30, y + 132, width - 60, 42), sounds.Muted ? "Sound is off" : "Sound is on", !sounds.Muted)) { sounds.Muted = !sounds.Muted; sounds.Play("coins", 1); }
      if (Look.Button(new Rect(x + 30, y + 184, width - 60, 42), Recordings.On ? "Games are recorded" : "Games are not recorded", Recordings.On)) Recordings.On = !Recordings.On;
      if (Look.Button(new Rect(x + 30, y + 236, width - 60, 42), "Open the replay folder")) Recordings.OpenFolder();
      if (Look.Button(new Rect(x + 30, y + 304, width - 60, 42), "Back") || EscapePressed()) { sounds.Save(); settings = false; }
    }

    /// <summary>The region picked on the card, or null for a random one.</summary>
    string region;

    static readonly string[] Rules =
    {
      "Build|guild halls and recruit heroes from them.", "Post bounties|on monsters, lairs or dark land to steer heroes.",
      "Tax collectors|bring in all your gold. Keep them alive.", "Destroy all eight lairs|to win. Lose the Keep and you lose."
    };

    public void DrawMapSelection()
    {
      Backdrop(1);
      const float width = 640, height = 640, edge = 26, gap = 8, tile = 56;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2, wide = width - edge * 2, cell = (wide - gap * 2) / 3;
      Look.Card(new Rect(x, y, width, height));
      x += edge;
      Look.Title(new Rect(x, y + 20, wide, 36), "Banners of Hollowmere", 28, Look.Gold, TextAnchor.MiddleLeft);
      Look.Text(new Rect(x, y + 60, wide, 26), "Choose your region", 16, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);
      Region chosen = null;
      for (int i = 0; i <= GameData.Regions.Length; i++)
      {
        var region = i == 0 ? null : GameData.Regions[i - 1];
        var r = new Rect(x + i % 3 * (cell + gap), y + 92 + i / 3 * (tile + gap), cell, tile);
        bool on = this.region == region?.Key;
        if (on) chosen = region;
        if (Look.Plate(r, on)) this.region = region?.Key;
        if (on) Look.Shape(new Rect(r.x - 1, r.y - 1, r.width + 2, r.height + 2), Look.Gold, 8, 2);
        Swatch(new Rect(r.x + 9, r.y + 10, 36, 36), region, on ? Look.Chosen : Look.Wood2);
        Look.Text(new Rect(r.x + 54, r.y + 8, r.width - 56, 20), region == null ? "Random" : region.Name, 15, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold, false);
        Look.Text(new Rect(r.x + 54, r.y + 28, r.width - 56, 18), region == null ? "Any of the four" : region.Power > 1 ? "Fewer, tougher foes" : "Standard foes", 13, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      }
      float line = y + 92 + 2 * (tile + gap) + 6;
      var about = new Rect(x, line, wide, 104);
      Look.Quote(about);
      Look.Text(new Rect(x + 16, line + 8, wide - 30, 22), chosen == null ? "A random region" : chosen.Name, 16, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold);
      float below = Look.Paragraph(x + 16, line + 32, wide - 30, chosen == null ? "One of the four regions, picked when you raise the banners." : chosen.Description, 16, Look.Ink);
      if (chosen != null) Look.Text(new Rect(x + 16, below, wide - 30, 20), "Lairs: " + LairList(chosen), 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      line = about.yMax + 14;
      line = Look.Paragraph(x, line, wide, "You rule a valley realm, but you can't command your heroes. You build, hire, and pay.", 16, Look.Ink) + 6;
      foreach (string rule in Rules)
      {
        int split = rule.IndexOf('|');
        string first = rule.Substring(0, split);
        float bold = Look.WidthOf(first + " ", 16, Lettering.Bold);
        Look.Shape(new Rect(x + 6, line + 9, 5, 5), Look.Ink, 2.5f);
        Look.Text(new Rect(x + 22, line, wide, 24), first, 16, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold, false);
        Look.Text(new Rect(x + 22 + bold, line, wide, 24), rule.Substring(split + 1), 16, Look.Ink, TextAnchor.MiddleLeft, Lettering.Regular, false);
        line += 26;
      }
      Look.Text(new Rect(x, line + 8, wide, 40), "Drag or WASD to pan, wheel or +/\u2212 to zoom, B for the bounty tool, M for the strength read-out, Space to pause, Esc to cancel or open the menu.", 14, Look.Dim);
      if (Look.Go(new Rect(x, y + height - 66, 200, 44), "Raise the banners")) { game.StartMatch(region); return; }
      if (Look.Button(new Rect(x + 212, y + height - 66, 100, 44), "Back", size: 16) || EscapePressed()) game.ShowMainMenu();
    }

    /// <summary>The colours of a region's ground, or a quarter of each for a random one.</summary>
    static void Swatch(Rect r, Region region, Color around)
    {
      if (region == null)
      {
        float half = r.width / 2;
        for (int i = 0; i < 4; i++) Look.Fill(new Rect(r.x + i % 2 * half, r.y + i / 2 * half, half, half), Look.Hex(GameData.Regions[i % GameData.Regions.Length].Ground));
      }
      else
      {
        Look.Fill(r, Look.Hex(region.Ground));
        for (int i = 0; i < 3; i++) Look.Shape(new Rect(r.x + 4 + i * 10, r.y + 5 + i * 8 % 13, 14 - i * 2, 12 - i), Look.Hex(region.Blotches[(i * 2 + 1) % region.Blotches.Length]), 5);
        if (region.Sand != null) Look.Shape(new Rect(r.x + 14, r.y + 22, 16, 8), Look.Hex(region.Sand[0]), 4);
      }
      // the patch gets round corners the way the map does
      Look.Shape(new Rect(r.x - 4, r.y - 4, r.width + 8, r.height + 8), around, 10, 4);
      Look.Shape(r, new Color(0, 0, 0, .4f), 6, 1);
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
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 18, width, 44), title, 28, Look.Gold);
      Look.Text(new Rect(x + 30, y + 72, width - 60, 80), text, 17, Look.Ink, TextAnchor.UpperCenter);
      first = Look.Go(new Rect(x + 30, y + height - 62, 220, 44), yes, size: 18);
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
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 20, width, 50), won ? "Victory" : world.Rivalry ? "Defeat" : "Hollowmere has fallen", 34, won ? Look.Gold : Look.Red);
      Look.Text(new Rect(x + 30, y + 72, width - 60, 30), Outcome(world, kingdom, won), 17, Look.Ink, TextAnchor.MiddleCenter);
      int kills = 0;
      foreach (var h in kingdom.Roll) kills += h.Kills;
      float line = y + 118;
      Stat("Time", Hud.Clock(world.Time)); Stat("Heroes hired", kingdom.HeroesHired.ToString()); Stat("Heroes fallen", kingdom.HeroesFallen.ToString());
      Stat("Monsters slain by heroes", kills.ToString()); Stat("Tax gathered", kingdom.Banked + " gold");
      var best = new List<Hero>(kingdom.Roll);
      best.Sort((a, b) => b.Kills.CompareTo(a.Kills));
      line += 10;
      Look.Text(new Rect(x + 40, line, width - 80, 26), "Greatest heroes", 18, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);
      line += 28;
      for (int i = 0; i < 3 && i < best.Count; i++) Stat(best[i].Name + ", level " + best[i].Level + " " + best[i].Title + (best[i].Dead ? " (fallen)" : ""), best[i].Kills + " kills");
      if (Look.Go(new Rect(x + 30, y + height - 62, 220, 44), game.Online != null ? "Play online again" : "Choose a map", size: 18)) { if (game.Online != null) { online.Reset(); game.ShowOnline(); } else game.ShowMapSelection(); return; }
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
