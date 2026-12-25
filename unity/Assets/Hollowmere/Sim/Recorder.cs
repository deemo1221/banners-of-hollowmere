using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace Hollowmere.Sim
{
  /// <summary>Which version of the game this is. Goes up with every release, and recordings carry it.</summary>
  public static class Release { public const string Version = "0.9.12"; }

  /// <summary>
  /// Writes one game down as it is played, one JSON object on each line, for looking at balance and at how people play.
  /// It holds the seed and the orders, so tools/replay can play it again, though a game recorded in Unity drifts under .NET.
  /// </summary>
  public sealed class Recorder
  {
    public const int Format = 1;
    /// <summary>Seconds of game time between two looks at the kingdom, and how many of those until all totals are written.</summary>
    public const int Every = 60;
    const int TotalsEvery = 10;

    const string Guide = "One game of Banners of Hollowmere, one JSON object per line, in order. t: seconds of game time. e: what happened. p: player number, only online. "
      + "order: something the player did (n: tick, do: command, spent: gold, refused: why nothing happened). "
      + "minute: how the kingdom stands once a minute (heroes: [id, level, purse, health %, doing]; coffers: gold waiting for collectors; defence and attack: strength at home and strength attacking; check: for playing the game again). "
      + "time: the player paused or changed speed (real: real seconds since this recording began). "
      + "totals: everything counted since the game began, also before a save it was loaded from. Class totals are kept under the class until level 10 and under the subclass after it. "
      + "PurseSeconds / Seconds is the average purse. SecondsToReach / Reached is the average time from being hired to that level. Doing and SecondsAtLevel are hero-seconds. "
      + "hero: one for every hero hired, at the end. end: how it ended; 'left' means the player stopped or loaded another save. continues: the recording this one goes on from, at from_tick.";

    readonly Func<TextWriter> open;
    readonly string name;
    /// <summary>What is written before the file is made. A game nobody plays leaves no file.</summary>
    StringBuilder waiting = new StringBuilder();
    TextWriter file;
    readonly int player;
    bool ended, paused;
    int speed = 1, minutes;
    float real;
    readonly Dictionary<string, float> played = new Dictionary<string, float>();
    readonly Dictionary<string, int> lookedAt = new Dictionary<string, int>();

    /// <summary>Why the recording stopped, or null.</summary>
    public string Problem { get; private set; }

    /// <summary>Starts recording this world. The file is opened once there is something worth keeping.</summary>
    public Recorder(World world, int player, string name, Func<TextWriter> open)
    {
      this.open = open;
      this.name = name;
      this.player = player;
      world.Recorder = this;
      Entry(world.Time, "game").With("format", Format).With("guide", Guide).With("version", Release.Version).With("recorded", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))
        .With("region", world.Region.Key).With("region name", world.Region.Name).With("seed", world.Setup.Seed).With("random region", world.Setup.Region == null).With("mode", world.Setup.Mode.ToString())
        .With("players", world.Setup.Players).With("player", player).With("continues", world.RecordedAs).With("from_tick", world.Tally.Ticks)
        .With("totals complete", Math.Abs(world.Tally.Ticks * World.TickLength - world.Time) < 5 + world.Time * .01f).Write();
    }

    public Entry Entry(float time, string what) => new Entry(this).With("t", time).With("e", what);

    internal void Line(string json)
    {
      if (ended) return;
      if (waiting != null) { waiting.Append(json).Append('\n'); return; }
      Try(() => { file.Write(json); file.Write('\n'); });
    }

    /// <summary>A full disk must never stop the game, only the recording.</summary>
    void Try(Action write)
    {
      if (Problem != null) return;
      try { write(); }
      catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ObjectDisposedException) { Problem = "This game is no longer being recorded. " + e.Message; }
    }

    void Begin(World world)
    {
      if (waiting == null) return;
      Try(() => { file = open(); file.Write(waiting.ToString()); });
      waiting = null;
      if (Problem == null) world.RecordedAs = name;
    }

    // ---------- what goes in ----------

    internal void Order(World world, Command c, string on, int spent, string refused)
    {
      Begin(world);
      var entry = Entry(world.Time, "order").With("n", world.Tally.Ticks);
      if (world.Kingdoms.Count > 1) entry.With("p", c.Player);
      entry.With("do", c.Kind.ToString()).With("key", c.Key == "" ? null : c.Key);
      if (c.Target != 0) entry.With("target", c.Target).With("on", on);
      if (c.X != 0 || c.Y != 0) entry.Exactly("x", c.X).Exactly("y", c.Y);
      if (c.Amount != 0) entry.With("amount", c.Amount);
      if (spent != 0) entry.With("spent", spent);
      entry.With("refused", refused).Write();
    }

    internal void Minute(World world)
    {
      Begin(world);
      string check = world.Fingerprint().ToString("x8");
      var monsters = new Dictionary<string, int>();
      foreach (var m in world.Monsters) { monsters.TryGetValue(m.Type.Name, out int n); monsters[m.Type.Name] = n + 1; }
      foreach (var k in world.Kingdoms)
      {
        if (k.Lost) continue;
        var entry = Entry(world.Time, "minute");
        if (world.Kingdoms.Count > 1) entry.With("p", world.Kingdoms.IndexOf(k));
        var buildings = new Dictionary<string, int>();
        float coffers = 0;
        foreach (var b in world.Buildings)
        {
          if (b.Kingdom != k || b.Dead) continue;
          string label = b.Standing ? b.Name : b.Name + " (not standing)";
          buildings.TryGetValue(label, out int n);
          buildings[label] = n + 1;
          coffers += b.Coffer;
        }
        var heroes = new List<object>();
        foreach (var h in world.Heroes) if (h.Kingdom == k && !h.Dead) heroes.Add(new object[] { h.Id, h.Level, (int)h.Gold, (int)(h.HpShare * 100), World.Doing(h) });
        int bounties = 0, offered = 0, seen = 0;
        foreach (var b in world.Bounties) if (b.Kingdom == k && !b.Done) { bounties++; offered += b.Reward; }
        foreach (byte tile in k.Explored) seen += tile;
        entry.With("gold", k.Gold).With("coffers", coffers).With("keep tier", k.KeepTier).With("keep health", k.Keep.HpShare * 100).With("faith", k.Faith).With("explored", seen * 100f / k.Explored.Length)
          .With("defence", k.Defence).With("attack", k.Attack).With("bounties", bounties).With("bounty gold", offered).With("lairs left", world.LairsLeft)
          .Of("buildings", buildings).Of("heroes", heroes).Of("monsters", monsters).With("n", world.Tally.Ticks).With("check", check).Write();
      }
      if (++minutes % TotalsEvery == 0) Totals(world);
    }

    void Totals(World world)
    {
      Entry(world.Time, "totals").Of("monsters", world.Tally.Monsters).Write();
      foreach (var k in world.Kingdoms)
      {
        var entry = Entry(world.Time, "totals");
        if (world.Kingdoms.Count > 1) entry.With("p", world.Kingdoms.IndexOf(k));
        entry.With("hired", k.HeroesHired).With("fallen", k.HeroesFallen).Of("kingdom", k.Ledger).Write();
      }
    }

    // ---------- the player ----------

    /// <summary>Call it every frame with the real time that has passed.</summary>
    public void Clock(World world, float seconds, bool paused, int speed)
    {
      if (ended) return;
      if (paused != this.paused || speed != this.speed)
      {
        this.paused = paused; this.speed = speed;
        Entry(world.Time, "time").With("speed", paused ? 0 : speed).With("real", real).Write();
      }
      real += seconds;
      string way = paused ? "Paused" : speed + "x";
      played.TryGetValue(way, out float n);
      played[way] = n + seconds;
    }

    /// <summary>The player clicked on something to read about it.</summary>
    public void Looked(Entity at)
    {
      if (at == null) return;
      string what = at is Hero h ? h.Class.Name : at is Townsman t ? t.Role.ToString() : at.Name;
      lookedAt.TryGetValue(what, out int n);
      lookedAt[what] = n + 1;
    }

    /// <summary>Writes the totals and closes the file.</summary>
    public void End(World world)
    {
      if (ended) return;
      if (waiting == null)
      {
        Totals(world);
        foreach (var k in world.Kingdoms) foreach (var h in k.Roll) About(world, k, h);
        var me = world.Kingdoms[player];
        Entry(world.Time, "end").With("result", me.Lost ? "lost" : !world.Over ? "left" : world.Won ? "won" : "lost").With("n", world.Tally.Ticks).With("day", world.Day).With("lairs left", world.LairsLeft)
          .With("real seconds", real).Of("real seconds at", played).Of("looked at", lookedAt).With("check", world.Fingerprint().ToString("x8")).Write();
        if (file != null) Try(file.Dispose);
      }
      ended = true;
      if (world.Recorder == this) world.Recorder = null;
    }

    void About(World world, Kingdom k, Hero h)
    {
      var gear = new List<object>();
      foreach (var item in new[] { h.Weapon, h.Armor, h.Shield }) if (item != null) gear.Add(item.Name);
      foreach (var ring in h.Rings) gear.Add(ring.Name);
      var skills = new List<object>();
      foreach (var s in h.Skills) skills.Add(s.Skill.Name);
      var entry = Entry(world.Time, "hero");
      if (world.Kingdoms.Count > 1) entry.With("p", world.Kingdoms.IndexOf(k));
      entry.With("id", h.Id).With("name", h.Name).With("class", h.Title).With("level", h.Level).With("fallen", h.Dead).With("hired at", h.HiredAt).With("kills", h.Kills).With("earned", h.Earned).With("purse", h.Gold)
        .With("drank", h.Drank).With("stolen", h.Stolen).With("personality", h.Personality.Key).Of("stats", h.Stats).Of("gear", gear).Of("skills", skills).Of("pack", h.Pack).Write();
    }
  }

  /// <summary>One line of a recording. Values that are null are left out.</summary>
  public sealed class Entry
  {
    readonly Recorder recorder;
    readonly StringBuilder json = new StringBuilder("{");

    internal Entry(Recorder recorder) { this.recorder = recorder; }

    StringBuilder Key(string key)
    {
      if (json.Length > 1) json.Append(',');
      Text(json, key);
      return json.Append(':');
    }

    public Entry With(string key, string value) { if (value != null) Text(Key(key), value); return this; }
    public Entry With(string key, int value) { Key(key).Append(value.ToString(CultureInfo.InvariantCulture)); return this; }
    public Entry With(string key, bool value) { Key(key).Append(value ? "true" : "false"); return this; }
    public Entry With(string key, float value, int digits = 1) { Number(Key(key), value, digits); return this; }
    /// <summary>With every digit, for what has to be read back unchanged.</summary>
    public Entry Exactly(string key, float value) { Key(key).Append(value.ToString("G9", CultureInfo.InvariantCulture)); return this; }
    /// <summary>A list, a dictionary, or an object with all its public fields that aren't empty.</summary>
    public Entry Of(string key, object value) { Any(Key(key), value); return this; }
    public void Write() => recorder.Line(json.Append('}').ToString());

    static void Number(StringBuilder to, float value, int digits) =>
      to.Append(float.IsNaN(value) || float.IsInfinity(value) ? "null" : Math.Round(value, digits).ToString("0.##", CultureInfo.InvariantCulture));

    static void Text(StringBuilder to, string text)
    {
      to.Append('"');
      foreach (char c in text)
        if (c == '"' || c == '\\') to.Append('\\').Append(c);
        else if (c < ' ') to.Append("\\u").Append(((int)c).ToString("x4"));
        else to.Append(c);
      to.Append('"');
    }

    static void Any(StringBuilder to, object value)
    {
      switch (value)
      {
        case null: to.Append("null"); return;
        case string s: Text(to, s); return;
        case float f: Number(to, f, 1); return;
        case int i: to.Append(i.ToString(CultureInfo.InvariantCulture)); return;
        case IDictionary map:
        {
          to.Append('{');
          bool first = true;
          foreach (DictionaryEntry e in map) Pair(to, ref first, Convert.ToString(e.Key, CultureInfo.InvariantCulture), e.Value);
          to.Append('}');
          return;
        }
        case IEnumerable list:
        {
          to.Append('[');
          bool first = true;
          foreach (var item in list) { if (!first) to.Append(','); first = false; Any(to, item); }
          to.Append(']');
          return;
        }
        default:
        {
          to.Append('{');
          bool first = true;
          foreach (var field in value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
          {
            var v = field.GetValue(value);
            if (v == null || v is int i && i == 0 || v is float f && f == 0 || v is ICollection c && c.Count == 0) continue;
            Pair(to, ref first, field.Name, v);
          }
          to.Append('}');
          return;
        }
      }
    }

    static void Pair(StringBuilder to, ref bool first, string key, object value)
    {
      if (!first) to.Append(',');
      first = false;
      Text(to, key);
      to.Append(':');
      Any(to, value);
    }
  }
}
