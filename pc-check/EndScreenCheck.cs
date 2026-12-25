using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using Hollowmere.Game;
using Hollowmere.Sim;
using UnityEngine;

public class EndScreenCheck : MonoBehaviour
{
  const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
  static readonly string Folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "check");
  static void Say(string line) => File.AppendAllText(Path.Combine(Folder, "result.txt"), line + "\n");
  static object Get(object o, string f) => o.GetType().GetField(f, Any).GetValue(o);
  static void Set(object o, string f, object v) => o.GetType().GetField(f, Any).SetValue(o, v);

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Begin() { if (Array.IndexOf(Environment.GetCommandLineArgs(), "-endscreen") < 0) return; Directory.CreateDirectory(Folder); AudioListener.volume = 0; Application.logMessageReceived += (t, s, k) => { if (k == LogType.Exception || k == LogType.Error) Say("ERROR " + t + "\n" + s); }; new GameObject("Check").AddComponent<EndScreenCheck>(); }

  IEnumerator Start()
  {
    yield return null; yield return null;
    Application.runInBackground = true; Recordings.On = false;
    var game = FindFirstObjectByType<GameRoot>();
    game.StartMatch("ember");
    var w = game.Session.World;
    game.SetTime(true, 1);
    while (!w.Over && w.Time < 1500) { for (int i = 0; i < 300 && !w.Over; i++) { Play(w); w.Tick(); w.Events.Clear(); } AudioListener.volume = 0; yield return null; }
    if (!w.Over) { var keep = w.Kingdoms[0].Keep; keep.Hp = 1; typeof(World).GetMethod("Hit", Any).Invoke(w, new object[] { keep, 500f, null, null, false, null, 0f }); }
    game.SetTime(false, 1);
    yield return new WaitForSecondsRealtime(1);
    var k = w.Kingdoms[0];
    Say("over " + w.Over + ", won " + w.Won + ", time " + (int)w.Time + ", hired " + k.HeroesHired + ", fallen " + k.HeroesFallen);
    var ending = Get(Get(game, "menus"), "ending");
    for (int page = 0; page < 3; page++) { Set(ending, "page", page); yield return Shoot("page" + page); }
    ((Look.Scroll)Get(ending, "heroes")).At = 200; yield return Shoot("ledger-scrolled");
    ending.GetType().GetMethod("SortBy", Any).Invoke(ending, new object[] { 4 }); yield return Shoot("ledger-by-fate");
    Screen.SetResolution(1024, 640, false); yield return new WaitForSecondsRealtime(1);
    for (int page = 0; page < 3; page++) { Set(ending, "page", page); yield return Shoot("small" + page); }
    game.ShowMainMenu(); yield return Shoot("menu");
    Say("done"); yield return new WaitForSecondsRealtime(1);
    Application.Quit();
  }

  static IEnumerator Shoot(string name) { yield return new WaitForSecondsRealtime(.4f); ScreenCapture.CaptureScreenshot(Path.Combine(Folder, name + ".png")); yield return new WaitForSecondsRealtime(.4f); }

  static void Send(World w, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0) => w.Submit(new Command { Kind = kind, Key = key, Target = target, X = x, Y = y, Amount = amount });

  static readonly string[] Plan = { "hall", "smithy", "lodge", "market", "thief", "tower", "magic", "spire" };
  static void Play(World w)
  {
    if (w.Tally.Ticks % 60 != 0) return;
    var k = w.Kingdoms[0];
    string next = Plan.FirstOrDefault(p => GameData.Buildings.ContainsKey(p) && !w.Buildings.Exists(b => b.Type.Key == p));
    if (next != null && k.Gold >= w.CostOf(k, next))
      for (int s = 0; s < 400; s++)
      {
        float a = s * .7f, ring = 130 + s, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
        if (w.BuildProblem(k, next, x, y) != null) continue;
        Send(w, CommandKind.Build, next, x: x, y: y); break;
      }
    foreach (var b in w.Buildings) if (b.Type.Hero != null && b.Standing && w.HeroesOf(b) < 4) { Send(w, CommandKind.Recruit, target: b.Id); break; }
    var item = GameData.Items.Values.FirstOrDefault(o => !k.Researched.Contains(o.Key) && o.Tier == 1 && k.Gold > o.ResearchCost + 200);
    if (item != null) Send(w, CommandKind.Research, item.Key);
    if (w.Tally.Ticks % 1800 == 0 && w.Lairs.Find(l => k.Seen(l.X, l.Y) && !l.Type.Invulnerable) is Lair lair) Send(w, CommandKind.PostBounty, target: lair.Id, amount: 100);
  }
}
