using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // Everything around the map, laid out like the browser game: a title strip, the map in its frame, a ledger on the right and a toolbar below.
  public sealed partial class Hud
  {
    const float Margin = 12, TopHeight = 32, BarHeight = 90, SideWidth = 290, Gap = 6, FrameLine = 3, FrameRound = 10, MiniHeight = 205.5f, LogHeight = 112;
    const int LogLength = 30;
    static readonly int[] Rewards = { 50, 100, 200, 400 };

    /// <summary>The frame around the map, and the part of the map that shows inside it.</summary>
    Rect frame, stage, ledger, bar;

    void Arrange()
    {
      float y = Gap + TopHeight + Gap, height = Look.Height - y - BarHeight - Gap * 2;
      frame = new Rect(Margin, y, Look.Width - Margin * 2 - SideWidth - 10, height);
      stage = new Rect(frame.x + FrameLine, frame.y + FrameLine, frame.width - FrameLine * 2, frame.height - FrameLine * 2);
      ledger = new Rect(frame.xMax + 10, y, SideWidth, height);
      bar = new Rect(Margin, Look.Height - BarHeight - Gap, Look.Width - Margin * 2, BarHeight);
    }

    /// <summary>Where the map goes, in screen pixels from the top left. It reaches a little under its frame, so no gap can show between them.</summary>
    public Rect MapPlace() { Arrange(); return Look.Pixels(new Rect(stage.x - 2, stage.y - 2, stage.width + 4, stage.height + 4)); }

    void DrawFrame()
    {
      Look.Fill(new Rect(0, 0, Look.Width, frame.y), Look.Background);
      Look.Fill(new Rect(0, frame.yMax, Look.Width, Look.Height - frame.yMax), Look.Background);
      Look.Fill(new Rect(0, frame.y - 1, frame.x, frame.height + 2), Look.Background);
      Look.Fill(new Rect(frame.xMax, frame.y - 1, Look.Width - frame.xMax, frame.height + 2), Look.Background);
      // a thick outline whose inner edge is round covers the corners of the map
      const float cover = 10;
      Look.Shape(new Rect(frame.x - cover, frame.y - cover, frame.width + cover * 2, frame.height + cover * 2), Look.Background, FrameRound + cover, cover);
      Look.Shape(new Rect(frame.x - 2, frame.y - 2, frame.width + 4, frame.height + 4), Look.Edge, FrameRound + 2, 2);
      Look.Shape(frame, Look.Line, FrameRound, FrameLine);
    }

    // ---------- title strip ----------

    static readonly string[] PhaseNames = { "Day", "Dusk", "Night", "Dawn" };

    void DrawTop()
    {
      const string name = "Banners of Hollowmere";
      var strip = new Rect(Margin, Gap, Look.Width - Margin * 2, TopHeight);
      Look.Title(strip, name, 26, Look.Gold, TextAnchor.MiddleLeft);
      float left = strip.x + Look.WidthOf(name, 26, Lettering.Title);

      // from the right: menu, sound, speed
      float x = strip.xMax;
      var sounds = game.Sounds;
      if (Right("Menu", false)) game.OpenMenu();
      x -= 100;
      float volume = Look.Slider(new Rect(x + 4, strip.y, 92, TopHeight), sounds.Volume);
      if (volume != sounds.Volume) { sounds.Volume = volume; volumeMoved = true; }
      if (volumeMoved && GUIUtility.hotControl == 0) { sounds.Save(); volumeMoved = false; }
      float label = Look.WidthOf("Volume", 14);
      Look.Text(new Rect(x - label - 4, strip.y, label + 4, TopHeight), "Volume", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      x -= label + 14;
      if (Right(sounds.Muted ? "Sound off" : "Sound on", !sounds.Muted)) { sounds.Muted = !sounds.Muted; sounds.Save(); sounds.Play("coins", 1); }
      for (int s = 3; s >= 1; s--) if (Right(s + "x", !game.Paused && game.Speed == s, game.ControlsTime)) SetSpeed(s);
      if (Right("Pause", game.Paused, game.ControlsTime)) TogglePause();

      // in between: the state of the realm
      int heroes = 0;
      foreach (var h in World.Heroes) if (h.Kingdom == Kingdom) heroes++;
      var figures = new[] { ("Treasury", Kingdom.Gold.ToString(), Look.Gold, 19), ("Heroes", heroes.ToString(), Look.Ink, 16), ("Lairs left", World.LairsLeft.ToString(), Look.Ink, 16), ("Day", World.Day.ToString(), Look.Ink, 16), ("Time", Clock(World.Time), Look.Ink, 16) };
      const float between = 16, icon = 24;
      float length = icon - between;
      foreach (var f in figures) length += Look.WidthOf(f.Item1, 16) + 5 + Look.WidthOf(f.Item2, f.Item4, Lettering.Bold) + between;
      float at = left + Mathf.Max(12, (x - left - length) / 2);
      foreach (var f in figures)
      {
        Write(f.Item1, 16, Look.Dim, Lettering.Regular, 5);
        Write(f.Item2, f.Item4, f.Item3, Lettering.Bold, between);
        if (f.Item1 != "Day") continue;
        var r = new Rect(at - between + 5, strip.y + TopHeight / 2 - 9, 18, 18);
        Look.Picture(r, PhasePicture(World.Phase), World.Phase == DayPhase.Night ? NightBlue : World.Phase == DayPhase.Day ? Look.Hex("#ffe9a8") : Look.Hex("#ffb066"));
        if (r.Contains(pointer)) tip = PhaseNames[(int)World.Phase] + "\nIn the dark the undead, wraiths, spiders and hounds are bolder, and heroes see less far.";
        at += icon;
      }

      bool Right(string text, bool on, bool enabled = true)
      {
        float width = Look.ButtonWidth(text, 15, 10);
        x -= width;
        bool clicked = Look.Button(new Rect(x, strip.y, width, TopHeight), text, on, enabled);
        x -= 4;
        return clicked;
      }
      void Write(string text, int size, Color c, Lettering letters, float after)
      {
        float width = Look.WidthOf(text, size, letters);
        Look.Text(new Rect(at, strip.y, width + 4, TopHeight), text, size, c, TextAnchor.MiddleLeft, letters, false);
        at += width + after;
      }
    }
    bool volumeMoved;
    static readonly Color NightBlue = Look.Hex("#a9bcf0");
    static readonly Texture2D[] phasePictures = new Texture2D[4];

    /// <summary>A sun by day, a moon by night, and half a sun in between.</summary>
    static Texture2D PhasePicture(DayPhase phase)
    {
      if (phasePictures[(int)phase] != null) return phasePictures[(int)phase];
      const int size = 48, fine = 4;
      var pixels = new Color32[size * size];
      for (int py = 0; py < size; py++)
        for (int px = 0; px < size; px++)
        {
          int hits = 0;
          for (int i = 0; i < fine * fine; i++)
          {
            float x = (px + (i % fine + .5f) / fine) / size * 2 - 1, y = (py + (i / fine + .5f) / fine) / size * 2 - 1, far = Mathf.Sqrt(x * x + y * y);
            if (phase == DayPhase.Night) { if (far < .82f && (x - .42f) * (x - .42f) + (y - .2f) * (y - .2f) > .5f) hits++; continue; }
            float turn = Mathf.Atan2(y, x) / Mathf.PI * 4, ray = Mathf.Abs(turn - Mathf.Round(turn));
            bool sun = far < .46f || far > .6f && far < .95f && ray * far < .13f;
            if (sun && (phase == DayPhase.Day || y > -.08f)) hits++;
          }
          pixels[py * size + px] = new Color32(255, 255, 255, (byte)(255 * hits / (fine * fine)));
        }
      return phasePictures[(int)phase] = Scenery.Picture(pixels, size, size);
    }

    // ---------- on top of the map ----------

    void DrawZoom()
    {
      const float size = 44;
      if (Look.Button(Cover(new Rect(stage.xMax - size - 8, stage.yMax - size * 2 - 12, size, size)), "+", size: 22)) Zoom(1 / ZoomStep);
      if (Look.Button(Cover(new Rect(stage.xMax - size - 8, stage.yMax - size - 8, size, size)), "\u2212", size: 22)) Zoom(ZoomStep);
    }

    void DrawToast()
    {
      string shout = WaitingFor() ?? (Time.unscaledTime < toastUntil ? toast : "");
      if (shout == "") return;
      // beside the read-out when it is open, unless that leaves too little room
      float left = directors && stage.width - ReadOutWidth - 8 >= 320 ? stage.x + 8 + ReadOutWidth : stage.x, room = stage.xMax - left;
      float most = room * (left > stage.x ? .9f : .7f), width = Mathf.Min(most, Look.WidthOf(shout, 17, Lettering.Medium) + 32), height = Look.HeightOf(shout, width - 28, 17, Lettering.Medium) + 14;
      var r = new Rect(left + (room - width) / 2, stage.y + 10, width, height);
      Look.Box(r, Look.Alpha(Look.Background, .92f), Look.Gold, 8);
      Look.Text(new Rect(r.x + 14, r.y, r.width - 28, r.height), shout, 17, Look.Ink, TextAnchor.MiddleCenter, Lettering.Medium);
    }

    /// <summary>Why an online game stands still, or null.</summary>
    string WaitingFor()
    {
      if (game.Online == null || World.Over) return null;
      if (game.Online.Waiting != null) return "Waiting for " + game.Online.Waiting + "...";
      return game.Paused && !game.ControlsTime ? World.Kingdoms[0].Name + " has paused the game." : null;
    }

    /// <summary>Everyone in the match, in the colour of their realm.</summary>
    void DrawPlayers()
    {
      var r = Cover(new Rect(stage.x + 8, stage.y + 8, 200, World.Kingdoms.Count * 24 + 10));
      Look.Box(r, Look.Alpha(Look.Background, .85f), Look.Line, 7);
      float y = r.y + 5;
      foreach (var k in World.Kingdoms)
      {
        Look.Shape(new Rect(r.x + 10, y + 6, 12, 12), Look.Alpha(MapView.ColorOf(k), k.Lost ? .4f : 1), 3);
        Look.Text(new Rect(r.x + 30, y, r.width - 34, 24), k.Name + (k == Kingdom ? " (you)" : "") + (k.Lost ? ", fallen" : ""), 15, k.Lost ? Look.Dim : Look.Ink, TextAnchor.MiddleLeft, Lettering.Medium, false);
        y += 24;
      }
    }

    void DrawTips()
    {
      string text = tip;
      if (text == null && placing != null) text = GameData.Buildings[placing].Name + "\nClick near your town to build. Hold Shift to build more. Right click or Esc cancels.";
      if (text == null && bountyTool) text = "Bounty of " + reward + " gold\nClick a monster, a lair or any land. Hold Shift to post more. Right click or Esc cancels.";
      if (text == null && casting != null) text = casting.Name + "\n" + casting.Description + " Right click or Esc cancels.";
      if (text == null) return;
      int split = text.IndexOf('\n');
      string title = text.Substring(0, split), body = text.Substring(split + 1);
      float width = Mathf.Min(440, Mathf.Max(Look.WidthOf(title, 17, Lettering.Title), Look.WidthOf(body, 15)) + 30), height = Look.HeightOf(body, width - 28, 15) + 42;
      var r = new Rect(stage.center.x - width / 2, stage.yMax - height - 10, width, height);
      Look.Box(r, Look.Alpha(Look.Background, .95f), Look.Gold, 8);
      Look.Text(new Rect(r.x + 14, r.y + 8, width - 24, 24), title, 17, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title, false);
      Look.Text(new Rect(r.x + 14, r.y + 33, width - 28, height - 34), body, 15, Look.Ink);
    }

    // ---------- toolbar ----------

    static readonly List<BuildingType> Buildable = FindBuildable();
    /// <summary>The toolbar shows the buildings of one Keep tier at a time.</summary>
    int tierPage;

    static List<BuildingType> FindBuildable()
    {
      var list = new List<BuildingType>();
      foreach (var key in GameData.BuildOrder) if (Sim.World.Available(GameData.Buildings[key])) list.Add(GameData.Buildings[key]);
      return list;
    }

    void DrawBar()
    {
      Look.Panel(bar);
      if (Kingdom.Lost) { Look.Text(bar, "Your Keep has fallen. You are watching the rest of the game.", 16, Look.Dim, TextAnchor.MiddleCenter); return; }
      const float high = 37;
      DrawBuildings(new Rect(bar.x + 6, bar.y + 6, bar.width - 12, high));
      DrawTools(new Rect(bar.x + 6, bar.y + 6 + high + 4, bar.width - 12, high));
    }

    void DrawBuildings(Rect row)
    {
      // temples of other faiths are left out, and all of them until the Keep can take a faith
      var tiers = new List<int>();
      foreach (var t in Buildable) if (Offered(t) && !tiers.Contains(t.KeepTier)) tiers.Add(t.KeepTier);
      tiers.Sort();
      tierPage = (tierPage + tiers.Count) % tiers.Count;
      int shown = tierPage, tier = tiers[shown];
      bool locked = Kingdom.KeepTier < tier;
      float x = row.x;
      if (Look.Button(new Rect(x, row.y, 30, row.height), "\u2039", size: 22)) tierPage--;
      x += 40;
      string under = "Keep tier " + tier + (locked ? " (locked)" : "");
      Look.Text(new Rect(x, row.y + 1, 90, 18), "Build", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      Look.Text(new Rect(x, row.y + 18, 110, 17), under, 12, Look.Gold, TextAnchor.MiddleLeft, Lettering.Regular, false);
      x += Look.WidthOf(under, 12) + 10;
      foreach (var t in Buildable)
      {
        if (!Offered(t) || t.KeepTier != tier) continue;
        int cost = World.CostOf(Kingdom, t.Key);
        string price = locked ? "Keep tier " + tier : cost + " gold";
        var r = new Rect(x, row.y, BadgeWidth(t.Name, price, 32), row.height);
        if (Badge(r, t.Name, price, placing == t.Key, !locked && (Kingdom.Gold >= cost || placing == t.Key), Art.Texture(Art.BuildingName(t.Key, 1, Kingdom.Faith)), Color.white)) { string pick = placing == t.Key ? null : t.Key; CancelTool(); placing = pick; }
        if (r.Contains(pointer)) tip = t.Name + "\n" + t.Description + (locked ? " Needs the Crown Keep at tier " + tier + "." : "");
        x = r.xMax + 4;
      }
      if (Look.Button(new Rect(x, row.y, 30, row.height), "\u203A", size: 22)) tierPage++;
      Look.Text(new Rect(x + 38, row.y, 50, row.height), shown + 1 + " / " + tiers.Count, 12, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
    }

    bool Offered(BuildingType t) => t.Faith == null || t.Faith == Kingdom.Faith;

    void DrawTools(Rect row)
    {
      float x = row.x + 4;
      Label("Bounty");
      const string hint = "click a target";
      var post = new Rect(x, row.y, BadgeWidth("Post bounty", hint, 14), row.height);
      if (Badge(post, "Post bounty", hint, bountyTool, true, null, Look.Gold, true)) ToggleBounty();
      if (post.Contains(pointer)) tip = "Bounty (B)\nPick a reward, then click a monster or lair to have it killed, or any land to have it scouted. Heroes decide for themselves if it is worth it.";
      x = post.xMax + 4;
      foreach (int amount in Rewards)
      {
        float width = Look.ButtonWidth(amount.ToString(), 15, 8);
        if (Look.Button(new Rect(x, row.y, width, row.height), amount.ToString(), reward == amount)) reward = amount;
        x += width + 4;
      }
      x += 6;
      Label("Powers");
      var open = Powers.FindAll(p => World.TempleFor(Kingdom, p) != null);
      open.Sort((a, b) => a.Level != b.Level ? a.Level - b.Level : a.Cost - b.Cost);
      if (open.Count == 0) { Look.Text(new Rect(x, row.y, 500, row.height), Kingdom.Faith != null ? "Build a temple to unlock god powers." : "Choose a faith and build a temple to unlock god powers.", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false); return; }
      // buttons shrink when there are too many for one row
      float widest = (row.xMax - x) / open.Count - 4;
      foreach (var p in open)
      {
        var r = new Rect(x, row.y, Mathf.Min(widest, BadgeWidth(p.Name, "choose a target", 14)), row.height);
        PowerButton(r, p);
        x = r.xMax + 4;
      }

      void Label(string text)
      {
        float width = Look.WidthOf(text, 14);
        Look.Text(new Rect(x, row.y, width + 4, row.height), text, 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
        x += width + 8;
      }
    }

    static float BadgeWidth(string name, string under, float picture) => Mathf.Ceil(Mathf.Max(Look.WidthOf(name, 15, Lettering.Medium), Look.WidthOf(under, 12))) + picture + 25;

    /// <summary>A button with a picture or a patch of colour, a name, and a smaller golden line under it.</summary>
    static bool Badge(Rect r, string name, string under, bool on, bool enabled, Texture2D picture, Color patch, bool bounty = false)
    {
      bool clicked = Look.Plate(r, on, enabled, bounty);
      float alpha = enabled ? 1 : .45f, x = r.x + 8;
      if (picture != null) { Look.Picture(new Rect(x - 2, r.y + 3, 34, r.height - 6), picture, alpha); x += 38; }
      else { Look.Shape(new Rect(x, r.center.y - 7, 14, 14), Look.Alpha(patch, alpha), 3); x += 21; }
      int size = 15;
      while (size > 11 && Look.WidthOf(name, size, Lettering.Medium) > r.xMax - x - 3) size--;
      Look.Text(new Rect(x, r.y + 2, r.xMax - x, 18), name, size, Look.Alpha(on ? Color.white : Look.Ink, alpha), TextAnchor.MiddleLeft, Lettering.Medium, false);
      Look.Text(new Rect(x, r.y + 18, r.xMax - x, 16), under, 12, Look.Alpha(Look.Gold, alpha), TextAnchor.MiddleLeft, Lettering.Regular, false);
      return clicked;
    }

    static readonly List<PowerType> Powers = new List<PowerType>(GameData.Powers.Values);

    void PowerButton(Rect r, PowerType power)
    {
      var temple = World.TempleFor(Kingdom, power);
      float wait = temple == null ? 0 : temple.PowerReadyAt[power.Level] - World.Time;
      bool ready = temple != null && World.PowerProblem(temple, power) == null, on = casting == power;
      if (Badge(r, power.Name, on ? "choose a target" : wait > 0 ? "ready in " + Mathf.CeilToInt(wait) + "s" : power.Cost + " gold", on, ready || on, null, Look.Hex(power.Color))) TakeUp(power);
      if (r.Contains(pointer)) tip = power.Name + "\n" + power.Description + " Costs " + power.Cost + " gold, ready again after " + power.Every + " seconds.";
    }

    void TakeUp(PowerType power) { var pick = casting == power ? null : power; CancelTool(); casting = pick; }

    // ---------- ledger ----------

    readonly Look.Scroll details = new Look.Scroll(), logScroll = new Look.Scroll();

    void DrawSide()
    {
      Look.Panel(ledger);
      float x = ledger.x + 8, width = ledger.width - 16;
      DrawMiniMap(new Rect(x, ledger.y + 8, width, MiniHeight));
      var words = new Rect(x, ledger.yMax - LogHeight - 4, width, LogHeight);
      float top = ledger.y + 8 + MiniHeight + 6;
      if (ShownBounty != null) { DrawDetails(new Rect(x, top, width, ledger.yMax - 6 - top)); return; } // the heroes going for it need the room of the log
      DrawDetails(new Rect(x, top, width, words.y - 12 - top));
      Look.Fill(new Rect(x, words.y - 7, width, 1), Look.Line);
      DrawLog(words);
    }

    void DrawLog(Rect r)
    {
      Look.BeginScroll(r, logScroll);
      float start = -logScroll.At, y = start;
      foreach (string entry in log) y = Look.Paragraph(0, y, r.width - 10, entry, 14, Look.Dim) + 1;
      Look.EndScroll(logScroll, y - start);
    }

    void DrawMiniMap(Rect r)
    {
      var e = Event.current;
      if (GUI.enabled && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag && !pressed && GUIUtility.hotControl == 0) && e.button == 0 && r.Contains(pointer))
      {
        following = false;
        Map.LookAt((pointer.x - r.x) / r.width * Sim.Map.Width, (pointer.y - r.y) / r.height * Sim.Map.Height);
        e.Use();
      }
      if (e.type != EventType.Repaint) return;
      Look.Picture(r, Map.GroundTexture, Color.white);
      Look.Picture(r, Map.FogTexture, Color.white);
      foreach (var b in World.Buildings) if (Map.Visible(b)) Dot(b.X, b.Y, b.Type.Key == "keep" ? 8 : b.Type.Key == "house" ? 3 : 5, Several ? MapView.ColorOf(b.Kingdom) : b.HurtAt > World.Time - 3 ? Look.Red : b.Type.Key == "house" ? HouseDot : TownDot);
      foreach (var p in World.Places) if (Map.Visible(p)) Dot(p.X, p.Y, p.Type.Key == "hamlet" ? 6 : 4, PlaceColor(p));
      foreach (var l in World.Lairs) if (!l.Type.Town && Map.Visible(l)) Dot(l.X, l.Y, l.Type.Outbuilding ? 4 : 7, LairPurple);
      foreach (var m in World.Monsters) if (Map.Visible(m)) Dot(m.X, m.Y, 3, MonsterDot);
      foreach (var p in World.Pets) if (Map.Visible(p)) Dot(p.X, p.Y, 2, Several ? MapView.ColorOf(p.Kingdom) : PetDot);
      foreach (var h in World.Heroes) if (!h.Inside && Map.Visible(h)) Dot(h.X, h.Y, 3, Several ? MapView.ColorOf(h.Kingdom) : Color.white);
      foreach (var b in World.Bounties) if (b.Kingdom == Kingdom) Dot(b.AtX, b.AtY, 4, SelectedRing);
      Vector2 view = Map.ViewSize, middle = Map.Center;
      Look.Shape(Rect.MinMaxRect(X(middle.x - view.x / 2), Y(middle.y - view.y / 2), X(middle.x + view.x / 2), Y(middle.y + view.y / 2)), Color.white, 0, 1.5f);
      // round corners, as on the frame of the map
      Look.Shape(new Rect(r.x - 4, r.y - 4, r.width + 8, r.height + 8), Look.Wood, 10, 4);
      Look.Shape(r, Look.Line, 6, 1);

      float X(float mapX) => r.x + Mathf.Clamp01(mapX / Sim.Map.Width) * r.width;
      float Y(float mapY) => r.y + Mathf.Clamp01(mapY / Sim.Map.Height) * r.height;
      void Dot(float mapX, float mapY, float size, Color c) => Look.Fill(new Rect(X(mapX) - size / 2, Y(mapY) - size / 2, size, size), c);
    }

    static readonly Color HouseDot = Look.Hex("#d8c8a6"), TownDot = Look.Hex("#4f7fd0"), MonsterDot = Look.Hex("#ff4a3a"), PetDot = Look.Hex("#7aff8a");
    static Color PlaceColor(Place p) => p.Held ? HeldPlace : p.Type.Key == "hamlet" ? FreePlace : p.Used ? UsedPlace : NewPlace;
    static readonly Color HeldPlace = Look.Hex("#e07050"), FreePlace = Look.Hex("#e8d090"), UsedPlace = Look.Hex("#6a7a76"), NewPlace = Look.Hex("#8fe0d0");

    // ---------- choosing a faith ----------

    bool choosingFaith, wasPaused;
    /// <summary>The card has opened by itself in this match, or the player has opened it. It does so once; after "Not yet" it waits in the Keep's panel.</summary>
    bool faithOffered;
    /// <summary>The card takes no clicks before this moment, so a click meant for the map can't choose a faith for good.</summary>
    float faithsOpenAt;
    const float FaithClickDelay = .5f;
    static readonly Dictionary<string, Color> FaithColors = new Dictionary<string, Color> { ["star"] = Look.Hex("#ffe28a"), ["earth"] = Look.Hex("#8fd06a"), ["old"] = Look.Hex("#b070ff") };

    /// <summary>Opens the card as soon as the Keep reaches tier 2. A loaded game stays as it is until the player lets it run.</summary>
    void OfferFaith()
    {
      if (faithOffered || game.Paused || !Kingdom.AwaitsFaith) return;
      OpenFaiths();
      faithsOpenAt = Time.unscaledTime + FaithClickDelay;
    }

    void OpenFaiths()
    {
      CancelTool();
      dragging = pressed = false;
      choosingFaith = faithOffered = true;
      wasPaused = game.Paused;
      if (game.Online == null) game.SetTime(true, game.Speed);
    }

    void CloseFaiths()
    {
      choosingFaith = false;
      if (game.Online == null) game.SetTime(wasPaused, game.Speed);
    }

    void DrawFaiths()
    {
      if (!Kingdom.AwaitsFaith) { CloseFaiths(); return; }
      const float width = 560, choice = 106;
      float height = 116 + GameData.Faiths.Count * (choice + 8) + 56;
      Look.Shape(frame, Look.Alpha(Look.Dark, .8f), FrameRound);
      var r = new Rect(stage.center.x - width / 2, stage.center.y - height / 2, width, height);
      Look.Card(r);
      Look.Title(new Rect(r.x + 24, r.y + 18, width - 48, 34), "Choose a faith", 28, Look.Gold, TextAnchor.MiddleLeft);
      Look.Text(new Rect(r.x + 24, r.y + 60, width - 48, 48), "Your Keep has grown. Choose which gods your realm will follow. This cannot be changed.", 16, Look.Ink);
      float y = r.y + 112;
      foreach (var f in GameData.Faiths.Values)
      {
        var b = new Rect(r.x + 24, y, width - 48, choice);
        var color = FaithColors.TryGetValue(f.Key, out var c) ? c : Look.Gold;
        if (Look.Plate(b)) { Send(CommandKind.ChooseFaith, f.Key); CloseFaiths(); }
        Look.Shape(b, color, 8, 2);
        Look.Text(new Rect(b.x + 14, b.y + 8, b.width - 28, 22), f.Name, 17, color, TextAnchor.MiddleLeft, Lettering.Bold);
        Look.Text(new Rect(b.x + 14, b.y + 32, b.width - 28, 22), f.Description, 14, Look.Ink);
        var temples = new List<string>();
        foreach (string key in f.Temples) temples.Add(GameData.Buildings[key].Name + " (Keep tier " + GameData.Buildings[key].KeepTier + ")");
        Look.Text(new Rect(b.x + 14, b.y + 56, b.width - 28, 40), "Temples: " + string.Join(", ", temples), 13, Look.Dim);
        y += choice + 8;
      }
      if (Look.Button(new Rect(r.x + 24, r.yMax - 54, 120, 38), "Not yet")) CloseFaiths();
    }
  }
}
