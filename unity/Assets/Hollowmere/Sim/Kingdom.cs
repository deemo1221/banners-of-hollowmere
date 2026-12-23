using System;
using System.Collections.Generic;

namespace Hollowmere.Sim
{
  /// <summary>One realm: its gold, Keep, faith and what it has explored. A game has one today. Everything a realm owns points back here,
  /// so several players can share one kingdom, or each get their own, without changing the rules.</summary>
  public sealed class Kingdom
  {
    public int Id;
    public int Gold = 1000, Banked, KeepTier = 1, CollectorLimit = 150, HousesAdded, HeroesHired, HeroesFallen;
    public string Faith;
    public Building Keep;
    public bool Lost;
    public float HouseIn = 6, CollectorCheckIn = 2, RevealIn, MeasureIn;
    public readonly List<Respawn> Respawns = new List<Respawn>();
    /// <summary>Every hero hired this game, living or fallen, for the end screen.</summary>
    public readonly List<Hero> Roll = new List<Hero>();
    public readonly byte[] Explored = new byte[Map.Columns * Map.Rows];
    public readonly float[] LastSeen = new float[Map.Columns * Map.Rows];
    /// <summary>Goes up whenever new land is revealed.</summary>
    public int FogVersion;
    /// <summary>Strength at home, the strength wanted at home, and the monster strength attacking the town.</summary>
    public float Defence, DefenceWanted, Attack;

    public Kingdom(int id)
    {
      Id = id;
      for (int i = 0; i < LastSeen.Length; i++) LastSeen[i] = -1e9f;
    }

    public bool Seen(float x, float y) => Explored[Map.Tile(x, y)] == 1;

    public void Reveal(float x, float y, int tiles, float now)
    {
      int cx = (int)(x / Map.TileSize), cy = (int)(y / Map.TileSize);
      for (int j = -tiles; j <= tiles; j++)
        for (int i = -tiles; i <= tiles; i++)
        {
          if (i * i + j * j > tiles * tiles) continue;
          int c = cx + i, r = cy + j;
          if (c < 0 || r < 0 || c >= Map.Columns || r >= Map.Rows) continue;
          int k = r * Map.Columns + c;
          LastSeen[k] = now;
          if (Explored[k] == 0) { Explored[k] = 1; FogVersion++; }
        }
    }
  }

  public struct Respawn { public TownRole Role; public Building Post; public float In; }

  public static class Map
  {
    public const int TileSize = 32, Columns = 180, Rows = 135;
    public const float Width = Columns * TileSize, Height = Rows * TileSize;
    public static int Tile(float x, float y) => Clamp((int)(y / TileSize), 0, Rows - 1) * Columns + Clamp((int)(x / TileSize), 0, Columns - 1);
    public static float ClampX(float x, float edge) => Math.Min(Math.Max(x, edge), Width - edge);
    public static float ClampY(float y, float edge) => Math.Min(Math.Max(y, edge), Height - edge);
    static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v;
  }
}
