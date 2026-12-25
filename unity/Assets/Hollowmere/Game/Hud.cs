using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Everything on screen during a match apart from the map itself, and the mouse and keyboard controls.</summary>
  public sealed partial class Hud
  {
    const float DragStart = 6;

    readonly GameRoot game;
    readonly List<Rect> panels = new List<Rect>();
    readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
    /// <summary>What happened, the latest first.</summary>
    readonly List<string> log = new List<string>();
    int selected, reward = 100;
    /// <summary>The bounty whose page is open, or 0. Bounties are not things on the map, so they are not found among them.</summary>
    int bountyShown;
    string placing, toast = "", tip;
    /// <summary>The god power waiting for a click on the map.</summary>
    PowerType casting;
    /// <summary>The hero list opens from the Keep. A hero picked from it offers the way back.</summary>
    bool rosterOpen, fromRoster, sortByClass;
    /// <summary>The camera stays with the selected hero.</summary>
    bool following;
    bool bountyTool, dragging, pressed;
    float toastUntil;
    Vector2 pressedAt, lastDrag, pointer;

    public Hud(GameRoot game) { this.game = game; }

    MapView Map => game.Map;
    World World => game.Session.World;
    Kingdom Kingdom => Map.Kingdom;
    bool Several => World.Kingdoms.Count > 1;

    public void Reset()
    {
      selected = bountyShown = 0; placing = null; casting = null; bountyTool = rosterOpen = fromRoster = following = choosingFaith = faithOffered = dragging = pressed = false; toast = "";
      tierPage = heroTab = hallTab = partyTab = 0; listShown = "";
      log.Clear(); held.Clear(); panels.Clear();
    }

    public void ReleaseKeys() { held.Clear(); dragging = pressed = false; }

    public static string Clock(float seconds) => (int)(seconds / 60) + ":" + ((int)seconds % 60).ToString("00");

    public void Note(GameEvent e)
    {
      if (e.Kind == EventKind.Toast) { toast = e.Text; toastUntil = Time.unscaledTime + 4; return; }
      string entry = "Day " + World.Day + ": " + e.Text;
      if (log.Count > 0 && log[0] == entry) return; // two villages can say the same thing at once
      log.Insert(0, entry);
      if (log.Count > LogLength) log.RemoveAt(LogLength);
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
      if (x != 0 || y != 0) following = false;
      if (following && World.Find(selected) is Hero h) Map.LookAt(h.X, h.Y);
      if (x != 0 || y != 0) Map.Pan(x * Screen.height * .9f * dt, y * Screen.height * .9f * dt);
    }

    // ---------- one frame ----------

    /// <summary>Draws the interface. When it is not live (a menu is open on top) it ignores the mouse and keyboard.</summary>
    public void Draw(bool live)
    {
      if (game.Session == null) return;
      live &= !World.Over && game.Online?.Ended == null;
      if (!live) ReleaseKeys();
      Arrange();
      var e = Event.current;
      pointer = Look.Pointer;
      if (e.type == EventType.Layout) panels.Clear();
      tip = null;
      if (live) OfferFaith();
      GUI.enabled = live && !choosingFaith;
      if (live && Keys(e)) return;
      if (e.type == EventType.Repaint) DrawOverMap();
      DrawFrame();
      DrawTop();
      DrawSide();
      DrawBar();
      DrawZoom();
      if (Several) DrawPlayers();
      if (directors) DrawDirectors();
      DrawToast();
      DrawTips();
      if (choosingFaith) { GUI.enabled = live && Time.unscaledTime >= faithsOpenAt; DrawFaiths(); }
      GUI.enabled = true;
      if (live && !choosingFaith) Mouse(e);
    }

    /// <summary>Marks a part of the map as covered, so clicks on it do not go through.</summary>
    Rect Cover(Rect r)
    {
      if (Event.current.type == EventType.Layout) panels.Add(r);
      return r;
    }

    bool OverPanel(Vector2 at) => !stage.Contains(at) || panels.Exists(p => p.Contains(at));

    bool Keys(Event e)
    {
      if (e.type == EventType.KeyUp) { held.Remove(e.keyCode); return false; }
      if (e.type != EventType.KeyDown || e.keyCode == KeyCode.None || !held.Add(e.keyCode)) return false;
      switch (e.keyCode)
      {
        case KeyCode.Escape:
          if (choosingFaith) CloseFaiths();
          else if (placing != null || casting != null || bountyTool) CancelTool(); else game.OpenMenu();
          e.Use();
          return true;
        case KeyCode.Space: TogglePause(); break;
        case KeyCode.Alpha1: SetSpeed(1); break;
        case KeyCode.Alpha2: SetSpeed(2); break;
        case KeyCode.Alpha3: SetSpeed(3); break;
        case KeyCode.B: if (!choosingFaith) ToggleBounty(); break;
        case KeyCode.M: directors = !directors; break;
        case KeyCode.Equals: case KeyCode.Plus: case KeyCode.KeypadPlus: Zoom(1 / ZoomStep); break;
        case KeyCode.Minus: case KeyCode.KeypadMinus: Zoom(ZoomStep); break;
        case KeyCode.Home: following = false; Map.LookAt(Kingdom.Keep.X, Kingdom.Keep.Y); break;
      }
      return false;
    }

    /// <summary>A solo game waits until the faith card is closed, whatever key is pressed.</summary>
    bool TimeIsHeld => choosingFaith && game.Online == null;
    void SetSpeed(int speed) { if (game.ControlsTime && !TimeIsHeld) game.SetTime(false, speed); }
    void TogglePause() { if (game.ControlsTime && !TimeIsHeld) game.SetTime(!game.Paused, game.Speed); }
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
        if (!dragging && Vector2.Distance(pointer, pressedAt) > DragStart) following = false;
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

    const float ZoomStep = 1.25f;
    /// <summary>Zooms on the middle of the map, or on the hero the camera follows.</summary>
    void Zoom(float factor) => Map.ZoomBy(factor, stage.center * Look.Scale);

    void Select(Entity e) { selected = e?.Id ?? 0; bountyShown = 0; rosterOpen = fromRoster = following = false; }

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
      var banner = BannerAt(pointer);
      if (banner != null)
      {
        if (!bountyTool) { OpenBounty(banner); return; }
        Raise(banner, reward);
        if (!keepTool) bountyTool = false;
        return;
      }
      var found = Map.Find(at);
      if (!bountyTool) { Select(found); World.Recorder?.Looked(found); return; }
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

    static readonly Color PartyBlue = MapView.PartyBlue, LairPurple = Look.Hex("#c55ad9"), Hurt = Look.Hex("#e0553e"), HeroLevel = Look.Hex("#e8b94a"), MonsterLevel = Look.Hex("#ff9a7a"), Bubble = Look.Hex("#fffaf0"), BubbleInk = Look.Hex("#2a1f17"), TrainingBlue = Look.Hex("#9fd4ff"), ManaBlue = Look.Hex("#4f9be8");

    /// <summary>Green, then gold below half and red below a quarter.</summary>
    static Color HealthColor(float share) => share > .5f ? Look.Green : share > .25f ? Look.Gold : Hurt;

    void DrawOverMap()
    {
      foreach (var b in World.Buildings)
      {
        if (!Map.Visible(b)) continue;
        float below = b.Y + b.Radius * .6f, width = b.Radius * 1.4f;
        if (!b.Done || b.Order != null) MapBar(b.X, below, width, b.Done ? b.Order.Progress : b.Progress, Look.Gold);
        if (b.Done && b.HpShare < .99f) MapBar(b.X, below + 8, width, b.HpShare, HealthColor(b.HpShare));
        if (b.Done && b.Training > 0 && b.Kingdom == Kingdom) MapBar(b.X, below + 16, width * .85f, 1 - b.TrainingLeft / Sim.World.TrainingTime, TrainingBlue);
      }
      foreach (var l in World.Lairs) if (Map.Visible(l) && l.HpShare < .99f) MapBar(l.X, l.Y + l.Radius * .8f + 6, l.Radius * 1.6f, l.HpShare, LairPurple);
      foreach (var h in World.Heroes)
      {
        if (h.Inside || !Map.Visible(h)) continue;
        bool spends = ShowsMana(h);
        if (h.HpShare < .99f || spends || h.Id == selected) MapBar(h.X, h.Y - 30, 20, h.HpShare, HealthColor(h.HpShare));
        if (spends) MapBar(h.X, h.Y - 30, 20, h.ManaShare, ManaBlue, 1);
        LevelTag(h.X - 17, h.Y - 28.5f, h.Level, HeroLevel);
      }
      foreach (var p in World.Pets) if (p.HpShare < .99f && Map.Visible(p)) MapBar(p.X, p.Y - 24, 14, p.HpShare, Look.Green);
      foreach (var t in World.Townsfolk) if (!t.Inside && t.HpShare < .99f && Map.Visible(t)) MapBar(t.X, t.Y - 24, 14, t.HpShare, HealthColor(t.HpShare));
      foreach (var m in World.Monsters)
      {
        if (!Map.Visible(m)) continue;
        float above = m.Y - m.Radius * 2 - 12, width = m.Radius * 2 + 6;
        if (m.HpShare < .99f || m.Id == selected) MapBar(m.X, above, width, m.HpShare, Hurt);
        if (m.Id == selected && Sim.World.UsesMana(m)) MapBar(m.X, above, width, m.ManaShare, ManaBlue, 1);
        LevelTag(m.X - width / 2 - 7, above + 1.5f, m.Level, MonsterLevel);
      }

      if (Several)
        foreach (var k in World.Kingdoms) if (!k.Lost && Map.Visible(k.Keep)) Tag(k.Keep.X, k.Keep.Y + k.Keep.Radius * .5f + 20, k.Name, 14, Color.black, MapView.ColorOf(k));

      var chosen = ShownBounty?.Target ?? World.Find(selected);
      if (chosen != null && !Map.Visible(chosen)) chosen = null;
      // the rings lie on the ground, so the map draws them
      Map.Chosen = chosen;
      if (chosen is Hero one && one.Party != null && !one.Party.Leader.Inside && Map.Visible(one.Party.Leader)) Tag(one.Party.Leader.X, one.Party.Leader.Y + 18, "leader", 12, Color.white, Look.Alpha(PartyBlue, .8f));

      floaterSpots.Clear();
      DrawThoughts();
      banners.Clear();
      foreach (var b in World.Bounties) if (b.Kingdom == Kingdom && !b.Done) BountyMarker(b);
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

    /// <summary>A hero or monster above level 1 shows its level beside its health bar, also when it is not hurt.</summary>
    void LevelTag(float x, float y, int level, Color c)
    {
      if (level <= 1 || Map.Zoom > LevelsUpTo) return;
      var p = Spot(x, y);
      if (!stage.Contains(p)) return;
      Look.Rimmed(new Rect(p.x - 20, p.y - 10, 40, 20), level.ToString(), Mathf.RoundToInt(Mathf.Clamp(11 * Pixel, 13, 19)), c);
    }
    const float LevelsUpTo = 26;

    /// <summary>What heroes say, at most a few at once: the selected hero first, then the newest. Bubbles never cover each other.</summary>
    void DrawThoughts()
    {
      if (Map.Zoom >= 16) return;
      var talking = World.Heroes.FindAll(h => !h.Inside && h.ThoughtFor > 0 && Map.Visible(h) && stage.Contains(Spot(h.X, h.Y)));
      talking.Sort((a, b) => a.Id == selected ? (b.Id == selected ? 0 : -1) : b.Id == selected ? 1 : b.ThoughtFor != a.ThoughtFor ? b.ThoughtFor.CompareTo(a.ThoughtFor) : a.Id.CompareTo(b.Id));
      int shown = 0;
      foreach (var h in talking)
      {
        if (shown == BubblesAtOnce) break;
        var p = Spot(h.X, h.Y - 40);
        float width = Look.WidthOf(h.Thought, 13) + 16;
        var r = new Rect(p.x - width / 2, p.y - 24, width, 21);
        if (floaterSpots.Exists(o => o.Overlaps(r))) continue;
        float alpha = Mathf.Clamp01(h.ThoughtFor * 2);
        Look.Shape(r, Look.Alpha(Bubble, alpha), 6);
        for (int i = 0; i < 5; i++) Look.Fill(new Rect(p.x - 4 + i * .8f, r.yMax + i, 8 - i * 1.6f, 1), Look.Alpha(Bubble, alpha));
        Look.Text(r, h.Thought, 13, Look.Alpha(BubbleInk, alpha), TextAnchor.MiddleCenter, Lettering.Regular, false);
        floaterSpots.Add(r);
        shown++;
      }
    }
    const int BubblesAtOnce = 4;

    /// <summary>A banner over the one to be killed, or standing on the spot to be scouted, with the reward and the number of heroes going for it below. A click on it opens its page.</summary>
    void BountyMarker(Bounty b)
    {
      const float width = 32, height = 58;
      int going = World.HeroesOn(b);
      string reward = b.Reward + "g", heroes = HeroCount(going);
      var p = Spot(b.AtX, b.AtY - (b.Target != null ? b.Target.Radius * 2 + 24 : 0));
      if (p.x < -200 || p.y < -50 || p.x > Look.Width + 200 || p.y > Look.Height + 50) return;
      float left = Look.WidthOf(reward, 15, Lettering.Bold) + 14, right = Look.WidthOf(heroes, 14, Lettering.Medium) + 14;
      var r = new Rect(p.x - (left + right) / 2, p.y - 11, left + right, 22);
      var all = Rect.MinMaxRect(Mathf.Min(r.x, p.x - width / 2), r.y - height - 1.5f, Mathf.Max(r.xMax, p.x + width / 2), r.yMax);
      banners.Add((b.Id, all));
      bool idle = GUI.enabled && placing == null && casting == null, over = idle && !OverPanel(pointer) && all.Contains(pointer);
      if (over && !bountyTool) tip = BountyTitle(b) + ", " + b.Reward + " gold\nClick to see who is going for it, raise the reward or cancel it.";
      if (over || b.Id == bountyShown) Look.Shape(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), over ? Look.Ink : Look.Gold, 8);
      Look.Shape(r, Look.Wood, 6);
      Look.Shape(new Rect(r.x, r.y, left, r.height), Look.Gold, 6);
      Look.Text(new Rect(r.x, r.y, left, r.height), reward, 15, Color.black, TextAnchor.MiddleCenter, Lettering.Bold, false);
      Look.Text(new Rect(r.x + left, r.y, right, r.height), heroes, 14, going > 0 ? Look.Ink : Look.Dim, TextAnchor.MiddleCenter, Lettering.Medium, false);
      Look.Picture(new Rect(r.center.x - width / 2, r.y - height - 1.5f + 1.5f * Mathf.Sin(World.Time * 2.5f + b.Id), width, height), Art.Texture(Art.BountyName(b)));
    }

    /// <summary>Where the banners and their labels were drawn last, for clicks on them.</summary>
    readonly List<(int id, Rect at)> banners = new List<(int id, Rect at)>();

    /// <summary>The banner under the mouse. Where two overlap it is the one in front.</summary>
    Bounty BannerAt(Vector2 at)
    {
      int hit = banners.FindLastIndex(b => b.at.Contains(at));
      return hit < 0 ? null : FindBounty(banners[hit].id);
    }

    static string HeroCount(int heroes) => heroes == 0 ? "no heroes" : heroes == 1 ? "1 hero" : heroes + " heroes";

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
        Look.Rimmed(new Rect(p.x - 220, p.y - 12 - f.Lift, 440, 24), f.Text, 14, Look.Alpha(f.Color, Mathf.Clamp01(2 - f.Age * 1.6f)));
      }
    }
    const float NumbersUpTo = 20;
    /// <summary>Where text already stands this frame.</summary>
    readonly List<Rect> floaterSpots = new List<Rect>();

    /// <summary>A hero's mana bar shows on the map while some is spent, or while the hero is selected.</summary>
    bool ShowsMana(Hero h) => Sim.World.UsesMana(h) && (h.ManaShare < .99f || h.Id == selected);

    /// <summary>Row 1 is right under row 0.</summary>
    void MapBar(float x, float y, float width, float share, Color c, int row = 0)
    {
      var p = Spot(x, y);
      float size = Mathf.Clamp(Pixel, .6f, 1.8f);
      width *= size;
      float height = Mathf.Max(2, 3 * size);
      Look.MapBar(new Rect(p.x - width / 2, p.y + row * (height + 1), width, height), share, c);
    }

    static readonly Color SelectedRing = MapView.ChosenGold;
    static Texture2D thinRing, wideRing;

    void Ring(float x, float y, float radius, Color c, float flat = .55f)
    {
      if (thinRing == null) { thinRing = Scenery.Circle(512, .012f); wideRing = Scenery.Circle(256, .035f); }
      var p = Spot(x, y);
      float wide = radius * Pixel, high = wide * flat;
      Look.Picture(new Rect(p.x - wide, p.y - high, wide * 2, high * 2), wide > 90 ? thinRing : wideRing, c);
    }

    Rect Tag(float x, float y, string text, int size, Color ink, Color back)
    {
      var p = Spot(x, y);
      if (p.x < -200 || p.y < -50 || p.x > Look.Width + 200 || p.y > Look.Height + 50) return default;
      float width = Look.WidthOf(text, size, Lettering.Bold) + 14;
      var r = new Rect(p.x - width / 2, p.y - 11, width, 22);
      Look.Shape(r, back, 6);
      Look.Text(r, text, size, ink, TextAnchor.MiddleCenter, Lettering.Bold, false);
      return r;
    }
  }
}
