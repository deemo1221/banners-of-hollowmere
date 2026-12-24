using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Hollowmere.Sim;

namespace Hollowmere.Net
{
  /// <summary>An address others can join with, and the name Windows gives the network it is on.</summary>
  public struct HostAddress { public string Text, Network; }

  /// <summary>An online game that runs on this PC. It lets others join, collects everyone's commands, and tells every PC which ones to carry out in which turn.</summary>
  public sealed class HostGame : IOnlineGame
  {
    const int MostStrangers = 8, OrdersPerTurn = 40, GuestMayLag = 90;
    /// <summary>How long a rival who lost the connection has to come back, in milliseconds.</summary>
    public int ReturnWithin = 90000;

    sealed class Seat
    {
      public string Name;
      public Link Link;
      public int LostAt, OrdersThisTurn, Turn;
      public bool Gone;
    }

    readonly TcpListener listener;
    readonly List<Link> strangers = new List<Link>();
    readonly List<Seat> seats = new List<Seat>();
    readonly List<Command> orders = new List<Command>();
    readonly Dictionary<int, uint> prints = new Dictionary<int, uint>();
    readonly List<string> notices = new List<string>();
    MatchSetup setup;
    float owed;
    int turn, tick, lastSent = Environment.TickCount, resyncedAt;
    bool resync, closed;

    public World World { get; private set; }
    public int LocalPlayer => 0;
    public bool IsHost => true;
    public string Ended { get; private set; }
    public MatchMode Mode { get; private set; } = MatchMode.Allied;
    /// <summary>Null for a random one.</summary>
    public string Region { get; private set; }
    public int Port { get; }
    /// <summary>How often a PC drifted apart and was put right.</summary>
    public int Repairs { get; private set; }
    public string Waiting { get; private set; }
    public bool Paused { get; private set; }
    public int Speed { get; private set; } = 1;
    public List<string> Players => seats.ConvertAll(s => s.Name);
    public IList<string> Notices => notices;

    /// <summary>Opens the lobby. Throws a SocketException if the port is taken.</summary>
    public HostGame(string name, int port = Wire.Port)
    {
      listener = new TcpListener(IPAddress.Any, port);
      listener.Start();
      Port = ((IPEndPoint)listener.LocalEndpoint).Port;
      seats.Add(new Seat { Name = Wire.CleanName(name) });
    }

    /// <summary>What others on the same network can type to join.</summary>
    public static List<HostAddress> Addresses()
    {
      var found = new List<HostAddress>();
      try
      {
        foreach (var card in NetworkInterface.GetAllNetworkInterfaces())
        {
          if (card.OperationalStatus != OperationalStatus.Up || card.NetworkInterfaceType == NetworkInterfaceType.Loopback || InsideThisPc(card.Name + " " + card.Description)) continue;
          var about = card.GetIPProperties();
          foreach (var a in about.UnicastAddresses)
          {
            if (a.Address.AddressFamily != AddressFamily.InterNetwork || a.Address.ToString().StartsWith("169.254.")) continue;
            // a card with a way out to the internet is the likely one, so it comes first
            found.Insert(about.GatewayAddresses.Count > 0 ? 0 : found.Count, new HostAddress { Text = a.Address.ToString(), Network = Wire.CleanName(card.Name) });
          }
        }
      }
      catch (NetworkInformationException) { }
      return found;
    }

    static readonly string[] VirtualCards = { "VirtualBox", "VMware", "Hyper-V", "vEthernet", "WSL", "Docker" };

    /// <summary>Networks that only connect this PC with virtual machines on it. Nobody else can reach them.</summary>
    public static bool InsideThisPc(string card) => Array.Exists(VirtualCards, v => card.IndexOf(v, StringComparison.OrdinalIgnoreCase) >= 0);

    // ---------- the lobby ----------

    public void Choose(MatchMode mode, string region)
    {
      if (World != null || mode == MatchMode.Solo) return;
      Mode = mode;
      Region = region;
      TellLobby();
    }

    public bool CanStart => World == null && seats.Count >= 2;

    public void Start(int seed)
    {
      if (!CanStart) return;
      setup = new MatchSetup { Seed = seed, Region = Region, Mode = Mode, Players = seats.Count, Names = Players.ToArray() };
      World = new World(setup);
      for (int i = 1; i < seats.Count; i++) { int player = i; seats[i].Link.Send(Wire.Pack(Note.Start, w => { w.Write((byte)player); Wire.Put(w, setup); })); }
    }

