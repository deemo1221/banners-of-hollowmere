using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  public sealed class EffectsCheck : MonoBehaviour
  {
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    static readonly string Out = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "effects-check");
    GameRoot game;
    World world;
    float x0, y0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin() { if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-effects") < 0) return; AudioListener.volume = 0; var o = new GameObject("EffectsCheck"); DontDestroyOnLoad(o); o.AddComponent<EffectsCheck>(); }

    static void Say(string text) { File.AppendAllText(Path.Combine(Out, "result.txt"), text + "\n"); }
    static IEnumerator Shot(string name)
    {
      yield return new WaitForEndOfFrame();
      var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
      t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
      t.Apply();
      File.WriteAllBytes(Path.Combine(Out, name), t.EncodeToPNG());
      Destroy(t);
    }

    Monster Beast(string kind, float x, float y)
    {
      var m = (Monster)typeof(World).GetMethod("Hatch", Hidden).Invoke(world, new object[] { kind, x, y, 0f, 1f, 1 });
      if (!world.Monsters.Contains(m)) world.Monsters.Add(m);
      m.X = x; m.Y = y; m.Hp = m.MaxHp = 1e6f; m.Skills.Clear(); m.Risen = true; m.Band = new Band { X = x, Y = y };
      return m;
    }

    Hero Raise(string kind, string subclass, float x, float y)
    {
      var type = GameData.Buildings.Values.First(b => b.Hero == kind);
      var home = new Building { Id = 900000 + world.Heroes.Count, Kingdom = world.Kingdoms[0], Type = type, X = 200, Y = 200, Radius = 30, Done = true, MaxHp = 1000, Hp = 1000 };
      var h = (Hero)typeof(World).GetMethod("AddHero", Hidden).Invoke(world, new object[] { home });
      if (!world.Heroes.Contains(h)) world.Heroes.Add(h);
      h.Subclass = GameData.Heroes[kind].Subclasses.FirstOrDefault(s => s.Name == subclass);
      h.X = x; h.Y = y; h.Inside = false; h.Skills.Clear();
      typeof(World).GetMethods(Hidden).First(m => m.Name == "Refresh" && m.GetParameters()[0].ParameterType == typeof(Hero)).Invoke(null, new object[] { h });
      h.MaxHp = h.Hp = 1e5f;
      return h;
    }

    IEnumerator Start()
    {
      Directory.CreateDirectory(Out);
      Application.runInBackground = true;
      Recordings.On = false;
      Application.logMessageReceived += (text, stack, kind) => { if (kind == LogType.Exception || kind == LogType.Error) Say("ERROR " + text + "\n" + stack); };
      yield return new WaitForSecondsRealtime(2);
      game = FindFirstObjectByType<GameRoot>();
      yield return Signs("vale", "1-signs.png");
      yield return Fight();
      yield return Pictures();
      yield return Signs("frost", "7-signs-on-snow.png");
      Say("done");
      yield return new WaitForSecondsRealtime(1);
      Application.Quit();
    }

    /// <summary>An empty meadow beside the town.</summary>
    IEnumerator Begin(string region)
    {
      Say("region " + region);
      game.StartMatch(region);
      yield return new WaitForSecondsRealtime(.5f);
      world = game.Session.World;
      world.Monsters.Clear();
      var keep = world.Kingdoms[0].Keep;
      x0 = keep.X + 520; y0 = keep.Y;
      Look();
      yield return new WaitForSecondsRealtime(2); // the fog lifts slowly
    }

    void Look() { world.Kingdoms[0].Reveal(x0, y0, 14, world.Time); game.Map.LookAt(x0, y0); }

    IEnumerator Signs(string region, string name)
    {
      yield return Begin(region);
      var kinds = new[] { "bone", "bone", "bone", "hexer", "bone", "bone", "bone" };
      var beasts = new List<Monster>();
      for (int i = 0; i < 7; i++) beasts.Add(Beast(kinds[i], x0 - 240 + i * 80, y0 - 60));
      var heroes = new[] { Raise("sword", "Blademaster", x0 - 160, y0 + 80), Raise("sword", null, x0 - 60, y0 + 80), Raise("tide", "Stormtide", x0 + 40, y0 + 80), Raise("tide", "Moonwell", x0 + 140, y0 + 80) };
      for (int i = 0; i < 30; i++) // long enough for them to appear
      {
        for (int k = 0; k < 7; k++) { beasts[k].X = x0 - 240 + k * 80; beasts[k].Y = y0 - 60; beasts[k].Foe = null; }
        for (int k = 0; k < 4; k++) { heroes[k].X = x0 - 160 + k * 100; heroes[k].Y = y0 + 80; heroes[k].Foe = null; }
        yield return null;
      }
      float until = world.Time + 60;
      Effect Of(EffectKind kind) => new Effect { Kind = kind, Value = .3f, Until = until };
      beasts[0].Hexes = 1;
      beasts[1].Hexes = 2;
      beasts[2].Hexes = 2; beasts[2].Effects.Add(Of(EffectKind.Mark));
      beasts[3].Hexes = 3;
      foreach (var kind in new[] { EffectKind.Rot, EffectKind.Wither, EffectKind.Frailty, EffectKind.Chill }) beasts[4].Effects.Add(Of(kind));
      beasts[5].MadUntil = until;
      beasts[6].StunnedUntil = until;
      foreach (var b in beasts) b.Hp = b.MaxHp * .6f;
      heroes[0].Momentum = 5; heroes[1].Momentum = 2;
      yield return new WaitForSecondsRealtime(.4f); // the newest hex pops for .3 s
      Say("tides: " + world.HighTide(heroes[2]) + " " + world.HighTide(heroes[3]));
      game.SetTime(true, 1);
      Look();
      yield return new WaitForSecondsRealtime(1);
      yield return Shot(name);
      float zoom = game.Map.Zoom;
      game.Map.ZoomBy(2, new Vector2(Screen.width / 2f, Screen.height / 2f)); Look();
      yield return null; yield return null;
      yield return Shot(name.Replace(".png", "-far.png"));
      game.Map.ZoomBy(zoom / game.Map.Zoom, new Vector2(Screen.width / 2f, Screen.height / 2f));
      game.SetTime(false, 1);
    }

    /// <summary>A real Stormcaller, Pathfinder and Sun Friar against a crowd that can't be killed.</summary>
    IEnumerator Fight()
    {
      yield return Begin("vale");
      var beasts = new List<Monster>();
      for (int i = 0; i < 6; i++) beasts.Add(Beast("bone", x0 + 60 + i % 3 * 45, y0 - 40 + i / 3 * 60));
      var party = new[] { Raise("hex", "Stormcaller", x0 - 70, y0), Raise("path", "Thornwarden", x0 - 90, y0 + 50), Raise("friar", "Battle Friar", x0 + 20, y0 + 10), Raise("grave", "Plaguebringer", x0 - 90, y0 - 50) };
      party[2].Hp = party[2].MaxHp * .9f;
      int stacked = 0, bursts = 0, most = 0, frames = 0;
      float began = Time.realtimeSinceStartup, slowest = 0;
      var before = new int[6];
      while (Time.realtimeSinceStartup - began < 40 && (stacked == 0 || bursts < 3))
      {
        frames++; slowest = Mathf.Max(slowest, frames > 5 ? Time.unscaledDeltaTime : 0);
        for (int i = 0; i < 6; i++) { beasts[i].X = x0 + 60 + i % 3 * 45; beasts[i].Y = y0 - 40 + i / 3 * 60; beasts[i].FleeFor = 0; }
        foreach (var h in party) { h.Hp = Mathf.Max(h.Hp, h.MaxHp * .8f); h.FearFor = 0; h.Retreating = false; if (h.Foe == null) h.Foe = beasts[0]; }
        int sum = beasts.Sum(b => b.Hexes);
        most = Mathf.Max(most, beasts.Max(b => b.Hexes));
        if (stacked == 0 && beasts.Exists(b => b.Hexes == 2)) { stacked = 1; Look(); yield return Shot("2-fight-stacks.png"); }
        for (int i = 0; i < 6; i++) if (before[i] >= 2 && beasts[i].Hexes == 0) { bursts++; if (bursts == 1) { Look(); yield return Shot("3-fight-burst.png"); } }
        for (int i = 0; i < 6; i++) before[i] = beasts[i].Hexes;
        yield return null;
      }
      float took = Time.realtimeSinceStartup - began;
      Say("fight: most hexes " + most + ", bursts " + bursts + ", frames a second " + (frames / took).ToString("0") + ", slowest frame " + (slowest * 1000).ToString("0") + " ms");
      for (int i = 0; i < 400 && world.Dark < 1; i++) { world.Time += 5; Look(); yield return new WaitForSecondsRealtime(.05f); }
      for (int i = 0; i < 900 && !beasts.Exists(b => b.Hexes > 0); i++)
      {
        for (int k = 0; k < 6; k++) { beasts[k].X = x0 + 60 + k % 3 * 45; beasts[k].Y = y0 - 40 + k / 3 * 60; }
        foreach (var h in party) { h.Hp = Mathf.Max(h.Hp, h.MaxHp * .8f); h.FearFor = 0; h.Retreating = false; h.Foe = h.Foe ?? beasts[0]; }
        yield return null;
      }
      Look();
      Say("night: darkness " + world.Dark + ", hexes " + beasts.Max(b => b.Hexes));
      yield return Shot("3-fight-night.png");
    }

    /// <summary>One of each picture, fired by hand.</summary>
    IEnumerator Pictures()
    {
      yield return Begin("vale");
      var usual = typeof(MapView).GetMethod("UsualPicture", Hidden);
      var skills = GameData.Skills.Values.Concat(GameData.SubclassSkills.Values).SelectMany(p => p).SelectMany(p => p).Where(s => s.Ability != null && (s.Picture ?? (string)usual.Invoke(null, new object[] { s.Ability })) != null)
        .GroupBy(s => s.Picture ?? (string)usual.Invoke(null, new object[] { s.Ability })).OrderBy(g => g.Key).Select(g => g.First()).ToList();
      Say("pictures: " + string.Join(", ", skills.Select(s => s.Picture + " (" + s.Name + ")")));
      for (int page = 0; page < 3; page++)
      {
        for (int i = page * 8; i < Mathf.Min(skills.Count, page * 8 + 8); i++)
        {
          var s = skills[i];
          float x = x0 - 300 + i % 4 * 180, y = y0 - 70 + i % 8 / 4 * 170;
          game.Map.Show(new GameEvent { Kind = EventKind.Cast, X = x, Y = y, ToX = x + 50, ToY = y, Radius = Mathf.Clamp(s.Ability.Radius, 24, 60), Color = s.Color ?? "#9fd4ff", Skill = s });
        }
        Look();
        yield return new WaitForSeconds(.2f);
        yield return Shot(4 + page + "-pictures.png");
        yield return new WaitForSeconds(1.5f);
      }
    }
  }
}
