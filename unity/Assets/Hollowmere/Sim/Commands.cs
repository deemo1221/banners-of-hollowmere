using System;

namespace Hollowmere.Sim
{
  public enum CommandKind { Build, Recruit, PostBounty, CancelBounty, UpgradeKeep, PostArchers, ChooseFaith, Demolish, SetCollectorLimit }

  /// <summary>Everything a player can do to the game. It is plain data, so it can be sent to another computer later.</summary>
  [Serializable]
  public struct Command
  {
    public CommandKind Kind;
    public int Player;
    /// <summary>Building key or faith key.</summary>
    public string Key;
    /// <summary>The building, monster, lair or bounty it is about.</summary>
    public int Target;
    public float X, Y;
    public int Amount;
  }

  /// <summary>How players share the map.</summary>
  public enum MatchMode
  {
    /// <summary>One player, one kingdom. The only mode the game offers today.</summary>
    Solo,
    /// <summary>Several players run one kingdom together. The rules support it, but nothing connects the players yet.</summary>
    SharedKingdom,
    /// <summary>Each player has a kingdom of their own. Not built yet.</summary>
    RivalKingdoms
  }

  public sealed class MatchSetup
  {
    public int Seed = 1;
    /// <summary>Region key, or null for a random one.</summary>
    public string Region;
    public MatchMode Mode = MatchMode.Solo;
    public int Players = 1;
  }

  /// <summary>Where the screen sends commands and which game it shows. Online play will be another version of this; the rest of the game will not notice.</summary>
  public interface IGameSession
  {
    World World { get; }
    int LocalPlayer { get; }
    void Send(Command command);
    void Advance(float seconds);
  }

  /// <summary>The game running on this PC.</summary>
  public sealed class LocalSession : IGameSession
  {
    const int MaxTicksPerCall = 12;
    float owed;
    public World World { get; }
    public int LocalPlayer => 0;

    public LocalSession(MatchSetup setup) { World = new World(setup); }

    public void Send(Command command)
    {
      command.Player = LocalPlayer;
      World.Submit(command);
    }

    public void Advance(float seconds)
    {
      owed += seconds;
      for (int i = 0; i < MaxTicksPerCall && owed >= World.TickLength; i++) { owed -= World.TickLength; World.Tick(); }
      if (owed > World.TickLength) owed = 0; // a slow PC slows the game down instead of piling up work
    }
  }
}
