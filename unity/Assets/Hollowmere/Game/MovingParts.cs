using UnityEngine;

namespace Hollowmere.Game
{
  public enum PartKind { Sails, Flag, FlagLeft, Hanging, Eye, Sun, Floating }

  /// <summary>A piece of a building's picture that is a picture of its own, so that it can move.</summary>
  public sealed class MovingPart
  {
    public readonly PartKind Kind;
    public readonly string Picture;
    /// <summary>The point it is held by, in pixels from the left and the top of the whole picture.</summary>
    public readonly float X, Y;
    /// <summary>The same point in the part itself, from 0 to 1 from the left and from the top.</summary>
    public readonly Vector2 Hold;
    public MovingPart(PartKind kind, string picture, float x, float y, float holdX, float holdY) { Kind = kind; Picture = picture; X = x; Y = y; Hold = new Vector2(holdX, holdY); }

    /// <summary>Moves it for this moment. The seed keeps neighbours from moving in step.</summary>
    public void Move(Transform t, float clock, float seed)
    {
      float turn = 0, wide = 1, tall = 1, up = 0;
      switch (Kind)
      {
        case PartKind.Sails:
          turn = clock * -32 + seed * 40;
          break;
        case PartKind.Flag: case PartKind.FlagLeft:
          turn = 7 * Mathf.Sin(clock * 3.6f + seed) + 4 * Mathf.Sin(clock * 7.3f + seed * 2);
          wide = .93f + .09f * Mathf.Sin(clock * 5.1f + seed);
          break;
        case PartKind.Hanging:
          turn = 5 * Mathf.Sin(clock * 1.9f + seed);
          break;
        case PartKind.Eye:
          up = 2.5f * Mathf.Sin(clock * 1.6f + seed);
          float blink = Mathf.Repeat(clock + seed * 1.7f, 5) / .22f; // it closes and opens again every five seconds
          if (blink < 1) tall = 1 - .88f * Mathf.Sin(blink * Mathf.PI);
          break;
        case PartKind.Sun:
          turn = 9 * Mathf.Sin(clock * .8f + seed);
          wide = tall = 1 + .07f * Mathf.Sin(clock * 2.1f + seed);
          break;
        case PartKind.Floating:
          up = 3 * Mathf.Sin(clock * 1.5f + seed);
          turn = 4 * Mathf.Sin(clock * 1.1f + seed * 2);
          break;
      }
      t.localRotation = Quaternion.Euler(0, 0, turn);
      t.localScale = new Vector3(wide, tall, 1);
      t.localPosition += new Vector3(0, up / Art.PixelsPerUnit, 0);
    }
  }

  /// <summary>Which pictures come in parts. The table is written by tools/unity/cut-moving-parts.py.</summary>
  public static partial class MovingParts
  {
    static readonly MovingPart[] None = { };
    public static MovingPart[] Of(string picture) => picture != null && parts.TryGetValue(picture, out var p) ? p : None;
  }
}