    void TellLobby() => Tell(Wire.Pack(Note.Lobby, w =>
    {
      w.Write((byte)Mode); w.Write(Region ?? ""); w.Write((byte)seats.Count);
      foreach (var s in seats) w.Write(s.Name);
    }));

    void Tell(byte[] message)
    {
      lastSent = Environment.TickCount;
      foreach (var s in seats) s.Link?.Send(message);
    }

    void Announce(string text) { notices.Add(text); Tell(Wire.Pack(Note.Notice, w => w.Write(text))); }

    // ---------- who comes and goes ----------

    /// <summary>Reads what has arrived. Call it every frame, also while nothing is being played.</summary>
    public void Poll()
    {
      if (closed) return;
      try { while (listener.Pending()) { var link = new Link(listener.AcceptTcpClient(), Wire.FromGuest); if (strangers.Count >= MostStrangers) link.Close(); else strangers.Add(link); } }
      catch (SocketException) { }
      for (int i = strangers.Count - 1; i >= 0; i--)
      {
        var link = strangers[i];
        bool broken = link.Broken != null;
        if (link.TryReceive(out var message)) { strangers.RemoveAt(i); Greet(link, message); }
        else if (broken) { link.Close(); strangers.RemoveAt(i); }
      }
      for (int i = seats.Count - 1; i > 0; i--) Listen(i);
      if (unchecked(Environment.TickCount - lastSent) > 1000) Tell(Wire.Pack(Note.Alive));
    }

    void Greet(Link link, byte[] message)
    {
      string name;
      try
      {
        var r = Wire.Open(message, out var kind);
        if (kind != Note.Hello || r.ReadString() != Wire.Magic) { link.Close(); return; }
        if (r.ReadInt32() != Wire.Version) { Refuse(link, "You have another version of the game than the host. You both need the same one."); return; }
        name = Wire.CleanName(r.ReadString());
      }
      catch (Exception e) when (Wire.Garbled(e)) { link.Close(); return; }

      if (World != null)
      {
        var seat = seats.Find(s => s.Link == null && !s.Gone && s != seats[0] && s.Name == name);
        if (seat == null) { Refuse(link, "That game has already started. To come back to it, use the name you had."); return; }
        seat.Link = link;
        seat.Turn = turn;
        link.Send(Wire.Pack(Note.Start, w => { w.Write((byte)seats.IndexOf(seat)); Wire.Put(w, setup); }));
        link.Send(StatusNote());
        resync = true; // brings them up to date
        Announce(name + " is back.");
        return;
      }
      if (seats.Count >= MatchSetup.MaxPlayers) { Refuse(link, "That game is full."); return; }
      string free = name;
      for (int n = 2; seats.Exists(s => s.Name == free); n++) free = name.Substring(0, Math.Min(name.Length, Wire.NameLength - 3)) + " " + n;
      seats.Add(new Seat { Name = free, Link = link });
      TellLobby();
    }

    static void Refuse(Link link, string why) { link.Send(Wire.Pack(Note.Refuse, w => w.Write(why))); link.Close(); }

    void Listen(int player)
    {
      var seat = seats[player];
      if (seat.Link != null)
      {
        bool left = false, broken = seat.Link.Broken != null;
        try { while (!left && seat.Link.TryReceive(out var message)) left = Hear(player, seat, message); }
        catch (Exception e) when (Wire.Garbled(e)) { left = true; }
        if (left || broken) Lose(player, seat, left);
      }
      else if (World != null && !seat.Gone && Mode == MatchMode.Rivals && unchecked(Environment.TickCount - seat.LostAt) > ReturnWithin) GiveUp(player, seat);
    }

