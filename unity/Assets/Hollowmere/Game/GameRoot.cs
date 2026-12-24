using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum GameScreen { MainMenu, MapSelection, Playing }

  /// <summary>Starts the game and moves between the main menu, the map selection screen and a match. It builds everything it needs in code, so any scene works.</summary>
  public sealed class GameRoot : MonoBehaviour
  {
    public GameScreen Current { get; private set; } = GameScreen.MainMenu;
    public IGameSession Session { get; private set; }
    public bool MenuOpen { get; private set; }
    public bool Paused;
    public int Speed = 1;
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

    /// <summary>Starts a solo match. A null region means a random one. Online play will start here too, with another kind of session.</summary>
    public void StartMatch(string region)
    {
      Leave();
      var setup = new MatchSetup { Seed = System.Environment.TickCount & int.MaxValue, Region = region };
      Open(new LocalSession(setup));
    }

    void Open(IGameSession session)
    {
      Session = session;
      autosaveAt = session.World.Time + AutosaveEvery;
      Map.Show(Session.World, Session.World.KingdomOf(Session.LocalPlayer));
      hud.Reset();
      Speed = 1;
      Paused = false;
      Current = GameScreen.Playing;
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
      Paused = true;
      return null;
    }

    void Autosave()
    {
      if (Session == null || Session.World.Over) return;
      autosaveAt = Session.World.Time + AutosaveEvery;
      string problem = Save(Saves.Auto);
      if (problem != null) Debug.LogWarning(problem);
    }

    void OnApplicationQuit() => Autosave();

    /// <summary>Ends the match but keeps it as the autosave, unless it is over.</summary>
    void Leave() { Autosave(); EndMatch(); }

    void EndMatch()
    {
      MenuOpen = false;
      Session = null;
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
      if (Session == null) return;
      float dt = Time.deltaTime;
      bool wasOver = Session.World.Over;
      if (!MenuOpen && !Paused) Session.Advance(dt * Speed);
      if (Session.World.Over && !wasOver) Saves.ForgetAutosave();
      if (Session.World.Time >= autosaveAt) Autosave();
      foreach (var e in Session.World.Events)
      {
        if (e.For != null && e.For != Map.Kingdom) continue;
        if (e.Kind == EventKind.Sound) Sounds.Play(e.Text, Map.Loudness(e));
        else if (e.Kind == EventKind.Log || e.Kind == EventKind.Toast) hud.Note(e);
        else Map.Show(e);
      }
      Session.World.Events.Clear();
      if (!MenuOpen) hud.MoveCamera(Time.unscaledDeltaTime);
      Map.Draw(dt * (MenuOpen || Paused ? 0 : 1));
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
      Look.Begin();
      if (Current == GameScreen.Playing)
      {
        hud.Draw(!MenuOpen);
        if (MenuOpen) menus.DrawPause();
        else if (Session != null && Session.World.Over) menus.DrawEnd(Session.World, Map.Kingdom);
      }
      else if (Current == GameScreen.MapSelection) menus.DrawMapSelection();
      else menus.DrawMain();
    }
  }
}
