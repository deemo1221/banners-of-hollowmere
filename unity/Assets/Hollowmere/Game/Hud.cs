using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Everything on screen during a match apart from the map itself, and the mouse and keyboard controls.</summary>
  public sealed class Hud
  {
    const float TopHeight = 46, BottomHeight = 92, SideWidth = 300, MiniWidth = 240, MiniHeight = 180, DragStart = 6;
    static readonly int[] Rewards = { 50, 100, 200, 400 };

    readonly GameRoot game;
    readonly List<Rect> panels = new List<Rect>();
    readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
    readonly List<string> log = new List<string>();
    int selected, reward = 100;
    string placing, toast = "", tip;
    /// <summary>The god power waiting for a click on the map.</summary>
    PowerType casting;
    /// <summary>The hero list opens from the Keep. A hero picked from it offers the way back.</summary>
    bool rosterOpen, fromRoster, sortByClass;
    bool bountyTool, dragging, pressed;
    float toastUntil;
    Vector2 pressedAt, lastDrag, rosterScroll, graveScroll, stockScroll, pointer;

    public Hud(GameRoot game) { this.game = game; }

    MapView Map => game.Map;
    World World => game.Session.World;
    Kingdom Kingdom => Map.Kingdom;
    bool Several => World.Kingdoms.Count > 1;

    public void Reset()
    {
      selected = 0; placing = null; casting = null; bountyTool = rosterOpen = fromRoster = dragging = pressed = false; toast = "";
      log.Clear(); held.Clear(); panels.Clear();
    }

    public void ReleaseKeys() { held.Clear(); dragging = pressed = false; }

    public static string Clock(float seconds) => (int)(seconds / 60) + ":" + ((int)seconds % 60).ToString("00");

    public void Note(GameEvent e)
    {
      if (e.Kind == EventKind.Toast) { toast = e.Text; toastUntil = Time.unscaledTime + 4; return; }
      string entry = Clock(World.Time) + "  " + e.Text;
      if (log.Count > 0 && log[log.Count - 1] == entry) return; // two villages can say the same thing at once
      log.Add(entry);
      if (log.Count > 7) log.RemoveAt(0);
    }

    void Send(CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0) =>
      game.Session.Send(new Command { Kind = kind, Key = key, Target = target, X = x, Y = y, Amount = amount });

    // ---------- camera keys ----------

    public void MoveCamera(float dt)
    {
      float x = 0, y = 0;
      if (held.Contains(KeyCode.A) || held.Contains(KeyCode.LeftArrow)) x--;
      if (held.Contains(KeyCode.D) || held.Contains(KeyCode.RightArrow)) x++;
      if (held.Contains(KeyCode.W) || held.Contains(KeyCode.UpArrow)) y--;
      if (held.Contains(KeyCode.S) || held.Contains(KeyCode.DownArrow)) y++;
      if (x != 0 || y != 0) Map.Pan(x * Screen.height * .9f * dt, y * Screen.height * .9f * dt);
    }

    // ---------- one frame ----------

    /// <summary>Draws the interface. When it is not live (a menu is open on top) it ignores the mouse and keyboard.</summary>
    public void Draw(bool live)
    {
      if (game.Session == null) return;
      live &= !World.Over && game.Online?.Ended == null;
      if (!live) ReleaseKeys();
      GUI.enabled = live;
      var e = Event.current;
      pointer = e.mousePosition;
      if (e.type == EventType.Layout) panels.Clear();
      tip = null;
      if (live && Keys(e)) return;
      if (e.type == EventType.Repaint) DrawOverMap();
      DrawTop();
      DrawLog();
      DrawBuildBar();
      DrawMiniMap();
      DrawPowers();
      DrawSelection();
      DrawTips();
      GUI.enabled = true;
      if (live) Mouse(e);
    }

    Rect Panel(Rect r)
    {
      if (Event.current.type == EventType.Layout) panels.Add(r);
      Look.Panel(r);
      return r;
    }

    bool OverPanel(Vector2 at) => panels.Exists(p => p.Contains(at));

    bool Keys(Event e)
    {
      if (e.type == EventType.KeyUp) { held.Remove(e.keyCode); return false; }
      if (e.type != EventType.KeyDown || e.keyCode == KeyCode.None || !held.Add(e.keyCode)) return false;
      switch (e.keyCode)
      {
        case KeyCode.Escape:
          if (placing != null || casting != null || bountyTool) CancelTool(); else game.OpenMenu();
          e.Use();
          return true;
        case KeyCode.Space: TogglePause(); break;
        case KeyCode.Alpha1: SetSpeed(1); break;
        case KeyCode.Alpha2: SetSpeed(2); break;
        case KeyCode.Alpha3: SetSpeed(3); break;
        case KeyCode.B: ToggleBounty(); break;
        case KeyCode.Home: Map.LookAt(Kingdom.Keep.X, Kingdom.Keep.Y); break;
      }
      return false;
    }

    void SetSpeed(int speed) { if (game.ControlsTime) game.SetTime(false, speed); }
    void TogglePause() { if (game.ControlsTime) game.SetTime(!game.Paused, game.Speed); }
    void CancelTool() { placing = null; casting = null; bountyTool = false; }
    void ToggleBounty() { bool on = !bountyTool; CancelTool(); bountyTool = on; }

    void Mouse(Event e)
    {
      if (e.type == EventType.ScrollWheel && !OverPanel(pointer)) { Map.ZoomBy(ZoomFactor(e.delta.y), pointer * Look.Scale); e.Use(); }
      else if (e.type == EventType.MouseDown && !OverPanel(pointer))
      {
        if (e.button == 1) CancelTool();
        pressed = true; dragging = false; pressedAt = lastDrag = pointer;
      }
      else if (e.type == EventType.MouseDrag && pressed)
      {
        dragging |= Vector2.Distance(pointer, pressedAt) > DragStart;
        if (dragging) Map.Pan((lastDrag.x - pointer.x) * Look.Scale, (lastDrag.y - pointer.y) * Look.Scale);
        lastDrag = pointer;
      }
      else if (e.rawType == EventType.MouseUp && pressed)
      {
        pressed = false;
        if (!dragging && e.button == 0) Click(Map.ToMap(pointer * Look.Scale), e.shift);
        dragging = false;
      }
    }

    /// <summary>A quick spin arrives as one big step, so the zoom follows its size.</summary>
    static float ZoomFactor(float wheel) => Mathf.Pow(1.07f, Mathf.Clamp(Mathf.Abs(wheel), 2, 12) * (wheel > 0 ? 1 : -1));

    void Click(Vector2 at, bool keepTool)
    {
      if (placing != null)
      {
        bool fits = World.BuildProblem(Kingdom, placing, at.x, at.y) == null;
        Send(CommandKind.Build, placing, x: at.x, y: at.y);
        if (fits && !keepTool) placing = null;
        return;
      }
      if (casting != null) { Cast(at); return; }
      var found = Map.Find(at);
      if (!bountyTool) { selected = found?.Id ?? 0; rosterOpen = fromRoster = false; return; }
      bool target = found is Monster || found is Lair || World.RivalTarget(Kingdom, found);
      Send(CommandKind.PostBounty, target: target ? found.Id : 0, x: at.x, y: at.y, amount: reward);
      if (!keepTool) bountyTool = false;
    }

    /// <summary>Casts at the click. A click that can't work keeps the power in hand, and the rules say what was wrong.</summary>
    void Cast(Vector2 at)
    {
      var target = CastTarget(at);
      if (target != null) at = new Vector2(target.X, target.Y);
      var temple = World.TempleFor(Kingdom, casting);
      if (temple == null) { casting = null; return; }
      Send(CommandKind.CastPower, casting.Key, temple.Id, at.x, at.y);
      if (casting.Target == PowerTarget.Ground ? casting.ReachesFog || Kingdom.Seen(at.x, at.y) : target != null) casting = null;
    }

    /// <summary>The hero or monster a power would hit, for powers that need one.</summary>
    Entity CastTarget(Vector2 at) => casting.Target == PowerTarget.Ground ? null : Map.Find(at, e => casting.Target == PowerTarget.Hero ? e is Hero && World.Friendly(e.Kingdom, Kingdom) : e is Monster);

    // ---------- on top of the map ----------

    Vector2 Spot(float x, float y) => Map.ToScreen(x, y) / Look.Scale;
    float Pixel => (Spot(100, 0) - Spot(0, 0)).x / 100;

    static readonly Color PartyBlue = Look.Hex("#4f86b8"), NightBlue = Look.Hex("#a9bcf0");

    void DrawOverMap()
    {
      foreach (var b in World.Buildings)
      {
        if (!Map.Visible(b)) continue;
        if (!b.Done || b.Order != null) MapBar(b.X, b.Y - b.Radius * 1.5f, 44, b.Done ? b.Order.Progress : b.Progress, Look.Gold);
        if (b.Done && b.HpShare < .99f) MapBar(b.X, b.Y - b.Radius * 1.5f - 7, 44, b.HpShare, Look.Green);
      }
      foreach (var l in World.Lairs) if (Map.Visible(l) && l.HpShare < .99f) MapBar(l.X, l.Y - l.Radius * 2, 50, l.HpShare, Look.Red);
      foreach (var h in World.Heroes) if (!h.Inside && Map.Visible(h) && (h.HpShare < .99f || h.Id == selected)) MapBar(h.X, h.Y - 28, 24, h.HpShare, Look.Green);
      foreach (var p in World.Pets) if (p.HpShare < .99f && Map.Visible(p)) MapBar(p.X, p.Y - 24, 18, p.HpShare, Look.Green);
      foreach (var t in World.Townsfolk) if (t.HpShare < .99f && Map.Visible(t)) MapBar(t.X, t.Y - 24, 20, t.HpShare, Look.Green);
      foreach (var m in World.Monsters) if (m.HpShare < .99f && Map.Visible(m)) MapBar(m.X, m.Y - m.Radius * 2 - 12, 24, m.HpShare, Look.Red);

      if (Several)
        foreach (var k in World.Kingdoms) if (!k.Lost && Map.Visible(k.Keep)) Tag(k.Keep.X, k.Keep.Y + k.Keep.Radius * .5f + 20, k.Name, 14, Color.black, MapView.ColorOf(k));

      var chosen = World.Find(selected);
      if (chosen != null && !Map.Visible(chosen)) chosen = null;
      if (chosen != null) Ring(chosen.X, chosen.Y, chosen.Radius + 8, Look.Gold);
      if (chosen is Hero one && one.Party != null)
        foreach (var h in one.Party.Members)
        {
          if (h.Inside || !Map.Visible(h)) continue;
          if (h != one) Ring(h.X, h.Y, h.Radius + 6, PartyBlue);
          if (h == one.Party.Leader) Tag(h.X, h.Y + 18, "leader", 12, Color.white, Look.Alpha(PartyBlue, .8f));
        }

      floaterSpots.Clear();
      foreach (var h in World.Heroes)
        if (!h.Inside && h.ThoughtFor > 0 && Map.Zoom < 16 && Map.Visible(h)) floaterSpots.Add(Tag(h.X, h.Y - 40, h.Thought, 13, Look.Ink, new Color(.1f, .08f, .06f, .75f * Mathf.Clamp01(h.ThoughtFor))));
      foreach (var b in World.Bounties) if (b.Kingdom == Kingdom) BountyMarker(b);
      DrawFloaters();
      if (casting != null && !OverPanel(pointer))
      {
        var at = Map.ToMap(pointer * Look.Scale);
        var target = CastTarget(at);
        if (casting.Target == PowerTarget.Ground) Ring(at.x, at.y, casting.Radius, casting.ReachesFog || Kingdom.Seen(at.x, at.y) ? Look.Hex(casting.Color) : Look.Red, 1);
        else if (target != null) Ring(target.X, target.Y, target.Radius + 14, Look.Hex(casting.Color), 1);
        else Tag(at.x, at.y + 30, casting.Target == PowerTarget.Hero ? "Click a hero" : "Click a monster", 15, Color.white, Look.Alpha(Look.Red, .9f));
      }
      if (placing != null && !OverPanel(pointer))
      {
        var at = Map.ToMap(pointer * Look.Scale);
        var type = GameData.Buildings[placing];
        string problem = World.BuildProblem(Kingdom, placing, at.x, at.y);
        float width = type.Radius * type.SpriteWidth * Sim.World.BuildingScale * Pixel;
        var picture = Art.Texture(Art.BuildingName(placing, 1, Kingdom.Faith));
        if (picture != null)
        {
          float height = width * picture.height / picture.width;
          Look.Picture(new Rect(pointer.x - width / 2, pointer.y + width * .24f - height, width, height), picture, .7f);
        }
        Ring(at.x, at.y, type.Radius * Sim.World.BuildingScale, problem == null ? Look.Green : Look.Red);
        if (problem != null) Tag(at.x, at.y + type.Radius + 26, problem, 15, Color.white, Look.Alpha(Look.Red, .9f));
      }
    }

    /// <summary>A banner over the one to be killed, or standing on the spot to be scouted, with the reward below it.</summary>
    void BountyMarker(Bounty b)
    {
      const float width = 32, height = 58;
      var r = Tag(b.AtX, b.AtY - (b.Target != null ? b.Target.Radius * 2 + 24 : 0), b.Reward + "g", 15, Color.black, Look.Gold);
      if (r.width > 0) Look.Picture(new Rect(r.center.x - width / 2, r.y - height - 1.5f + 1.5f * Mathf.Sin(World.Time * 2.5f + b.Id), width, height), Art.Texture(Art.BountyName(b)));
    }

    /// <summary>Newer text keeps its spot and pushes older text up, and all of it keeps clear of what heroes say, so lines never cover each other. Seen from far away only words are shown.</summary>
    void DrawFloaters()
    {
      for (int i = Map.Floaters.Count - 1; i >= 0; i--)
      {
        var f = Map.Floaters[i];
        if (f.Number && Map.Zoom > NumbersUpTo) continue;
        var p = Spot(f.X, f.Y - f.Age * 22);
        float width = f.Text.Length * 9 + 4;
        var r = new Rect(p.x - width / 2, p.y - 9, width, 18);
        int hit = -1;
        for (int tries = 0; tries < 8; tries++)
        {
          hit = floaterSpots.FindIndex(o => o.Overlaps(r));
          if (hit < 0) break;
          r.y = floaterSpots[hit].y - r.height - .5f;
        }
        if (hit >= 0) continue; // no room left here
        floaterSpots.Add(r);
        float lift = p.y - 9 - r.y;
        f.Lift = lift > f.Lift ? Mathf.Lerp(f.Lift, lift, .35f) : lift;
        Look.Text(new Rect(p.x - 220, p.y - 12 - f.Lift, 440, 24), f.Text, 15, Look.Alpha(f.Color, Mathf.Clamp01(2 - f.Age * 1.6f)), TextAnchor.MiddleCenter, true, true);
      }
    }
    const float NumbersUpTo = 20;
    /// <summary>Where text already stands this frame.</summary>
    readonly List<Rect> floaterSpots = new List<Rect>();

    void MapBar(float x, float y, float width, float share, Color c)
    {
      var p = Spot(x, y);
      width *= Mathf.Clamp(Pixel, .6f, 1.6f);
      Look.Bar(new Rect(p.x - width / 2, p.y, width, 5), share, c);
    }

    void Ring(float x, float y, float radius, Color c, float flat = .7f)
    {
      int dots = radius > 100 ? 72 : 28;
      for (int i = 0; i < dots; i++)
      {
        float a = i * 2 * Mathf.PI / dots;
        var p = Spot(x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius * flat);
        Look.Fill(new Rect(p.x - 1.5f, p.y - 1.5f, 3, 3), c);
      }
    }

    Rect Tag(float x, float y, string text, int size, Color ink, Color back)
    {
      var p = Spot(x, y);
      if (p.x < -200 || p.y < -50 || p.x > Look.Width + 200 || p.y > Look.Height + 50) return default;
      float width = Look.Style(size, TextAnchor.MiddleCenter, true).CalcSize(new GUIContent(text)).x + 14;
      var r = new Rect(p.x - width / 2, p.y - 11, width, 22);
      Look.Fill(r, back);
      Look.Text(r, text, size, ink, TextAnchor.MiddleCenter, true);
      return r;
    }

    // ---------- top bar ----------

    void DrawTop()
    {
      var bar = Panel(new Rect(0, 0, Look.Width, TopHeight));
      float x = 16;
      Figure("Gold", Kingdom.Gold.ToString(), Look.Gold, 130);
      Figure("Heroes", World.Heroes.FindAll(h => h.Kingdom == Kingdom).Count.ToString(), Look.Ink, 110);
      Figure("Day", World.Day + ", " + World.Phase.ToString().ToLowerInvariant() + "  (" + Clock(World.Time) + ")", World.Phase == DayPhase.Night ? NightBlue : Look.Ink, 190);
      bool attacked = Kingdom.Attack > 0;
      bool weak = Kingdom.Defence < Kingdom.DefenceWanted;
      Figure("Town", attacked ? weak ? "Under attack, outmatched" : "Under attack, holding" : weak ? "Thinly defended" : "Safe", attacked ? Look.Red : weak ? Look.Gold : Look.Green, 330);
      Look.Text(new Rect(x, 0, 200, bar.height), World.Region.Name, 16, Look.Dim, TextAnchor.MiddleLeft);

      float right = Look.Width - 96;
      if (Look.Button(new Rect(right, 7, 84, 32), "Menu")) game.OpenMenu();
      for (int s = 3; s >= 1; s--) if (Look.Button(new Rect(right -= 48, 7, 42, 32), s + "x", !game.Paused && game.Speed == s, game.ControlsTime)) SetSpeed(s);
      if (Look.Button(new Rect(right -= 78, 7, 72, 32), game.Paused ? "Paused" : "Pause", game.Paused, game.ControlsTime)) TogglePause();

      void Figure(string name, string value, Color c, float width)
      {
        Look.Text(new Rect(x, 0, 64, bar.height), name, 15, Look.Dim, TextAnchor.MiddleLeft);
        Look.Text(new Rect(x + name.Length * 8 + 10, 0, width, bar.height), value, 18, c, TextAnchor.MiddleLeft, true);
        x += width + 20;
      }
    }

    // ---------- log and messages ----------

    void DrawLog()
    {
      if (Event.current.type != EventType.Repaint) return;
      float y = TopHeight + 12;
      if (Several) y = DrawPlayers(y);
      for (int i = 0; i < log.Count; i++) y = ShadowLine(y, log[i], Look.Alpha(Look.Ink, .7f + .3f * (i + 1) / log.Count));
      string shout = WaitingFor() ?? (Time.unscaledTime < toastUntil ? toast : "");
      if (shout != "")
      {
        // between the message log and the side panel, wrapping if it has to
        const float left = 430;
        float right = Look.Width - SideWidth - 24;
        var style = Look.Style(20, TextAnchor.MiddleCenter, true);
        var content = new GUIContent(shout);
        float width = Mathf.Min(right - left, style.CalcSize(content).x + 40), height = style.CalcHeight(content, width - 30) + 16;
        var r = new Rect(Mathf.Clamp((Look.Width - width) / 2, left, right - width), TopHeight + 24, width, height);
        Look.Panel(r);
        Look.Text(new Rect(r.x + 15, r.y, r.width - 30, r.height), shout, 20, Look.Gold, TextAnchor.MiddleCenter, true);
      }
    }

    /// <summary>Why an online game stands still, or null.</summary>
    string WaitingFor()
    {
      if (game.Online == null || World.Over) return null;
      if (game.Online.Waiting != null) return "Waiting for " + game.Online.Waiting + "...";
      return game.Paused && !game.ControlsTime ? World.Kingdoms[0].Name + " has paused the game." : null;
    }

    /// <summary>Everyone in the match, in the colour of their realm.</summary>
    float DrawPlayers(float y)
    {
      foreach (var k in World.Kingdoms)
      {
        Look.Fill(new Rect(6, y - 2, 220, 21), Look.Alpha(Look.Background, .72f));
        Look.Fill(new Rect(12, y + 4, 9, 9), Look.Alpha(MapView.ColorOf(k), k.Lost ? .4f : 1));
        Look.Text(new Rect(28, y - 1, 196, 19), k.Name + (k == Kingdom ? " (you)" : "") + (k.Lost ? ", fallen" : ""), 14, k.Lost ? Look.Dim : Look.Ink, TextAnchor.MiddleLeft, true, true);
        y += 21;
      }
      return y + 6;
    }

    static float ShadowLine(float y, string text, Color c)
    {
      float height = Look.Style(14).CalcHeight(new GUIContent(text), 400);
      float width = Mathf.Min(400, Look.Style(14).CalcSize(new GUIContent(text)).x);
      Look.Fill(new Rect(6, y - 2, width + 12, height + 3), Look.Alpha(Look.Background, .72f));
      Look.Text(new Rect(12, y, 400, height), text, 14, c, TextAnchor.UpperLeft, false, true);
      return y + height + 3;
    }

    // ---------- building bar ----------

    static readonly List<BuildingType> Buildable = FindBuildable();

    static List<BuildingType> FindBuildable()
    {
      var list = new List<BuildingType>();
      foreach (var key in GameData.BuildOrder) if (Sim.World.Available(GameData.Buildings[key])) list.Add(GameData.Buildings[key]);
      return list;
    }

    void DrawBuildBar()
    {
      if (Kingdom.Lost) return;
      // temples of other faiths are left out, and all of them until the Keep can take a faith
      var shown = Buildable.FindAll(t => t.Faith == null || t.Faith == Kingdom.Faith);
      // buttons shrink when there are many, so the bar never covers the small map
      const float left = MiniWidth + 24;
      float cell = Mathf.Min(84, (Look.Width - left - 12 - 150) / shown.Count), width = shown.Count * cell + 150;
      var bar = Panel(new Rect(Mathf.Max(left, (Look.Width - width) / 2), Look.Height - BottomHeight, width, BottomHeight));
      float x = bar.x + 8;
      foreach (var t in shown)
      {
        var r = new Rect(x, bar.y + 8, cell - 8, BottomHeight - 16);
        int cost = World.CostOf(Kingdom, t.Key);
        bool locked = Kingdom.KeepTier < t.KeepTier, poor = Kingdom.Gold < cost;
        if (Look.Button(r, "", placing == t.Key, !locked)) { string pick = placing == t.Key ? null : t.Key; CancelTool(); placing = pick; }
        Look.Picture(new Rect(r.x + 6, r.y + 4, r.width - 12, 48), Art.Texture(Art.BuildingName(t.Key, 1, Kingdom.Faith)), locked ? .35f : 1);
        Look.Text(new Rect(r.x, r.yMax - 22, r.width, 20), locked ? "Keep " + t.KeepTier : cost + "g", 14, locked ? Look.Dim : poor ? Look.Red : Look.Gold, TextAnchor.MiddleCenter, true);
        if (r.Contains(pointer)) tip = t.Name + "\n" + t.Description + (locked ? "\nNeeds the Crown Keep at tier " + t.KeepTier + "." : "");
        x += cell;
      }
      var b = new Rect(x + 4, bar.y + 8, 126, BottomHeight - 16);
      if (Look.Button(new Rect(b.x, b.y, b.width, 40), "Bounty (B)", bountyTool)) ToggleBounty();
      for (int i = 0; i < Rewards.Length; i++)
        if (Look.Button(new Rect(b.x + i * 32, b.y + 46, 30, 30), Rewards[i].ToString(), reward == Rewards[i], true, 12)) reward = Rewards[i];
      if (b.Contains(pointer)) tip = "Bounty\nPick a reward, then click a monster or lair to have it killed, or any land to have it scouted. Heroes decide for themselves if it is worth it.";
    }

    void DrawTips()
    {
      string text = tip;
      if (text == null && placing != null) text = GameData.Buildings[placing].Name + "\nClick to build. Hold Shift to build more. Right click or Esc cancels.";
      if (text == null && bountyTool) text = "Bounty of " + reward + " gold\nClick a monster, a lair or any land. Hold Shift to post more. Right click or Esc cancels.";
      if (text == null && casting != null) text = casting.Name + "\n" + casting.Description + " Right click or Esc cancels.";
      if (text == null) return;
      const float width = 460;
      int split = text.IndexOf('\n');
      string title = text.Substring(0, split), body = text.Substring(split + 1);
      float height = Look.Style(15).CalcHeight(new GUIContent(body), width - 24) + 42;
      var r = new Rect((Look.Width - width) / 2, Look.Height - BottomHeight - height - 10, width, height);
      Look.Panel(r);
      Look.Text(new Rect(r.x + 12, r.y + 8, width - 24, 24), title, 17, Look.Gold, TextAnchor.UpperLeft, true);
      Look.Text(new Rect(r.x + 12, r.y + 32, width - 24, height - 34), body, 15, Look.Ink);
    }

    // ---------- small map ----------

    void DrawMiniMap()
    {
      var r = Panel(new Rect(12, Look.Height - MiniHeight - 12, MiniWidth, MiniHeight));
      var e = Event.current;
      if (GUI.enabled && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag && !pressed) && e.button == 0 && r.Contains(pointer))
      {
        Map.LookAt((pointer.x - r.x) / r.width * Sim.Map.Width, (pointer.y - r.y) / r.height * Sim.Map.Height);
        e.Use();
      }
      if (e.type != EventType.Repaint) return;
      GUI.DrawTexture(r, Map.GroundTexture);
      GUI.DrawTexture(r, Map.FogTexture);
      foreach (var b in World.Buildings) if (Map.Visible(b)) Dot(b.X, b.Y, b.Type.Key == "keep" ? 7 : 3, Several ? MapView.ColorOf(b.Kingdom) : b.HurtAt > World.Time - 3 ? Look.Red : Look.Ink);
      foreach (var p in World.Places) if (Map.Visible(p)) Dot(p.X, p.Y, 4, PlaceColor(p));
      foreach (var l in World.Lairs) if (!l.Type.Town && Map.Visible(l)) Dot(l.X, l.Y, l.Type.Outbuilding ? 3 : 6, Look.Red);
      foreach (var m in World.Monsters) if (Map.Visible(m)) Dot(m.X, m.Y, 2, new Color(1, .5f, .4f));
      foreach (var p in World.Pets) if (Map.Visible(p)) Dot(p.X, p.Y, 2, Side(p));
      foreach (var h in World.Heroes) if (Map.Visible(h)) Dot(h.X, h.Y, 3, Side(h));
      foreach (var b in World.Bounties) if (b.Kingdom == Kingdom) Dot(b.AtX, b.AtY, 4, Look.Gold);
      Vector2 view = Map.ViewSize, middle = Map.Center;
      float x0 = X(middle.x - view.x / 2), x1 = X(middle.x + view.x / 2), y0 = Y(middle.y - view.y / 2), y1 = Y(middle.y + view.y / 2);
      Look.Fill(new Rect(x0, y0, x1 - x0, 1), Color.white); Look.Fill(new Rect(x0, y1, x1 - x0, 1), Color.white);
      Look.Fill(new Rect(x0, y0, 1, y1 - y0), Color.white); Look.Fill(new Rect(x1, y0, 1, y1 - y0), Color.white);

      Color Side(Unit u) => Several ? MapView.ColorOf(u.Kingdom) : new Color(.5f, .85f, 1);
      float X(float mapX) => r.x + Mathf.Clamp01(mapX / Sim.Map.Width) * r.width;
      float Y(float mapY) => r.y + Mathf.Clamp01(mapY / Sim.Map.Height) * r.height;
      void Dot(float mapX, float mapY, float size, Color c) => Look.Fill(new Rect(X(mapX) - size / 2, Y(mapY) - size / 2, size, size), c);
    }

    static Color PlaceColor(Place p) => p.Held ? HeldPlace : p.Type.Key == "hamlet" ? FreePlace : p.Used ? UsedPlace : NewPlace;
    static readonly Color HeldPlace = Look.Hex("#e07050"), FreePlace = Look.Hex("#e8d090"), UsedPlace = Look.Hex("#6a7a76"), NewPlace = Look.Hex("#8fe0d0");

    // ---------- god powers ----------

    /// <summary>Every power the kingdom's temples can cast, above the small map.</summary>
    void DrawPowers()
    {
      const float row = 30;
      var open = Powers.FindAll(p => World.TempleFor(Kingdom, p) != null);
      if (open.Count == 0) return;
      float height = open.Count * row + 34;
      var r = Panel(new Rect(12, Look.Height - MiniHeight - 24 - height, MiniWidth, height));
      Look.Text(new Rect(r.x + 10, r.y + 4, r.width, 22), "God powers", 15, Look.Gold, TextAnchor.MiddleLeft, true);
      for (int i = 0; i < open.Count; i++) PowerButton(new Rect(r.x + 8, r.y + 28 + i * row, r.width - 16, row - 4), open[i]);
    }

    static readonly List<PowerType> Powers = new List<PowerType>(GameData.Powers.Values);

    void PowerButton(Rect r, PowerType power)
    {
      var temple = World.TempleFor(Kingdom, power);
      float wait = temple == null ? 0 : temple.PowerReadyAt[power.Level] - World.Time;
      bool ready = temple != null && World.PowerProblem(temple, power) == null;
      if (Look.Button(r, "", casting == power, ready)) { var pick = casting == power ? null : power; CancelTool(); casting = pick; }
      if (wait > 0) Look.Fill(new Rect(r.x + 2, r.yMax - 4, (r.width - 4) * (1 - wait / power.Every), 2), Look.Gold);
      Look.Fill(new Rect(r.x + 6, r.y + r.height / 2 - 4, 8, 8), Look.Hex(power.Color));
      Look.Text(new Rect(r.x + 20, r.y, r.width - 80, r.height), power.Name, 14, ready ? Look.Ink : Look.Dim, TextAnchor.MiddleLeft, true);
      Look.Text(new Rect(r.x + r.width - 72, r.y, 66, r.height), temple == null ? "Level " + power.Level : wait > 0 ? Mathf.CeilToInt(wait) + "s" : power.Cost + "g", 14, temple == null || wait > 0 ? Look.Dim : ready ? Look.Gold : Look.Red, TextAnchor.MiddleRight, true);
      if (r.Contains(pointer)) tip = power.Name + "\n" + power.Description + " Costs " + power.Cost + " gold, ready again after " + power.Every + " seconds.";
    }

    // ---------- the selected thing ----------

    float line;
    Rect side;

    void DrawSelection()
    {
      var e = World.Find(selected);
      if (e == null || !Map.Visible(e)) return;
      if (rosterOpen) { DrawRoster(); return; }
      // as tall as what was written in it last time
      side = Panel(new Rect(Look.Width - SideWidth - 12, TopHeight + 12, SideWidth, Mathf.Max(80, line - side.y + 10)));
      line = side.y + 12;
      Title(e.Name);
      if (e.Kingdom != null && e.Kingdom != Kingdom) Write((World.Friendly(e.Kingdom, Kingdom) ? "Serves your ally " : "Serves your rival ") + e.Kingdom.Name + ".");
      switch (e)
      {
        case Building b: BuildingDetails(b); break;
        case Hero h: HeroDetails(h); break;
        case Monster m: MonsterDetails(m); break;
        case Lair l: LairDetails(l); break;
        case Place p: PlaceDetails(p); break;
        case Pet pet:
          Write("Fights beside " + pet.Owner.Name + " and falls when they do.");
          Health(pet);
          Pair("Attack", Mathf.RoundToInt(pet.Attack).ToString());
          if (Action("Show its owner")) { selected = pet.Owner.Id; Map.LookAt(pet.Owner.X, pet.Owner.Y); }
          break;
        case Townsman t:
          Write(t.Role == TownRole.Villager ? VillagerDoing(t) : t.Role == TownRole.Peasant ? "Peasant. Builds, repairs and upgrades." : t.Role == TownRole.Guard ? t.Post != null ? "Watchtower guard." : "Town guard." : "Tax collector. Carrying " + t.Carrying + " of " + t.Kingdom.CollectorLimit + " gold before heading home.");
          Health(t);
          break;
      }
    }

    static string VillagerDoing(Townsman t) =>
      "Villager with " + t.Carrying + " gold from home. " + (t.ScaredFor > 0 ? "Running from monsters!" : t.Stops > 0 || t.Job == null ? "Strolling around town." : "Bringing it to the " + t.Job.Name + ", where a tax collector will pick it up.");

    void Title(string text) => line = Look.Paragraph(side.x + 14, line, SideWidth - 28, text, 21, Look.Gold, true);
    void Write(string text, bool dim = false) => line = Look.Paragraph(side.x + 14, line, SideWidth - 28, text, 15, dim ? Look.Dim : Look.Ink) + 2;

    void Pair(string name, string value)
    {
      Look.Text(new Rect(side.x + 14, line, SideWidth - 28, 22), name, 15, Look.Dim, TextAnchor.MiddleLeft);
      Look.Text(new Rect(side.x + 14, line, SideWidth - 28, 22), value, 15, Look.Ink, TextAnchor.MiddleRight);
      line += 22;
    }

    void Meter(string text, float share, Color c)
    {
      var r = new Rect(side.x + 14, line + 2, SideWidth - 28, 18);
      Look.Bar(r, share, c);
      Look.Text(r, text, 13, Color.white, TextAnchor.MiddleCenter, true, true);
      line += 25;
    }

    void Health(Entity e) => Meter(Mathf.CeilToInt(e.Hp) + " / " + Mathf.CeilToInt(e.MaxHp), e.HpShare, e is Monster || e is Lair ? Look.Red : HealthGreen);
    static readonly Color HealthGreen = Look.Hex("#5a9440");

    bool Action(string text, bool enabled = true)
    {
      line += 4;
      bool clicked = Look.Button(new Rect(side.x + 14, line, SideWidth - 28, 38), text, false, enabled, 15);
      line += 44;
      return clicked;
    }

    void BuildingDetails(Building b)
    {
      Health(b);
      if (b.Ruin) { Write("In ruins. Peasants will rebuild it."); return; }
      if (!b.Done) { Meter("Building " + Mathf.FloorToInt(b.Progress * 100) + "%", b.Progress, Look.Gold); Write(b.Type.Description, true); if (World.RivalTarget(Kingdom, b)) BountyAction(b); return; }
      if (b.Order != null) Meter((b.Order.Kind == WorkKind.Archers ? "Posting archers " : b.Order.Kind == WorkKind.Temple ? "Raising the temple " : "Upgrading ") + Mathf.FloorToInt(b.Order.Progress * 100) + "%", b.Order.Progress, Look.Gold);
      Write(b.Type.Description, true);
      if (b.Kingdom != Kingdom)
      {
        if (b == b.Kingdom.Keep) Pair("Tier", b.Kingdom.KeepTier + " of 3");
        if (b.Armed) Write("Archers are on watch.");
        if (World.RivalTarget(Kingdom, b)) BountyAction(b);
        return;
      }
      if (b == Kingdom.Keep) { KeepDetails(b); return; }
      if (b.Type.Decoration) return;
      Pair("Waiting for the collector", Mathf.FloorToInt(b.Coffer) + " gold");
      if (Sim.World.IsTemple(b)) TempleDetails(b);
      if (b.Type.Hero != null) GuildDetails(b);
      if (b.Type.Shop) { ShopDetails(b); return; }
      if (b.Type.Key == "guildhall") PartyRows();
      if (b.Type.Key == "tavern") Pair("Drinking right now", World.Heroes.FindAll(h => h.Tavern == b).Count.ToString());
      if (b.Type.Key == "tower" && !b.Armed && Action("Post archers (" + Sim.World.ArchersCost + "g)", b.Order == null && Kingdom.Gold >= Sim.World.ArchersCost)) Send(CommandKind.PostArchers, target: b.Id);
      if (b.Armed) Write("Archers are on watch.");
      DemolishAction(b);
    }

    /// <summary>Asks for a second click, because there is no way back.</summary>
    void DemolishAction(Building b)
    {
      bool sure = demolishing == b.Id && Time.unscaledTime < demolishUntil;
      if (!Action(sure ? "Click again to demolish it" : "Demolish (no refund)")) return;
      if (sure) { Send(CommandKind.Demolish, target: b.Id); selected = demolishing = 0; return; }
      demolishing = b.Id;
      demolishUntil = Time.unscaledTime + 4;
    }
    int demolishing;
    float demolishUntil;

    void TempleDetails(Building b)
    {
      int next = b.TempleLevel + 1;
      Pair("Temple level", b.TempleLevel + " of 3");
      if (next <= 3)
      {
        int cost = Sim.World.TempleUpgradeCost(next);
        if (Action(Kingdom.KeepTier < next ? "Level " + next + " needs the Keep at tier " + next : "Raise to level " + next + " (" + cost + "g)", b.Order == null && Kingdom.KeepTier >= next && Kingdom.Gold >= cost))
          Send(CommandKind.UpgradeTemple, target: b.Id);
      }
      foreach (var p in Powers)
      {
        if (p.Temple != b.Type.Key) continue;
        PowerButton(new Rect(side.x + 14, line, SideWidth - 28, 26), p);
        line += 30;
      }
      line += 4;
    }

    /// <summary>One line for each thing learned. Pointing at one explains it.</summary>
    void SkillRows(Unit u)
    {
      foreach (var s in u.Skills)
      {
        var r = new Rect(side.x + 14, line, SideWidth - 28, 20);
        bool over = r.Contains(pointer);
        if (over) { Look.Fill(r, Look.Wood2); tip = s.Skill.Name + "\n" + s.Skill.Description; }
        Look.Fill(new Rect(r.x, r.y + 7, 6, 6), s.Skill.Color != null ? Look.Hex(s.Skill.Color) : Look.Dim);
        Look.Text(new Rect(r.x + 12, r.y, r.width - 74, r.height), s.Skill.Name, 14, Look.Ink, TextAnchor.MiddleLeft);
        Look.Text(r, s.Skill.Passive != null ? "always on" : s.Cooldown > 1 ? Mathf.CeilToInt(s.Cooldown) + "s" : "ready", 13, Look.Dim, TextAnchor.MiddleRight);
        line += 21;
      }
      line += 3;
    }

    void ShopDetails(Building b)
    {
      string shop = b.Type.Key;
      int tier = Kingdom.ShopTiers[shop], next = tier + 1;
      Pair("Tier", tier + " of 3");
      if (next <= 3)
      {
        bool busy = World.Buildings.Exists(o => o.Kingdom == Kingdom && o.Type == b.Type && o.Order != null);
        int cost = Sim.World.ShopUpgradeCost(next);
        if (Action(Kingdom.KeepTier < next ? "Tier " + next + " needs the Keep at tier " + next : "Upgrade to tier " + next + " (" + cost + "g)", !busy && Kingdom.KeepTier >= next && Kingdom.Gold >= cost))
          Send(CommandKind.UpgradeShop, target: b.Id);
      }
      var stock = new List<ItemType>();
      foreach (var i in GameData.Items.Values) if (i.Shop == shop) stock.Add(i);
      DrawStock(stock, tier);
      DemolishAction(b);
    }

    /// <summary>What the shop can sell. Heroes buy only what has been researched.</summary>
    void DrawStock(List<ItemType> stock, int tier)
    {
      const float demolish = 58, width = SideWidth - 36, icon = 38, beside = icon + 8;
      float DescriptionHeight(ItemType i) => Mathf.Max(icon + 4, Look.Style(12).CalcHeight(new GUIContent(i.Description), width - beside));
      float y = 0, inside = 0;
      foreach (var i in stock) inside += 30 + DescriptionHeight(i);
      float room = Look.Height - BottomHeight - 8 - demolish - line, height = Mathf.Min(room, inside);
      var underway = Kingdom.Researching.Find(r => r.Item.Shop == stock[0].Shop);
      stockScroll = GUI.BeginScrollView(new Rect(side.x + 10, line, SideWidth - 14, height), stockScroll, new Rect(0, 0, SideWidth - 32, inside));
      foreach (var i in stock)
      {
        bool open = i.Tier <= tier, known = Kingdom.Researched.Contains(i.Key);
        Look.Text(new Rect(4, y, width - 118, 24), i.Name, 14, open ? Look.Ink : Look.Dim, TextAnchor.MiddleLeft, true);
        float description = DescriptionHeight(i);
        Look.Picture(new Rect(4, y + 26, icon, icon), Art.Texture(Art.ItemName(i)), open ? 1 : .45f);
        Look.Text(new Rect(4 + beside, y + 26, width - beside, description), i.Description, 12, Look.Dim);
        var right = new Rect(width - 114, y + 1, 114, 23);
        y += 30 + description;
        if (known) Look.Text(right, "On sale, " + i.Price + "g", 13, Look.Gold, TextAnchor.MiddleRight);
        else if (underway != null && underway.Item == i)
        {
          float share = 1 - underway.Left / Sim.World.ResearchTime(i);
          Look.Bar(right, share, Look.Gold);
          Look.Text(right, "Research " + Mathf.FloorToInt(share * 100) + "%", 13, Color.white, TextAnchor.MiddleCenter, true, true);
        }
        else if (!open) Look.Text(right, "Tier " + i.Tier, 13, Look.Dim, TextAnchor.MiddleRight);
        else if (Look.Button(right, "Research " + i.ResearchCost + "g", false, underway == null && Kingdom.Gold >= i.ResearchCost, 13)) Send(CommandKind.Research, i.Key);
      }
      GUI.EndScrollView();
      line += height;
    }

    void KeepDetails(Building keep)
    {
      if (Action("Heroes (" + World.Heroes.FindAll(h => h.Kingdom == Kingdom).Count + ")")) rosterOpen = true;
      Pair("Tier", Kingdom.KeepTier + " of 3");
      Pair("Tax gathered so far", Kingdom.Banked + " gold");
      if (Kingdom.KeepTier < 3)
      {
        int cost = Sim.World.KeepUpgradeCost(Kingdom.KeepTier + 1);
        if (Action("Upgrade to tier " + (Kingdom.KeepTier + 1) + " (" + cost + "g)", keep.Order == null && Kingdom.Gold >= cost)) Send(CommandKind.UpgradeKeep);
      }
      Pair("Collectors turn back at", Kingdom.CollectorLimit + " gold");
      line += 2;
      if (Look.Button(new Rect(side.x + 14, line, 130, 30), "Less")) Send(CommandKind.SetCollectorLimit, amount: Kingdom.CollectorLimit - 50);
      if (Look.Button(new Rect(side.x + SideWidth - 144, line, 130, 30), "More")) Send(CommandKind.SetCollectorLimit, amount: Kingdom.CollectorLimit + 50);
      line += 42;
      if (Kingdom.Faith != null) { Write("Faith: " + GameData.Faiths[Kingdom.Faith].Name); return; }
      if (Kingdom.KeepTier < 2) { Write("At tier 2 the realm can choose a faith, which opens its temples.", true); return; }
      Write("Choose a faith. This can't be changed later.");
      foreach (var f in GameData.Faiths.Values)
      {
        if (Action(f.Name)) Send(CommandKind.ChooseFaith, f.Key);
        Write(f.Description, true);
      }
    }

    void GuildDetails(Building b)
    {
      var type = GameData.Heroes[b.Type.Hero];
      int count = World.HeroesOf(b);
      Pair("Heroes", count + " of " + Sim.World.HeroesPerGuild);
      if (Action("Hire a " + type.Name + " (" + type.Cost + "g)", count < Sim.World.HeroesPerGuild && Kingdom.Gold >= type.Cost)) Send(CommandKind.Recruit, target: b.Id);
      // below the button, so the button stays put for the next click
      if (b.Training > 0) Meter("Training" + (b.Training > 1 ? " (" + b.Training + " waiting)" : ""), 1 - b.TrainingLeft / Sim.World.TrainingTime, Look.Gold);
      foreach (var h in World.Heroes)
      {
        if (h.Home != b) continue;
        if (Look.Button(new Rect(side.x + 14, line, SideWidth - 28, 26), h.Name + ", level " + h.Level, false, true, 14)) selected = h.Id;
        line += 30;
      }
    }

    /// <summary>Every party of the realm, with its members and their health. Click a member to see them.</summary>
    void PartyRows()
    {
      if (Kingdom.Parties.Count == 0) { Write("No parties yet. Heroes who get along band together near town."); return; }
      foreach (var p in Kingdom.Parties)
      {
        line += 6;
        Look.Text(new Rect(side.x + 14, line, SideWidth - 28, 22), p.Title, 15, Look.Gold, TextAnchor.MiddleLeft, true);
        Look.Text(new Rect(side.x + 14, line, SideWidth - 28, 22), PartyDoing(p), 13, Look.Dim, TextAnchor.MiddleRight);
        line += 23;
        foreach (var h in p.Members)
        {
          var r = new Rect(side.x + 14, line, SideWidth - 28, 22);
          if (Look.Button(r, "")) { selected = h.Id; Map.LookAt(h.X, h.Y); }
          Look.Bar(r, h.HpShare, HealthGreen);
          if (r.Contains(pointer)) tip = h.Name + ", level " + h.Level + " " + h.Title + (h == p.Leader ? ". Leads the party." : "") + "\n" + Doing(h);
          Look.Text(new Rect(r.x + 6, r.y, r.width - 12, r.height), h.Name + (h == p.Leader ? " (leader)" : ""), 13, Color.white, TextAnchor.MiddleLeft, true, true);
          Look.Text(new Rect(r.x + 6, r.y, r.width - 12, r.height), "Lv " + h.Level, 13, Color.white, TextAnchor.MiddleRight, true, true);
          line += 25;
        }
      }
    }

    static string PartyDoing(Party p) => p.State == PartyState.Gathering ? "Gathering here" : p.State == PartyState.Out ? "Out in the wilds" : "In town";

    /// <summary>The heroes this one feels strongest about, in words.</summary>
    void BondRows(Hero h)
    {
      var met = World.Heroes.FindAll(o => o != h && !o.Dead && Sim.World.BondOf(h, o) is float v && Mathf.Abs(v) >= 30);
      met.Sort((a, b) => Sim.World.BondOf(h, b).Value.CompareTo(Sim.World.BondOf(h, a).Value));
      if (met.Count > 4) met.RemoveRange(2, met.Count - 4); // two best friends, two worst enemies
      foreach (var o in met) Pair(o.Name, Sim.World.BondWord(Sim.World.BondOf(h, o).Value));
    }

    void HeroDetails(Hero h)
    {
      Write("Level " + h.Level + " " + h.Title); // personalities stay hidden: players work them out
      Health(h);
      Meter("XP " + Mathf.FloorToInt(h.Xp) + " / " + Mathf.RoundToInt(Sim.World.XpNeeded(h)), h.Xp / Sim.World.XpNeeded(h), Look.Hex("#6b7fc0"));
      if (World.Friendly(h.Kingdom, Kingdom)) Write(Doing(h));
      Pair("Gold", Mathf.FloorToInt(h.Gold).ToString());
      Pair("Kills / Attack", h.Kills + " / " + Mathf.RoundToInt(Sim.World.AttackOf(h)));
      Pair("Strength / Dexterity", Stats("str", "dex"));
      Pair("Constitution / Intelligence", Stats("con", "int"));
      Pair("Wisdom / Charisma", Stats("wis", "cha"));
      var gear = new List<ItemType>();
      foreach (var i in new[] { h.Weapon, h.Armor, h.Shield }) if (i != null) gear.Add(i);
      gear.AddRange(h.Rings);
      if (gear.Count == 0) Write("Wears: only what they came in"); else ItemRow("Wears", gear, i => 1);
      var pack = new List<ItemType>();
      foreach (var i in GameData.Items.Values) if (h.Pack.TryGetValue(i.Key, out int n) && n > 0) pack.Add(i);
      if (pack.Count > 0) ItemRow("Carries", pack, i => h.Pack[i.Key]);
      if (World.Hostile(Kingdom, h)) { SignatureRow(h); SkillRows(h); BountyAction(h); return; }
      if (h.Party != null) Write("Party: " + h.Party.Title + ", " + (h.Party.Leader == h ? "as its leader" : "led by " + h.Party.Leader.Name) + " (" + h.Party.Members.Count + " of " + Sim.World.PartySize + ")");
      BondRows(h);
      SignatureRow(h);
      SkillRows(h);
      if (Action("Show on the map")) Map.LookAt(h.X, h.Y);
      if (fromRoster && Action("Back to all heroes")) { selected = Kingdom.Keep.Id; fromRoster = false; rosterOpen = true; }

      string Stats(string a, string b) => Sim.World.StatOf(h, a) + " / " + Sim.World.StatOf(h, b);
    }

    /// <summary>Pictures of items in a row, or more rows if they do not fit. Pointing at one tells what it is.</summary>
    void ItemRow(string label, List<ItemType> items, System.Func<ItemType, int> countOf)
    {
      const float size = 34, step = size + 4, from = 64;
      Look.Text(new Rect(side.x + 14, line, from, size), label, 15, Look.Dim, TextAnchor.MiddleLeft);
      float x = from;
      foreach (var i in items)
      {
        if (x + size > SideWidth - 28) { x = from; line += step; }
        var r = new Rect(side.x + 14 + x, line, size, size);
        bool over = r.Contains(pointer);
        if (over) tip = i.Name + "\n" + i.Description;
        Look.Fill(r, over ? Look.Line : Look.Wood2);
        Look.Picture(new Rect(r.x + 1, r.y + 1, size - 2, size - 2), Art.Texture(Art.ItemName(i)));
        if (countOf(i) > 1) Look.Text(new Rect(r.x, r.y, size - 2, size), "x" + countOf(i), 12, Color.white, TextAnchor.LowerRight, true, true);
        x += step;
      }
      line += step + 2;
    }

    /// <summary>What only this class can do, and how it stands right now.</summary>
    void SignatureRow(Hero h)
    {
      string now = "";
      switch (h.Class.Key)
      {
        case "sword": if (h.Momentum > 0) now = "x" + h.Momentum; break;
        case "tide": now = World.HighTide(h) ? "high tide" : "low tide"; break;
        case "grove": case "grave": now = World.Pets.FindAll(p => p.Owner == h).Count + " of " + Sim.World.PetLimit(h); break;
      }
      var r = new Rect(side.x + 14, line, SideWidth - 28, 22);
      if (r.Contains(pointer)) { Look.Fill(r, Look.Wood2); tip = h.Class.Signature + "\n" + h.Class.SignatureText; }
      Look.Text(r, h.Class.Signature, 14, Look.Gold, TextAnchor.MiddleLeft, true);
      Look.Text(r, now, 13, Look.Gold, TextAnchor.MiddleRight);
      line += 23;
    }

    static string Doing(Hero h)
    {
      if (h.Tavern != null) return "Drinking at the Tavern.";
      if (h.Inside) return "Resting at the guild.";
      if (h.FearFor > 0) return "Running for their life.";
      if (h.Brawling != null) return (h.BrawlToDeath ? "Fighting to the death with " : "Brawling with ") + h.Brawling.Name + ".";
      if (h.Retreating) return "Hurt and heading home.";
      if (h.Foe != null) return "Fighting " + An(h.Foe) + ".";
      if (h.Bounty != null) return h.Bounty.Target != null ? "After the bounty on " + An(h.Bounty.Target) + "." : "Scouting for a bounty.";
      if (h.Following != null) return "Following " + h.Following.Name + ".";
      if (h.Party != null && h.Party.State == PartyState.Gathering) return "Meeting " + h.Party.Name + " at the Guild Hall.";
      if (h.Party != null && h.Party.State == PartyState.Out) return (h.Party.Leader == h ? "Leading " : "Out with ") + h.Party.Name + ".";
      if (h.Goal == null) return "Taking a break.";
      switch (h.Goal.Kind)
      {
        case GoalKind.Explore: return h.Goal.About != null ? "Hunting " + An(h.Goal.About) + "." : "Exploring the wilds.";
        case GoalKind.Defend: return "Rushing to defend the town.";
        case GoalKind.Lair: return "Heading for a lair.";
        case GoalKind.Place: return "Heading for " + An(h.Goal.About) + ".";
        case GoalKind.Shop: return "Off to buy " + Sim.World.WithArticle(h.Goal.Item) + ".";
        case GoalKind.Tavern: return "Heading to the Tavern.";
        case GoalKind.Rob: return "Up to no good.";
        case GoalKind.Watch: return "Keeping watch at the edge of town.";
        default: return "Wandering near town.";
      }
    }

    static string An(Entity e) => Sim.World.AOrAn(e.Name);

    void MonsterDetails(Monster m)
    {
      Write("Level " + m.Level + ". " + Doing(m));
      Health(m);
      Pair("Danger", m.Threat.ToString("0.0"));
      SkillRows(m);
      BountyAction(m);
    }

    string Doing(Monster m)
    {
      if (m.Warband != null && m.Raiding) return m.Warband.Leader == m ? Several ? "Leading a warband to a town!" : "Leading a warband to your town!" : "Marching in a warband!";
      if (m.Warband != null) return m.Warband.Leader == m ? "Gathering an army." : "Joining the War Leader's army.";
      if (m.LeavesAt > 0) return "Leaderless: weakened, and about to slip away.";
      if (m.Raiding) return Several ? "Raiding a town!" : "Raiding your town!";
      if (m.Hunting != null) return Several ? "Coming for the houses!" : "Coming for your houses!";
      if (m.Tour != null) return "Going from village to village to gather an army.";
      if (m.Scouts != null) return "Scouting around its village.";
      if (m.Shape != null) return "Wearing the shape of " + m.Shape.Name + ".";
      if (m.Trailing != null) return "Following the scent of " + m.Trailing.Name + ".";
      if (m.Band?.Place != null) return "Keeping to the " + m.Band.Place.Name + ".";
      return m.Home == null ? "Wandering the wilds." : "Keeping near its lair.";
    }

    void LairDetails(Lair l)
    {
      Health(l);
      if (l.Type.Outbuilding) { OutbuildingDetails(l); return; }
      if (l.Size > 0) Write("Heart of a " + GameData.Villages[l.Size - 1].Name + ", size " + l.Size + " of " + GameData.Villages.Length + ". It grows over time and raises huts, watchtowers and war totems. Destroy it and the rest is abandoned.", true);
      int home = 0;
      foreach (var m in World.Monsters) if (m.Home == l && !m.Raiding) home++;
      Pair("Monsters living here", home.ToString());
      if (l.Type.Key == "hgrave") { GraveyardDetails(l); return; }
      if (l.Type.Invulnerable) { Write("It cannot be destroyed. Rats and worse climb out as the town grows.", true); return; }
      Write(World.Rivalry ? "It troubles every town near it. Heroes earn gold and experience here." : "Destroy every lair to win.", true);
      BountyAction(l);
    }

    /// <summary>Who lies here, the latest first.</summary>
    void GraveyardDetails(Lair l)
    {
      Write("It cannot be destroyed. The dead march on the town every few minutes, and the more heroes rest here, the more undead it keeps.", true);
      Pair("Graves", l.Buried.Count + " of " + Sim.World.GravesPerYard);
      const float row = 44;
      float room = Look.Height - BottomHeight - 16 - line, height = Mathf.Min(room, l.Buried.Count * row);
      graveScroll = GUI.BeginScrollView(new Rect(side.x + 10, line, SideWidth - 14, height), graveScroll, new Rect(0, 0, SideWidth - 32, l.Buried.Count * row));
      for (int i = 0; i < l.Buried.Count; i++)
      {
        var g = l.Buried[l.Buried.Count - 1 - i];
        Look.Text(new Rect(4, i * row, SideWidth - 36, 20), g.Name + ", level " + g.Level + " " + g.Title, 13, Look.Ink, TextAnchor.MiddleLeft, true);
        Look.Text(new Rect(4, i * row + 19, SideWidth - 36, 18), "Day " + g.Day + ". " + g.Cause, 12, Look.Dim, TextAnchor.MiddleLeft);
      }
      GUI.EndScrollView();
      line += height + 4;
    }

    void OutbuildingDetails(Lair l)
    {
      Write(l.Type.Key == "ghut" ? "Houses more goblins and sends one out every so often." : l.Type.Key == "gtower" ? "Shoots arrows at heroes who come close." : "Heals nearby goblins and makes them fight harder.");
      Write("Part of a goblin village. It is rebuilt for as long as the " + l.Parent.Name + " stands, and does not have to be destroyed to win.", true);
      BountyAction(l);
    }

    void PlaceDetails(Place p)
    {
      Write(p.Type.Description, true);
      bool guarded = p.Woken && World.Monsters.Exists(m => m.Band?.Place == p);
      if (p.Type.Key == "hamlet") Write(p.Held ? "Held by monsters. The heroes who free it split " + Sim.World.HamletPay + " gold." : "Free. The villagers are going about their work.");
      else if (p.Type.Key == "shrine") Write(p.ReadyAt > World.Time ? "Recharging, ready in " + Mathf.CeilToInt(p.ReadyAt - World.Time) + " seconds." : "Ready to bless a hero.");
      else Write(p.Used ? "Already searched." : guarded ? "Its guardians are awake." : "Not yet searched.");
      if (p.TimesFreed > 0) Pair("Freed", p.TimesFreed == 1 ? "once" : p.TimesFreed + " times");
      Write("Heroes visit places on their own. A scouting bounty brings them closer.", true);
    }

    void BountyAction(Entity target)
    {
      if (Kingdom.Lost) return;
      var bounty = World.Bounties.Find(b => b.Target == target && b.Kingdom == Kingdom && !b.Done);
      if (bounty != null)
      {
        Pair("Bounty", bounty.Reward + " gold");
        if (Action("Cancel the bounty")) Send(CommandKind.CancelBounty, target: bounty.Id);
      }
      if (Action((bounty == null ? "Post a bounty (" : "Raise the bounty (") + reward + "g)", Kingdom.Gold >= reward)) Send(CommandKind.PostBounty, target: target.Id, amount: reward);
    }

    // ---------- list of heroes ----------

    void DrawRoster()
    {
      const float row = 44, top = 122;
      var heroes = World.Heroes.FindAll(h => h.Kingdom == Kingdom);
      heroes.Sort(CompareHeroes);
      float room = Look.Height - TopHeight - BottomHeight - 36, height = Mathf.Min(room, top + Mathf.Max(1, heroes.Count) * row + 10);
      side = Panel(new Rect(Look.Width - SideWidth - 12, TopHeight + 12, SideWidth, height));
      Look.Text(new Rect(side.x + 14, side.y + 10, 180, 30), "Heroes (" + heroes.Count + ")", 21, Look.Gold, TextAnchor.MiddleLeft, true);
      if (Look.Button(new Rect(side.x + SideWidth - 84, side.y + 10, 70, 30), "Back", false, true, 15)) { rosterOpen = false; return; }
      Look.Text(new Rect(side.x + 14, side.y + 52, 60, 30), "Sort by", 15, Look.Dim, TextAnchor.MiddleLeft);
      if (Look.Button(new Rect(side.x + 76, side.y + 52, 100, 30), "Level", !sortByClass, true, 15)) sortByClass = false;
      if (Look.Button(new Rect(side.x + 186, side.y + 52, 100, 30), "Class", sortByClass, true, 15)) sortByClass = true;
      if (heroes.Count == 0) { Look.Text(new Rect(side.x + 14, side.y + 96, SideWidth - 28, 50), "No heroes yet. Build a guild and hire some.", 15, Look.Dim); return; }
      var view = new Rect(side.x + 10, side.y + 94, SideWidth - 16, height - 102);
      rosterScroll = GUI.BeginScrollView(view, rosterScroll, new Rect(0, 0, SideWidth - 36, heroes.Count * row));
      for (int i = 0; i < heroes.Count; i++)
      {
        var h = heroes[i];
        var at = new Rect(2, i * row + 2, SideWidth - 38, row - 6);
        if (Look.Button(at, "")) { selected = h.Id; rosterOpen = false; fromRoster = true; Map.LookAt(h.X, h.Y); }
        Look.Picture(new Rect(at.x + 2, at.y + 2, 34, at.height - 4), Art.Texture(Art.HeroName(h, false)));
        Look.Text(new Rect(at.x + 42, at.y + 1, at.width - 90, 20), h.Name, 14, Look.Ink, TextAnchor.MiddleLeft, true);
        Look.Text(new Rect(at.x + 42, at.y + 18, at.width - 46, 18), h.Title, 13, Look.Dim, TextAnchor.MiddleLeft);
        Look.Text(new Rect(at.x + at.width - 70, at.y, 62, at.height), "Level " + h.Level, 14, Look.Gold, TextAnchor.MiddleRight, true);
      }
      GUI.EndScrollView();
    }

    /// <summary>By level: strongest first. By class: classes in A to Z order, strongest first within each.</summary>
    int CompareHeroes(Hero a, Hero b)
    {
      int order = sortByClass ? string.CompareOrdinal(a.Class.Name, b.Class.Name) : 0;
      if (order == 0) order = b.Level.CompareTo(a.Level);
      if (order == 0) order = string.CompareOrdinal(a.Class.Name, b.Class.Name);
      return order != 0 ? order : a.Id.CompareTo(b.Id);
    }
  }
}
