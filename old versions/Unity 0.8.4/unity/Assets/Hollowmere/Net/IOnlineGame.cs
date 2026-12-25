using System.Collections.Generic;
using Hollowmere.Sim;

namespace Hollowmere.Net
{
  /// <summary>A game with other people, from the lobby to the end. World is null until the match starts, and is replaced by another one when a PC had to be put right.</summary>
  public interface IOnlineGame : IGameSession
  {
    bool IsHost { get; }
    /// <summary>In player order. The host is first.</summary>
    List<string> Players { get; }
    MatchMode Mode { get; }
    /// <summary>Region key, or null for a random one.</summary>
    string Region { get; }
    bool Paused { get; }
    int Speed { get; }
    /// <summary>Who everybody is waiting for, or null.</summary>
    string Waiting { get; }
    /// <summary>Why the game is over for this PC, or null. Playing to the end of a match does not count.</summary>
    string Ended { get; }
    /// <summary>Lines for the message log about players coming and going. The screen empties it.</summary>
    IList<string> Notices { get; }
    void Poll();
    /// <summary>Only the host decides about time.</summary>
    void SetTime(bool paused, int speed);
    void Close();
  }
}
