using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Hollowmere.Net;
using Hollowmere.Sim;
using Xunit;

/// <summary>Whole online games between copies of the game on this PC.</summary>
public class OnlineTests : IDisposable
{
  readonly List<IOnlineGame> games = new List<IOnlineGame>();
  readonly List<IDisposable> lines = new List<IDisposable>();
  HostGame host;

  public void Dispose() { foreach (var g in games) g.Close(); foreach (var l in lines) l.Dispose(); }

  HostGame Host() { host = new HostGame("Ann", 0); games.Add(host); return host; }
  GuestGame Join(string name, int port = 0) { var g = new GuestGame("127.0.0.1:" + (port == 0 ? host.Port : port), name); games.Add(g); return g; }

  /// <summary>Goes through frames until something is true. Fails if that takes too long.</summary>
  void Until(Func<bool> done, float frame = 0, int seconds = 20)
  {
    var stop = DateTime.UtcNow.AddSeconds(seconds);
    while (!done())
    {
      Assert.True(DateTime.UtcNow < stop, "took too long: " + string.Join("; ", games.Select(g => g.GetType().Name + " " + g.Ended + " " + g.World?.Time)));
      foreach (var g in games) { g.Poll(); if (frame > 0) g.Advance(frame); g.World?.Events.Clear(); }
      if (frame == 0) Thread.Sleep(1); else Thread.Yield();
    }
  }

  (HostGame, GuestGame) Match(MatchMode mode, int port = 0)
  {
    Host();
    var guest = Join("Bo", port);
    Until(() => host.Players.Count == 2);
    host.Choose(mode, "vale");
    host.Start(5);
    Until(() => guest.World != null);
    return (host, guest);
  }

  /// <summary>Lets the guest catch up with a stopped host, then compares the two.</summary>
  void AssertSame(params GuestGame[] guests)
  {
    host.SetTime(false, 1);
    // guests always play whole turns, so the host stops at the end of one
    Until(() => (int)Math.Round(host.World.Time * 30) % Wire.TurnTicks == 0, World.TickLength);
    host.SetTime(true, 1);
    foreach (var g in guests) Until(() => Math.Abs(g.World.Time - host.World.Time) < .01f, World.TickLength);
    foreach (var g in guests) Assert.Equal(host.World.Fingerprint(), g.World.Fingerprint());
  }

  [Fact]
  public void TheLobbyShowsWhoIsThereAndWhatWillBePlayed()
  {
    Host();
    Assert.False(host.CanStart);
    var a = Join("Bo"); Until(() => host.Players.Count == 2);
    var b = Join("Bo"); Until(() => host.Players.Count == 3);
    host.Choose(MatchMode.Rivals, "frost");
    Until(() => a.Players.Count == 3 && b.Region == "frost" && a.Mode == MatchMode.Rivals);
    Assert.Equal(new[] { "Ann", "Bo", "Bo 2" }, b.Players);
    a.Close();
    Until(() => b.Players.Count == 2);
    Assert.True(host.CanStart);
  }

  [Fact]
  public void AFullOrStartedGameTurnsPeopleAway()
  {
    Host();
    for (int i = 0; i < 3; i++) { Join("P" + i); int n = i + 2; Until(() => host.Players.Count == n); }
    var fifth = Join("Late"); Until(() => fifth.Ended != null);
    Assert.Contains("full", fifth.Ended);
    host.Start(1);
    var sixth = Join("Later"); Until(() => sixth.Ended != null);
    Assert.Contains("already started", sixth.Ended);
  }

  [Theory]
  [InlineData("Ethernet 3 VirtualBox Host-Only Ethernet Adapter", true)]
  [InlineData("vEthernet (WSL) Hyper-V Virtual Ethernet Adapter", true)]
  [InlineData("Wi-Fi Intel(R) Wi-Fi 6 AX200 160MHz", false)]
  [InlineData("Radmin VPN Famatech Radmin VPN Ethernet Adapter", false)]
  public void AddressesNobodyCanReachAreLeftOut(string card, bool hidden) => Assert.Equal(hidden, HostGame.InsideThisPc(card));

  [Fact]
  public void JoiningNobodyFails()
  {
    var spare = new TcpListener(IPAddress.Loopback, 0); spare.Start(); int port = ((IPEndPoint)spare.LocalEndpoint).Port; spare.Stop();
    var g = Join("Bo", port);
    Until(() => g.Ended != null);
    Assert.NotNull(new GuestGame("", "Bo").Ended);
    Assert.NotNull(new GuestGame("1.2.3.4:x", "Bo").Ended);
  }

