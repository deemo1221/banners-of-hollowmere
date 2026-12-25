using System.Collections.Generic;

namespace Hollowmere.Sim
{
  /// <summary>The game's own random numbers. The same seed and the same commands always play out the same way, which tests and online play rely on.</summary>
  public sealed class Rng
  {
    uint state;
    /// <summary>For comparing two games.</summary>
    public uint State => state;

    Rng() { }

    public Rng(int seed)
    {
      state = (uint)seed * 2654435761u ^ 0x9E3779B9u;
      if (state == 0) state = 1;
    }

    /// <summary>From 0 up to but not including 1.</summary>
    public float Value()
    {
      state ^= state << 13;
      state ^= state >> 17;
      state ^= state << 5;
      return (state >> 8) / 16777216f;
    }

    public float Range(float min, float max) => min + Value() * (max - min);
    public int Below(int count) => (int)(Value() * count);
    public bool Chance(float probability) => Value() < probability;
    public T Pick<T>(IReadOnlyList<T> list) => list[Below(list.Count)];
  }
}
