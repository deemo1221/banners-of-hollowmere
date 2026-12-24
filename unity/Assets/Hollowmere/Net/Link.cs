using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace Hollowmere.Net
{
  /// <summary>A connection to one other PC. It sends and receives whole messages on threads of its own, so a slow line never holds up the game.</summary>
  public sealed class Link
  {
    const int MostWaiting = 4000;
    public const int SilenceAllowed = 15000;

    readonly TcpClient client;
    readonly int mostBytes;
    readonly ConcurrentQueue<byte[]> arrived = new ConcurrentQueue<byte[]>();
    readonly BlockingCollection<byte[]> leaving = new BlockingCollection<byte[]>(MostWaiting);
    readonly Thread receiving;
    volatile string broken;
    volatile int lastHeard = Environment.TickCount;
    int closed;

    /// <summary>Why the connection ended, or null while it stands.</summary>
    public string Broken => broken ?? (unchecked(Environment.TickCount - lastHeard) > SilenceAllowed ? "The connection was lost." : null);

    /// <summary>Messages longer than mostBytes end the connection, so nobody can fill this PC's memory.</summary>
    public Link(TcpClient client, int mostBytes)
    {
      this.client = client;
      this.mostBytes = mostBytes;
      client.NoDelay = true;
      client.SendTimeout = SilenceAllowed;
      receiving = new Thread(Receive) { IsBackground = true, Name = "Hollowmere receive" };
      receiving.Start();
      new Thread(SendAll) { IsBackground = true, Name = "Hollowmere send" }.Start();
    }

    public void Send(byte[] message)
    {
      if (closed != 0 || leaving.IsAddingCompleted) return;
      try { if (!leaving.TryAdd(message)) Break("The connection is too slow."); }
      catch (InvalidOperationException) { } // closed in the meantime
    }

    public bool TryReceive(out byte[] message) => arrived.TryDequeue(out message);

    void Receive()
    {
      try
      {
        var from = new BinaryReader(new BufferedStream(client.GetStream()));
        while (true) // also after hanging up, until the other side has done the same
        {
          int length = from.ReadInt32();
          if (length <= 0 || length > mostBytes) throw new InvalidDataException();
          var message = from.ReadBytes(length);
          if (message.Length < length) throw new EndOfStreamException();
          lastHeard = Environment.TickCount;
          if (closed != 0) continue;
          if (arrived.Count > MostWaiting) throw new InvalidDataException();
          arrived.Enqueue(message);
        }
      }
      catch (Exception) { Break("The connection was lost."); } // whatever it was, it must not take the game down
    }

    void SendAll()
    {
      try
      {
        var to = client.GetStream();
        foreach (var message in leaving.GetConsumingEnumerable())
        {
          to.Write(BitConverter.GetBytes(message.Length), 0, 4);
          to.Write(message, 0, message.Length);
        }
        // closing with something still unread would throw away what was just sent
        client.Client.Shutdown(SocketShutdown.Send);
        receiving.Join(1000);
      }
      catch (Exception) { Break("The connection was lost."); }
      finally { client.Close(); }
    }

    void Break(string why) { if (broken == null) broken = why; Close(); }

    /// <summary>Sends what is still waiting, then hangs up.</summary>
    public void Close()
    {
      if (Interlocked.Exchange(ref closed, 1) == 0) leaving.CompleteAdding();
    }
  }
}
