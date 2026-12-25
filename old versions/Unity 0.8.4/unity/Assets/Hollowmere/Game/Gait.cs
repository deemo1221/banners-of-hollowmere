using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>How a body is held at one moment.</summary>
  public struct Pose
  {
    /// <summary>Map pixels off the ground.</summary>
    public float Lift;
    /// <summary>Degrees it leans.</summary>
    public float Turn;
    /// <summary>How much taller it is than usual. It gets narrower by about as much.</summary>
    public float Tall;
  }

  public enum Gait { Walk, Gallop, Scuttle, Stomp, Hop, Float, Ooze, Rattle }

  /// <summary>Every kind of creature has its own way of moving and standing.</summary>
  public static class Gaits
  {
    static readonly Dictionary<string, Gait> byKey = new Dictionary<string, Gait>
    {
      ["slime"] = Gait.Ooze, ["wyrm"] = Gait.Ooze, ["fiend"] = Gait.Stomp, ["brute"] = Gait.Stomp, ["warlord"] = Gait.Stomp, ["knight"] = Gait.Walk,
      ["wolf"] = Gait.Gallop, ["direwolf"] = Gait.Gallop, ["treant"] = Gait.Stomp, ["skel"] = Gait.Rattle, ["skelarch"] = Gait.Rattle,
    };
    static readonly Dictionary<string, Gait> byFamily = new Dictionary<string, Gait>
    {
      ["rat"] = Gait.Scuttle, ["spider"] = Gait.Scuttle, ["ossuary"] = Gait.Scuttle, ["hulk"] = Gait.Stomp, ["colossus"] = Gait.Stomp, ["frost"] = Gait.Stomp,
      ["imp"] = Gait.Hop, ["wraith"] = Gait.Float, ["bone"] = Gait.Rattle, ["hound"] = Gait.Gallop, ["rider"] = Gait.Gallop,
    };

    public static Gait Of(Unit u)
    {
      if (u is Hero h) return h.Form == BeastForm.None ? Gait.Walk : Gait.Gallop;
      if (u is Pet p) return byKey.TryGetValue(p.Type.Key, out var ofPet) ? ofPet : Gait.Walk;
      if (!(u is Monster m)) return Gait.Walk;
      if (m.Type.Behaviour == "wisp") return Gait.Float;
      return byKey.TryGetValue(m.Type.Key, out var g) || byFamily.TryGetValue(m.Type.Family, out g) ? g : Gait.Walk;
    }

    /// <summary>The pose for someone moving or standing. Walked is how long they have been on the move, and the clock never stops.</summary>
    public static Pose At(Gait gait, bool moving, float walked, float clock, int id)
    {
      float beat = walked * 11 + id, idle = clock * 2.4f + id;
      if (gait == Gait.Float) return new Pose { Lift = 5 + 2.5f * Mathf.Sin(clock * 2.6f + id), Turn = moving ? 4 * Mathf.Sin(clock * 1.9f + id) : 0, Tall = .03f * Mathf.Sin(clock * 3.4f + id) };
      if (gait == Gait.Ooze) return new Pose { Tall = moving ? .15f * Mathf.Sin(beat * .7f) : .06f * Mathf.Sin(idle) };
      if (!moving)
        switch (gait)
        {
          case Gait.Stomp: return new Pose { Tall = .03f * Mathf.Sin(idle * .6f) }; // big chests breathe slowly
          case Gait.Scuttle: return new Pose { Turn = Mathf.Sin(idle * .7f) > .92f ? Mathf.Sin(clock * 40) * 1.5f : 0, Tall = .015f * Mathf.Sin(idle) }; // now and then a twitch
          case Gait.Hop: return new Pose { Lift = Mathf.Max(0, Mathf.Sin(idle * 1.5f)) * 1.5f, Tall = .03f * Mathf.Sin(idle * 1.5f) };
          case Gait.Rattle: return new Pose { Turn = Mathf.Sin(idle * .5f) * 1.5f };
          default: return new Pose { Tall = .018f * Mathf.Sin(idle) };
        }
      switch (gait)
      {
        case Gait.Gallop:
          return new Pose { Lift = Mathf.Max(0, Mathf.Cos(beat)) * 3.5f, Turn = Mathf.Sin(beat) * 6, Tall = Mathf.Cos(beat) * .04f };
        case Gait.Scuttle:
          return new Pose { Lift = Mathf.Abs(Mathf.Sin(beat * 2)) * .9f, Turn = Mathf.Sin(beat * 2) * 2, Tall = Mathf.Cos(beat * 2) * .025f };
        case Gait.Stomp:
          float foot = Mathf.Sin(beat * .55f);
          return new Pose { Lift = Mathf.Abs(foot) * 2, Turn = foot * 4, Tall = (Mathf.Abs(foot) - .6f) * .08f };
        case Gait.Hop:
          float hop = Mathf.Abs(Mathf.Sin(beat * .8f));
          return new Pose { Lift = hop * 6, Turn = Mathf.Cos(beat * .8f) * 4, Tall = (hop - .5f) * .15f };
        case Gait.Rattle:
          return new Pose { Lift = Mathf.Abs(Mathf.Sin(beat)) * 1.8f, Turn = Mathf.Sin(beat) * 3 + Mathf.Sin(beat * 4.3f) * 1.4f };
        default:
          float step = Mathf.Sin(beat);
          return new Pose { Lift = Mathf.Abs(step) * 2.2f, Turn = step * 3, Tall = (Mathf.Abs(step) - .5f) * .05f };
      }
    }
  }
}