  [Fact]
  public void AnotherVersionIsTurnedAway()
  {
    Host();
    using (var c = new TcpClient("127.0.0.1", host.Port))
    {
      Put(c, Wire.Pack(Note.Hello, w => { w.Write(Wire.Magic); w.Write(Wire.Version + 1); w.Write("Bo"); }));
      Until(() => c.Available > 5);
      Assert.Single(host.Players);
      var r = new BinaryReader(c.GetStream()); r.ReadInt32();
      Assert.Equal((byte)Note.Refuse, r.ReadByte());
    }
  }

  static void Put(TcpClient c, byte[] m) { c.GetStream().Write(BitConverter.GetBytes(m.Length), 0, 4); c.GetStream().Write(m, 0, m.Length); }

  [Fact]
  public void OrdersReachEveryoneAndTheGamesStayTheSame()
  {
    var (h, g) = Match(MatchMode.Rivals);
    Assert.Equal(1, g.LocalPlayer);
    Until(() => g.World.Time > 1, .033f);
    int before = g.World.Kingdoms[1].CollectorLimit;
    g.Send(new Command { Kind = CommandKind.SetCollectorLimit, Amount = 300, Player = 0 }); // the player is filled in by the host
    h.Send(new Command { Kind = CommandKind.SetCollectorLimit, Amount = 400 });
    Until(() => g.World.Kingdoms[1].CollectorLimit != before && g.World.Kingdoms[0].CollectorLimit == 400 && h.World.Kingdoms[1].CollectorLimit == 300, .033f);
    Until(() => g.World.Time > 120, .2f, 40);
    AssertSame(g);
    Assert.Equal(0, h.Repairs);
  }

  [Fact]
  public void FourPlayersStayTheSame()
  {
    Host();
    var guests = new GuestGame[3];
    for (int i = 0; i < 3; i++) { guests[i] = Join("P" + i); int n = i + 2; Until(() => host.Players.Count == n); }
    host.Start(9);
    Until(() => guests.All(g => g.World != null));
    host.SetTime(false, 3);
    Until(() => guests.All(g => g.World.Time > 60 && g.Speed == 3), .1f, 40);
    AssertSame(guests);
    Assert.Equal(0, host.Repairs);
  }

  [Fact]
  public void APcThatDriftsApartIsPutRight()
  {
    var (h, g) = Match(MatchMode.Allied);
    Until(() => g.World.Time > 2, .033f);
    g.World.Kingdoms[0].Gold += 5;
    Until(() => h.Repairs == 1, .033f);
    Until(() => g.World.Kingdoms[0].Gold == h.World.Kingdoms[0].Gold, .033f);
    Until(() => g.World.Time > 20, .1f);
    AssertSame(g);
    Assert.Equal(1, h.Repairs);
  }

  [Fact]
  public void AGuestWhoLosesTheConnectionCanComeBack()
  {
    var line = new BadLine(Host().Port); lines.Add(line);
    var g = Join("Bo", line.Port);
    Until(() => host.Players.Count == 2);
    host.Choose(MatchMode.Rivals, "vale");
    host.Start(5);
    Until(() => g.World?.Time > 3, .033f);
    line.Cut();
    Until(() => g.Ended != null, .033f);
    Until(() => host.Notices.Count > 0, .033f);
    var back = Join("Bo");
    Until(() => back.World?.Time > host.World.Time - 1, .033f);
    Assert.Equal(1, back.LocalPlayer);
    Until(() => back.World.Time > 15, .1f);
    AssertSame(back);
    Assert.False(host.World.Kingdoms[1].Lost);
  }

