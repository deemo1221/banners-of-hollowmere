using System;

namespace Hollowmere.Sim
{
  public enum CommandKind { Build, Recruit, PostBounty, CancelBounty, UpgradeKeep, PostArchers, ChooseFaith, Demolish, SetCollectorLimit, Research, UpgradeShop, UpgradeTemple, CastPower, Resign }

  /// <summary>Everything a player can do to the game. It is plain data, so it can be sent to another computer.</summary>
  [Serializable]
  public struct Command
  {
    public CommandKind Kind;
    public int Player;
    /// <summary>Building, faith, item or god power key.</summary>
    public string Key;
    /// <summary>The building, monster, lair or bounty it is about.</summary>
    public int Target;
    public float X, Y;
    public int Amount;
  }

  /// <summary>Who is on the map and how the game is won. Players never share a kingdom.</summary>
  public enum MatchMode
  {
    /// <summary>One player, one kingdom. </summary>
    Solo,
    /// <summary>Every player has a kingdom of their own, on the same side. They win together by destroying every lair.</summary>
    Allied,
    /// <summary>Every player has a kingdom of their own. Destroying the other players' Keeps wins.</summary>
    Rivals
  }

  public sealed class MatchSetup
  {
    /// <summary>The most players a multiplayer game offers. It can be raised up to PlayerCeiling.</summary>
    public const int MaxPlayers = 4;
    /// <summary>The most the game is designed for: nothing in the rules may assume fewer.</summary>
    public const int PlayerCeiling = 8;

    public int Seed = 1;
    /// <summary>Region key, or null for a random one.</summary>
    public string Region;
    public MatchMode Mode = MatchMode.Solo;
    public int Players = 1;
    /// <summary>What each player calls themselves. May be shorter than the number of players.</summary>
    public string[] Names = new string[0];

    public string NameOf(int player) => Mode == MatchMode.Solo ? "Hollowmere" : player < Names.Length && !string.IsNullOrWhiteSpace(Names[player]) ? Names[player] : "Player " + (player + 1);

    /// <summary>Throws if this is not a game that can be played.</summary>
    public void Check()
    {
      if (Mode == MatchMode.Solo && Players != 1) throw new ArgumentException("A solo game has exactly one player.");
      if (Mode == MatchMode.Solo) return;
      if (Players < 2 || Players > MaxPlayers) throw new ArgumentException("A multiplayer game has 2 to " + MaxPlayers + " players.");
    }
  }

  /// <summary>Where the screen sends commands and which game it shows. The rest of the game does not notice whether it is played online.</summary>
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
    /// <summary>Carries on with a saved game.</summary>
    public LocalSession(World world) { World = world; }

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
