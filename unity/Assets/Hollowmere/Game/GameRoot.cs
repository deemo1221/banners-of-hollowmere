using Hollowmere.Net;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum GameScreen { MainMenu, MapSelection, Online, Playing }

  /// <summary>Starts the game and moves between the main menu, the map selection screen and a match. It builds everything it needs in code, so any scene works.</summary>
  public sealed class GameRoot : MonoBehaviour
  {
    public GameScreen Current { get; private set; } = GameScreen.MainMenu;
    public IGameSession Session { get; private set; }
    public bool MenuOpen { get; private set; }
    /// <summary>The online game this PC is in, from the lobby on, or null.</summary>
    public IOnlineGame Online { get; private set; }
    bool paused;
    int speed = 1;
    public bool Paused => Online != null ? Online.Paused : paused;
    public int Speed => Online != null ? Online.Speed : speed;
    /// <summary>Online, only the host decides about time.</summary>
    public bool ControlsTime => Online == null || Online.IsHost;
    public Sounds Sounds { get; private set; }
    public MapView Map { get; private set; }

    Menus menus;
    Hud hud;
    bool escapeHeld;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
      var root = new GameObject("Hollowmere");
      DontDestroyOnLoad(root);
      root.AddComponent<GameRoot>();
    }

    void Awake()
    {
      var cam = Camera.main;
      if (cam == null) cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
      if (Listener() == null) cam.gameObject.AddComponent<AudioListener>();
      cam.orthographic = true;
      cam.clearFlags = CameraClearFlags.SolidColor;
      cam.backgroundColor = Look.Background;
      cam.transform.position = new Vector3(0, 0, -10);
      Sounds = gameObject.AddComponent<Sounds>();
      Map = new MapView(cam);
      menus = new Menus(this);
      hud = new Hud(this);
    }

    static AudioListener Listener() => Camera.main == null ? null : Camera.main.GetComponent<AudioListener>();

    public void ShowMainMenu() { Leave(); Current = GameScreen.MainMenu; }

    public void ShowMapSelection() { Leave(); Current = GameScreen.MapSelection; }

    /// <summary>Starts a solo match. A null region means a random one.</summary>
    public void StartMatch(string region)
    {
      Leave();
      var setup = new MatchSetup { Seed = System.Environment.TickCount & int.MaxValue, Region = region };
      Open(new LocalSession(setup));
    }

    void Open(IGameSession session)
    {
      Session = session;
      if (Online == null) autosaveAt = session.World.Time + AutosaveEvery;
      Map.Show(Session.World, Session.World.KingdomOf(Session.LocalPlayer));
      hud.Reset();
      Look.Measure();
      Map.PlaceAt(hud.MapPlace());
      speed = 1;
      paused = false;
      Current = GameScreen.Playing;
      Recordings.Begin(session.World, session.LocalPlayer);
    }

    public void SetTime(bool paused, int speed)
    {
      if (Online != null) { Online.SetTime(paused, speed); return; }
      this.paused = paused;
      this.speed = speed;
    }

    // ---------- online games ----------

    public void ShowOnline() { Leave(); Current = GameScreen.Online; }

    /// <summary>Goes into the lobby of a game, as its host or as a guest.</summary>
    public void Enter(IOnlineGame game)
    {
      LeaveOnline();
      Online = game;
      Application.runInBackground = true; // the others must not have to wait when this window is not in front
    }

    public void LeaveOnline()
    {
      if (Online == null) return;
      Online.Close();
      Online = null;
      Application.runInBackground = false;
    }

    /// <summary>Reads what the others have sent. The match opens when the host starts it, and a match that had to be put right goes on with another copy of the world.</summary>
    void FollowOnline()
    {
      Online.Poll();
      if (Online.World == null) return;
      if (Session == null) Open(Online);
      foreach (string line in Online.Notices) hud.Note(new GameEvent { Kind = EventKind.Log, Text = line });
      Online.Notices.Clear();
    }

    // ---------- saved games ----------

    /// <summary>Seconds of game time.</summary>
    const float AutosaveEvery = 120;
    float autosaveAt;

    /// <summary>Returns what went wrong, or null.</summary>
    public string Save(int slot) => Saves.Write(Session.World, slot);

    /// <summary>Carries on with a saved game, paused so the player can look around first. Returns what went wrong, or null.</summary>
    public string Load(int slot)
    {
      var world = Saves.Read(slot, out string problem);
      if (world == null) return problem;
      if (slot == Saves.Auto) EndMatch(); else Leave();
      Open(new LocalSession(world));
      paused = true;
      return null;
    }

    void Autosave()
    {
      if (Session == null || Online != null || Session.World.Over) return;
      autosaveAt = Session.World.Time + AutosaveEvery;
      string problem = Save(Saves.Auto);
      if (problem != null) Debug.LogWarning(problem);
    }

    void OnApplicationQuit()
    {
      Autosave();
      Session?.World.Recorder?.End(Session.World);
      if (Online == null) return;
      LeaveOnline();
      System.Threading.Thread.Sleep(150); // time for the goodbye to go out
    }

    /// <summary>Ends the match but keeps it as the autosave, unless it is over.</summary>
    void Leave() { Autosave(); EndMatch(); }

    void EndMatch()
    {
      MenuOpen = false;
      Session?.World.Recorder?.End(Session.World);
      Session = null;
      LeaveOnline();
      Map.Clear();
    }

    public void OpenMenu() { MenuOpen = true; menus.Reset(); }
    public void Resume() => MenuOpen = false;

    public static void QuitGame()
    {
#if UNITY_EDITOR
      UnityEditor.EditorApplication.isPlaying = false;
#else
      Application.Quit();
#endif
    }

    void Update()
    {
      if (Online != null) FollowOnline();
      if (Session == null) return;
      float dt = Time.deltaTime;
      bool stopped = Paused || MenuOpen && Online == null; // an online game goes on behind the menu
      bool wasOver = Session.World.Over;
      if (Online != null) Online.Advance(dt); else if (!stopped) Session.Advance(dt * speed);
      if (Session.World != Map.World) Map.CarryOn(Session.World, Session.World.KingdomOf(Session.LocalPlayer));
      if (Session.World.Over && !wasOver && Online == null) Saves.ForgetAutosave();
      FollowRecording(stopped);
      if (Online == null && Session.World.Time >= autosaveAt) Autosave();
      foreach (var e in Session.World.Events)
      {
        if (e.For != null && e.For.Id != Map.Kingdom.Id) continue;
        if (e.Kind == EventKind.Sound) Sounds.Play(e.Text, Map.Loudness(e));
        else if (e.Kind == EventKind.Log || e.Kind == EventKind.Toast) hud.Note(e);
        else Map.Show(e);
      }
      Session.World.Events.Clear();
      Look.Measure();
      Map.PlaceAt(hud.MapPlace());
      if (!MenuOpen) hud.MoveCamera(Time.unscaledDeltaTime);
      Map.Draw(stopped ? 0 : dt);
    }

    void FollowRecording(bool stopped)
    {
      var recorder = Session.World.Recorder;
      if (recorder == null) return;
      recorder.Clock(Session.World, Time.unscaledDeltaTime, stopped, Speed);
      if (Session.World.Over) recorder.End(Session.World);
      if (recorder.Problem == null) return;
      hud.Note(new GameEvent { Kind = EventKind.Log, Text = recorder.Problem });
      Session.World.Recorder = null;
    }

    void OnApplicationFocus(bool focused) { if (!focused) { hud?.ReleaseKeys(); escapeHeld = false; } }

    /// <summary>Holding Escape repeats the key press. Only the first one counts, or the menu would flicker open and shut.</summary>
    void IgnoreHeldEscape()
    {
      var e = Event.current;
      if (e.keyCode != KeyCode.Escape) return;
      if (e.type == EventType.KeyUp) escapeHeld = false;
      else if (e.type == EventType.KeyDown) { if (escapeHeld) e.Use(); escapeHeld = true; }
    }

    void OnGUI()
    {
      IgnoreHeldEscape();
      Look.Measure();
      if (Current == GameScreen.Playing)
      {
        hud.Draw(!MenuOpen);
        if (MenuOpen) menus.DrawPause();
        else if (Session != null) menus.DrawOutcome(Session.World, Map.Kingdom);
      }
      else if (Current == GameScreen.Online) menus.DrawOnline();
      else if (Current == GameScreen.MapSelection) menus.DrawMapSelection();
      else menus.DrawMain();
    }
  }
}