    /// <summary>True when the guest leaves for good.</summary>
    bool Hear(int player, Seat seat, byte[] message)
    {
      var r = Wire.Open(message, out var kind);
      switch (kind)
      {
        case Note.Leave: return true;
        case Note.Order:
          if (World == null || seat.OrdersThisTurn++ >= OrdersPerTurn) return false;
          var c = Wire.TakeCommand(r);
          c.Player = player; // nobody can order for someone else
          if (c.Kind != CommandKind.Resign && Math.Abs(c.X) < 1e6f && Math.Abs(c.Y) < 1e6f) orders.Add(c);
          return false;
        case Note.Check:
          int at = r.ReadInt32();
          uint print = r.ReadUInt32();
          seat.Turn = Math.Max(seat.Turn, Math.Min(at, turn));
          if (at > resyncedAt && prints.TryGetValue(at, out uint mine) && mine != print) resync = true;
          return false;
        default: return false;
      }
    }

    void Lose(int player, Seat seat, bool onPurpose)
    {
      seat.Link.Close();
      seat.Link = null;
      if (World == null) { seats.RemoveAt(player); TellLobby(); return; }
      seat.LostAt = Environment.TickCount;
      if (onPurpose) { GiveUp(player, seat); return; }
      Announce(seat.Name + " lost the connection. " + (Mode == MatchMode.Rivals ? "Their realm falls unless they are back within " + ReturnWithin / 1000 + " seconds." : "Their town looks after itself until they are back."));
    }

    /// <summary>A rival who leaves loses. An ally's town stays and looks after itself.</summary>
    void GiveUp(int player, Seat seat)
    {
      seat.Gone = true;
      Announce(seat.Name + " has left the game.");
      if (Mode == MatchMode.Rivals) orders.Add(new Command { Kind = CommandKind.Resign, Player = player });
    }

    // ---------- playing ----------

    public void Send(Command command)
    {
      command.Player = LocalPlayer;
      if (command.Kind != CommandKind.Resign) orders.Add(command);
    }

    public void SetTime(bool paused, int speed)
    {
      Paused = paused;
      Speed = Math.Max(1, Math.Min(3, speed));
      Tell(StatusNote());
    }

    byte[] StatusNote() => Wire.Pack(Note.Status, w => { w.Write(Paused); w.Write((byte)Speed); });

    public void Advance(float seconds)
    {
      if (World == null || World.Over || closed || Paused) return;
      owed = Math.Min(owed + seconds * Speed, 12 * World.TickLength); // a slow PC slows the game down instead of piling up work
      while (owed >= World.TickLength && !World.Over)
      {
        if (tick % Wire.TurnTicks == 0 && !NextTurn()) { owed = 0; return; }
        owed -= World.TickLength;
        World.Tick();
        tick++;
      }
    }

    /// <summary>False while everyone has to wait for a guest whose PC can't keep up.</summary>
    bool NextTurn()
    {
      var slow = seats.Find(s => s.Link != null && (turn - s.Turn) * Wire.TurnTicks > GuestMayLag * 2 * Speed + Wire.CheckEvery * Wire.TurnTicks);
      Waiting = slow?.Name;
      if (slow != null) return false;
      if (resync) Resync();
      if (turn % Wire.CheckEvery == 0)
      {
        prints[turn] = World.Fingerprint();
        prints.Remove(turn - Wire.CheckEvery * 40);
      }
      turn++;
      Tell(Wire.Pack(Note.Turn, w => { w.Write(turn); w.Write((ushort)orders.Count); foreach (var c in orders) Wire.Put(w, c); }));
      foreach (var c in orders) World.Submit(c);
      orders.Clear();
      foreach (var s in seats) s.OrdersThisTurn = 0;
      return true;
    }

    /// <summary>Sends everyone the whole game. This PC reads it back too, so that all of them carry on from exactly the same thing.</summary>
    void Resync()
    {
      resync = false;
      Repairs++;
      resyncedAt = turn;
      prints.Clear();
      var bytes = new MemoryStream();
      SaveGame.Write(World, bytes);
      Tell(Wire.Pack(Note.State, w => { w.Write(turn); w.Write((int)bytes.Length); w.Write(bytes.GetBuffer(), 0, (int)bytes.Length); }));
      bytes.Position = 0;
      var events = World.Events;
      World = SaveGame.Read(bytes);
      World.Events.AddRange(events);
    }

    public void Close()
    {
      if (closed) return;
      closed = true;
      Ended = "You closed the game.";
      Tell(Wire.Pack(Note.Leave));
      foreach (var s in seats) s.Link?.Close();
      foreach (var s in strangers) s.Close();
      listener.Stop();
    }
  }
}
