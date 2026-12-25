using System;
using System.IO;
using System.Text;
using Hollowmere.Sim;

namespace Hollowmere.Net
{
  /// <summary>
  /// Hello: a guest introduces itself. Refuse: why it may not join. Lobby: who is here and what will be played. Start: the match begins.
  /// Order: a guest's command. Turn: the commands every PC carries out next. Check: a guest's fingerprint of its game. State: a whole game, for a guest who came back or drifted apart.
  /// Status: speed and pause. Notice: a line for the message log. Alive: nothing to say, still here. Leave: gone on purpose.
  /// </summary>
  public enum Note : byte { Hello, Refuse, Lobby, Start, Order, Turn, Check, State, Status, Notice, Alive, Leave }

  /// <summary>How messages look on the wire.</summary>
  public static class Wire
  {
    public const int Port = 7777;
    /// <summary>Goes up whenever the rules or the messages change, since every PC must play by the same ones.</summary>
    public const int Version = 15;
    public const string Magic = "HOLLOWMERE";
    public const int NameLength = 20, FromGuest = 4096, FromHost = 16 << 20;
    /// <summary>Ticks in one turn. Commands from everyone take effect at the start of the next one.</summary>
    public const int TurnTicks = 3;
    /// <summary>Turns between two fingerprints.</summary>
    public const int CheckEvery = 30;

    public static byte[] Pack(Note kind, Action<BinaryWriter> fill = null)
    {
      var bytes = new MemoryStream();
      using (var w = new BinaryWriter(bytes, Encoding.UTF8)) { w.Write((byte)kind); fill?.Invoke(w); }
      return bytes.ToArray();
    }

    public static BinaryReader Open(byte[] message, out Note kind)
    {
      var r = new BinaryReader(new MemoryStream(message), Encoding.UTF8);
      kind = (Note)r.ReadByte();
      return r;
    }

    public static void Put(BinaryWriter w, Command c)
    {
      w.Write((byte)c.Kind); w.Write((byte)c.Player); w.Write(c.Key ?? ""); w.Write(c.Target); w.Write(c.X); w.Write(c.Y); w.Write(c.Amount);
    }

    public static Command TakeCommand(BinaryReader r)
    {
      return new Command { Kind = (CommandKind)r.ReadByte(), Player = r.ReadByte(), Key = r.ReadString(), Target = r.ReadInt32(), X = r.ReadSingle(), Y = r.ReadSingle(), Amount = r.ReadInt32() };
    }

    public static void Put(BinaryWriter w, MatchSetup s)
    {
      w.Write(s.Seed); w.Write(s.Region ?? ""); w.Write((byte)s.Mode); w.Write((byte)s.Players); w.Write((byte)s.Names.Length);
      foreach (var n in s.Names) w.Write(n);
    }

    public static MatchSetup TakeSetup(BinaryReader r)
    {
      var s = new MatchSetup { Seed = r.ReadInt32(), Region = r.ReadString(), Mode = (MatchMode)r.ReadByte(), Players = r.ReadByte(), Names = new string[r.ReadByte()] };
      if (s.Region == "") s.Region = null;
      for (int i = 0; i < s.Names.Length; i++) s.Names[i] = CleanName(r.ReadString());
      return s;
    }

    /// <summary>Names come from other people, so they are kept short and to one line.</summary>
    public static string CleanName(string name)
    {
      var kept = new StringBuilder();
      foreach (char c in name ?? "") if (!char.IsControl(c) && c != '<' && c != '>' && kept.Length < NameLength) kept.Append(c);
      string clean = kept.ToString().Trim();
      return clean == "" ? "Player" : clean;
    }

    /// <summary>Things that go wrong when the other side sends nonsense.</summary>
    public static bool Garbled(Exception e) => e is IOException || e is InvalidDataException || e is ArgumentException || e is FormatException || e is InvalidOperationException || e is NullReferenceException || e is IndexOutOfRangeException || e is OverflowException;
  }
}