  [Theory]
  [InlineData(true)] [InlineData(false)]
  public void ARivalWhoLeavesOrStaysAwayLoses(bool onPurpose)
  {
    var (h, g) = Match(MatchMode.Rivals);
    Until(() => g.World.Time > 1, .033f);
    var line = g;
    if (onPurpose) g.Close(); else { h.ReturnWithin = 0; typeof(Link).GetMethod("Close").Invoke(typeof(GuestGame).GetField("link", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(g), null); }
    Until(() => h.World.Over, .033f);
    Assert.True(h.World.WonBy(h.World.Kingdoms[0]));
  }

  [Fact]
  public void AnAllyWhoLeavesKeepsTheirTown()
  {
    var (h, g) = Match(MatchMode.Allied);
    Until(() => g.World.Time > 1, .033f);
    g.Close();
    Until(() => h.World.Time > 10, .1f);
    Assert.False(h.World.Kingdoms[1].Lost);
  }

  [Fact]
  public void WhenTheHostLeavesGuestsAreTold()
  {
    var (h, g) = Match(MatchMode.Allied);
    h.Close();
    Until(() => g.Ended != null, .033f);
    Assert.Contains("host", g.Ended);
  }

  [Fact]
  public void ASlowUnsteadyLineStillWorks()
  {
    var line = new BadLine(Host().Port, 150, 100); lines.Add(line);
    var g = Join("Bo", line.Port);
    Until(() => host.Players.Count == 2);
    host.Start(5);
    Until(() => g.World != null);
    g.Send(new Command { Kind = CommandKind.SetCollectorLimit, Amount = 300 });
    var last = DateTime.UtcNow;
    Until(() => { var now = DateTime.UtcNow; float dt = (float)(now - last).TotalSeconds; last = now; host.Advance(dt); g.Advance(dt); return g.World.Time > 6; });
    Assert.Equal(300, g.World.Kingdoms[1].CollectorLimit);
    AssertSame(g);
    Assert.Equal(0, host.Repairs);
  }

  [Fact]
  public void EveryoneWaitsForAPcThatCantKeepUp()
  {
    var (h, g) = Match(MatchMode.Allied);
    var stop = DateTime.UtcNow.AddSeconds(3);
    while (h.Waiting == null && DateTime.UtcNow < stop) { h.Poll(); g.Poll(); h.Advance(.2f); }
    Assert.Equal("Bo", h.Waiting);
    float at = h.World.Time;
    h.Advance(.2f);
    Assert.Equal(at, h.World.Time);
    Until(() => h.Waiting == null && h.World.Time > at + 5, .1f);
  }

  [Fact]
  public void NonsenseNeverStopsTheGame()
  {
    var (h, _) = Match(MatchMode.Rivals);
    var random = new Random(4);
    for (int round = 0; round < 40; round++)
    {
      using (var c = new TcpClient("127.0.0.1", h.Port))
      {
        var m = new byte[random.Next(1, 200)]; random.NextBytes(m);
        if (round % 2 == 0) c.GetStream().Write(m, 0, m.Length); else { m[0] = (byte)random.Next(12); Put(c, m); }
        h.Poll();
      }
    }
    var keys = new[] { "", "hall", "keep", "smithy", "tonic", "star", "solarlance", "nonsense" };
    var guest = (GuestGame)games[1];
    float[] numbers = { 0, -5, 1e9f, float.NaN, float.PositiveInfinity, 2000, 900 };
    for (int i = 0; i < 3000; i++)
    {
      guest.Send(new Command { Kind = (CommandKind)random.Next(0, 16), Key = keys[random.Next(keys.Length)], Target = random.Next(-2, 300), X = numbers[random.Next(numbers.Length)], Y = numbers[random.Next(numbers.Length)], Amount = random.Next(-500, 500) });
      if (i % 10 == 0) foreach (var g in games) { g.Poll(); g.Advance(.1f); }
    }
    Until(() => guest.World.Time > 20, .1f);
    AssertSame(guest);
    Assert.False(h.World.Kingdoms[0].Lost);
  }

  /// <summary>A line between two PCs that is slow, uneven, or cut.</summary>
  sealed class BadLine : IDisposable
  {
    readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
    readonly List<TcpClient> ends = new List<TcpClient>();
    public int Port { get; }

    public BadLine(int to, int delay = 0, int jitter = 0)
    {
      listener.Start();
      Port = ((IPEndPoint)listener.LocalEndpoint).Port;
      new Thread(() =>
      {
        try
        {
          var a = listener.AcceptTcpClient(); var b = new TcpClient("127.0.0.1", to);
          lock (ends) { ends.Add(a); ends.Add(b); }
          Pipe(a, b, delay, jitter); Pipe(b, a, delay, jitter);
        }
        catch (SocketException) { }
      }) { IsBackground = true }.Start();
    }

    static void Pipe(TcpClient from, TcpClient to, int delay, int jitter)
    {
      var waiting = new System.Collections.Concurrent.BlockingCollection<(DateTime, byte[])>();
      new Thread(() =>
      {
        try { var buffer = new byte[65536]; for (int n; (n = from.GetStream().Read(buffer, 0, buffer.Length)) > 0;) waiting.Add((DateTime.UtcNow, buffer.Take(n).ToArray())); }
        catch (Exception) { }
        waiting.CompleteAdding();
      }) { IsBackground = true }.Start();
      new Thread(() =>
      {
        var random = new Random(1);
        try
        {
          foreach (var (at, bytes) in waiting.GetConsumingEnumerable())
          {
            var wait = at.AddMilliseconds(delay + random.Next(jitter + 1)) - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) Thread.Sleep(wait);
            to.GetStream().Write(bytes, 0, bytes.Length);
          }
        }
        catch (Exception) { }
        to.Close();
      }) { IsBackground = true }.Start();
    }

    public void Cut() { lock (ends) foreach (var e in ends) e.Close(); }
    public void Dispose() { Cut(); listener.Stop(); }
  }
}
