using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using Hollowmere.Sim;

namespace Hollowmere.Net
{
  /// <summary>An online game that runs on someone else's PC. This PC plays the same game along with it, turn by turn, from the commands the host passes on.</summary>
  public sealed class GuestGame : IOnlineGame
  {
    const int TicksPerCall = 12, ConnectWithin = 10000;

    struct Turn { public int Number; public List<Command> Orders; public byte[] State; }

    readonly TcpClient client = new TcpClient();
    readonly IAsyncResult connecting;
    readonly int began = Environment.TickCount;
    readonly string name;
    readonly Queue<Turn> turns = new Queue<Turn>();
    readonly List<string> notices = new List<string>();
    Link link;
    float owed;
    int ticksLeft, turn, lastSent = Environment.TickCount, playedAt = Environment.TickCount;
    /// <summary>The host has gone, but the last turns still have to be played.</summary>
    string closing;

    public World World { get; private set; }
    public int LocalPlayer { get; private set; }
    public bool IsHost => false;
    public string Ended { get; private set; }
    public bool Connected => link != null;
    /// <summary>The line broke but the host may still be playing.</summary>
    public bool CanReturn => World != null && closing == null;
    public MatchMode Mode { get; private set; } = MatchMode.Allied;
    public string Region { get; private set; }
    public List<string> Players { get; private set; } = new List<string>();
    /// <summary>The host, when nothing has come from them for a while.</summary>
    public string Waiting => World != null && !World.Over && Ended == null && !Paused && unchecked(Environment.TickCount - playedAt) > 1500 ? World.Kingdoms[0].Name : null;
    public bool Paused { get; private set; }
    public int Speed { get; private set; } = 1;
    public IList<string> Notices => notices;

    /// <summary>Starts connecting. An address may end in a colon and a port.</summary>
    public GuestGame(string address, string name)
    {
      this.name = Wire.CleanName(name);
      try
      {
        ReadAddress(address, out string host, out int port);
        connecting = client.BeginConnect(host, port, null, null);
      }
      catch (Exception e) when (e is ArgumentException || e is SocketException) { End("That is not an address this game can use."); }
    }

    public static void ReadAddress(string text, out string host, out int port)
    {
      text = (text ?? "").Trim();
      int colon = text.LastIndexOf(':');
      port = Wire.Port;
      host = text;
      if (colon >= 0 && text.IndexOf(':') == colon)
      {
        host = text.Substring(0, colon);
        if (!int.TryParse(text.Substring(colon + 1), out port) || port < 1 || port > 65535) throw new ArgumentException("bad port");
      }
      if (host == "") throw new ArgumentException("no address");
    }

    void End(string why)
    {
      if (Ended != null) return;
      Ended = why;
      if (link != null) link.Close(); else client.Close();
    }

    /// <summary>Reads what has arrived. Call it every frame, also while nothing is being played.</summary>
    public void Poll()
    {
      if (Ended != null || closing != null || link == null && !Connect()) return;
      string broken = link.Broken; // looked at first, so nothing that came before the end is missed
      try { while (Ended == null && closing == null && link.TryReceive(out var message)) Hear(message); }
      catch (Exception e) when (Wire.Garbled(e)) { End("The host sent something this game doesn't understand."); }
      if (Ended != null || closing != null) return;
      if (broken != null) { End(broken); return; }
      if ( unchecked(Environment.TickCount - lastSent) > 1000) Say(Wire.Pack(Note.Alive));
    }

    bool Connect()
    {
      if (!connecting.IsCompleted) { if (unchecked(Environment.TickCount - began) > ConnectWithin) End("Nobody answered at that address."); return false; }
      try { client.EndConnect(connecting); }
      catch (Exception e) when (e is SocketException || e is ObjectDisposedException || e is InvalidOperationException || e is NullReferenceException) { End("Nobody is hosting a game at that address."); return false; }
      link = new Link(client, Wire.FromHost);
      Say(Wire.Pack(Note.Hello, w => { w.Write(Wire.Magic); w.Write(Wire.Version); w.Write(name); }));
      return true;
    }

    void Say(byte[] message) { lastSent = Environment.TickCount; link.Send(message); }

    void Hear(byte[] message)
    {
      var r = Wire.Open(message, out var kind);
      switch (kind)
      {
        case Note.Refuse: End(r.ReadString()); break;
        case Note.Leave: closing = "The host has closed the game."; if (World == null) End(closing); break;
        case Note.Lobby:
          Mode = (MatchMode)r.ReadByte();
          Region = r.ReadString();
          if (Region == "") Region = null;
          Players = new List<string>();
          for (int n = r.ReadByte(); n > 0; n--) Players.Add(Wire.CleanName(r.ReadString()));
          break;
        case Note.Start:
          LocalPlayer = r.ReadByte();
          var setup = Wire.TakeSetup(r);
          Mode = setup.Mode;
          World = new World(setup);
          break;
        case Note.Turn:
          var next = new Turn { Number = r.ReadInt32(), Orders = new List<Command>() };
          for (int n = r.ReadUInt16(); n > 0; n--) next.Orders.Add(Wire.TakeCommand(r));
          turns.Enqueue(next);
          break;
        case Note.State:
          int at = r.ReadInt32();
          turns.Enqueue(new Turn { Number = at, State = r.ReadBytes(r.ReadInt32()) });
          break;
        case Note.Status: Paused = r.ReadBoolean(); Speed = r.ReadByte(); break;
        case Note.Notice: notices.Add(r.ReadString()); break;
      }
    }

    public void Send(Command command) { if (Ended == null && World != null && !World.Over) Say(Wire.Pack(Note.Order, w => Wire.Put(w, command))); }

    public void SetTime(bool paused, int speed) { } // only the host can

    /// <summary>Plays the turns that have arrived at the host's speed, and a little faster when it has fallen behind.</summary>
    public void Advance(float seconds)
    {
      if (World == null || World.Over || Ended != null) return;
      int behind = turns.Count * Wire.TurnTicks + ticksLeft;
      float hurry = 1 + Math.Max(0, behind - Wire.TurnTicks * 2 * Speed) * .05f;
      owed = Math.Min(owed + seconds * Speed * hurry, TicksPerCall * World.TickLength);
      while (owed >= World.TickLength && !World.Over)
      {
        if (ticksLeft == 0 && !NextTurn()) { owed = 0; return; }
        owed -= World.TickLength;
        World.Tick();
        ticksLeft--;
      }
    }

    bool NextTurn()
    {
      while (turns.Count > 0 && turns.Peek().State != null)
      {
        var state = turns.Dequeue();
        var events = World.Events;
        try { World = SaveGame.Read(new MemoryStream(state.State)); }
        catch (Exception e) when (Wire.Garbled(e)) { End("The host sent something this game doesn't understand."); return false; }
        World.Events.AddRange(events);
        turn = state.Number;
      }
      if (turns.Count == 0) { if (closing != null) End(closing); return false; }
      playedAt = Environment.TickCount;
      if (turn > 0 && turn % Wire.CheckEvery == 0) { int at = turn; uint print = World.Fingerprint(); Say(Wire.Pack(Note.Check, w => { w.Write(at); w.Write(print); })); }
      var next = turns.Dequeue();
      turn = next.Number;
      foreach (var c in next.Orders) World.Submit(c);
      ticksLeft = Wire.TurnTicks;
      return true;
    }

    public void Close()
    {
      if (Ended == null && link != null) link.Send(Wire.Pack(Note.Leave));
      End("You left the game.");
    }
  }
}
