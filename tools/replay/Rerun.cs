using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Hollowmere.Sim;

/// <summary>Plays a recorded game again from its seed and the player's orders.</summary>
public static class Rerun
{
  public sealed class Tape
  {
    public MatchSetup Setup;
    public string Version;
    public readonly List<(int Tick, Command Order)> Orders = new List<(int, Command)>();
    /// <summary>What the game's fingerprint was at a tick.</summary>
    public readonly SortedDictionary<int, string> Checks = new SortedDictionary<int, string>();
    public int LastTick;
  }

  /// <summary>Reads a recording together with those it continues.</summary>
  public static Tape Read(string path)
  {
    var lines = File.ReadLines(path).Select(l => JsonDocument.Parse(l).RootElement).ToList();
    var head = lines[0];
    if (Text(head, "e") != "game") throw new InvalidDataException(path + " is not a recording.");
    int from = head.GetProperty("from_tick").GetInt32();
    Tape tape;
    if (Text(head, "continues") is string earlier)
    {
      string before = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)), Path.GetFileName(earlier));
      if (!File.Exists(before)) throw new InvalidDataException("This game goes on from " + earlier + ", which is not in the folder.");
      tape = Read(before);
      // whatever was played after the save was thrown away
      tape.Orders.RemoveAll(o => o.Tick >= from);
      foreach (int late in tape.Checks.Keys.Where(t => t > from).ToList()) tape.Checks.Remove(late);
    }
    else if (!head.GetProperty("totals complete").GetBoolean()) throw new InvalidDataException("This game goes on from a save that was not recorded, so it can't be played again.");
    else
    {
      tape = new Tape { Setup = new MatchSetup { Seed = head.GetProperty("seed").GetInt32(), Region = head.GetProperty("random region").GetBoolean() ? null : Text(head, "region"), Mode = Enum.Parse<MatchMode>(Text(head, "mode")), Players = head.GetProperty("players").GetInt32() } };
    }
    tape.Version = Text(head, "version");
    foreach (var line in lines)
    {
      string what = Text(line, "e");
      if (what == "order")
        tape.Orders.Add((line.GetProperty("n").GetInt32(), new Command
        {
          Kind = Enum.Parse<CommandKind>(Text(line, "do")), Player = Number(line, "p"), Key = Text(line, "key"), Target = Number(line, "target"), Amount = Number(line, "amount"),
          X = line.TryGetProperty("x", out var x) ? x.GetSingle() : 0, Y = line.TryGetProperty("y", out var y) ? y.GetSingle() : 0
        }));
      else if (what == "minute" || what == "end") tape.Checks[tape.LastTick = line.GetProperty("n").GetInt32()] = Text(line, "check");
    }
    return tape;
  }

  static string Text(JsonElement line, string key) => line.TryGetProperty(key, out var v) ? v.GetString() : null;
  static int Number(JsonElement line, string key) => line.TryGetProperty(key, out var v) ? v.GetInt32() : 0;

  /// <summary>Drifted is the tick at which the game was first seen to differ from the recording, or -1.</summary>
  public static World Play(Tape tape, Recorder recorder, World world, out int drifted)
  {
    drifted = -1;
    int next = 0;
    while (!world.Over && world.Tally.Ticks < tape.LastTick)
    {
      for (; next < tape.Orders.Count && tape.Orders[next].Tick <= world.Tally.Ticks; next++) world.Submit(tape.Orders[next].Order);
      world.Tick();
      world.Events.Clear();
      if (drifted < 0 && tape.Checks.TryGetValue(world.Tally.Ticks, out string check) && check != world.Fingerprint().ToString("x8")) drifted = world.Tally.Ticks;
    }
    recorder?.End(world);
    return world;
  }
}
