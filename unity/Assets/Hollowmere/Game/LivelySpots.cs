using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum SpotKind { Smoke, Fire, Sparkle }

  /// <summary>A part of a building's picture that moves: a chimney, a flame or something magic.</summary>
  public readonly struct LivelySpot
  {
    public readonly SpotKind Kind;
    /// <summary>Where it is in the picture, from 0 to 1 from the left and from the top.</summary>
    public readonly float X, Y;
    public readonly Color Color;
    public LivelySpot(SpotKind kind, float x, float y, Color color) { Kind = kind; X = x; Y = y; Color = color; }
  }

  /// <summary>Where smoke, flames and sparkles go in the pictures of buildings, places and lairs.</summary>
  public static class LivelySpots
  {
    static readonly LivelySpot[] None = { };
    static readonly Color Purple = Look.Hex("#c48aff"), Gold = Look.Hex("#ffe08a"), Silver = Look.Hex("#d8ecff"), Green = Look.Hex("#8affb0"), Blue = Look.Hex("#80e4ff"), Paper = Look.Hex("#fff2d0");

    static readonly Dictionary<string, LivelySpot[]> spots = new Dictionary<string, LivelySpot[]>
    {
      ["b_bakery"] = new[] { Smoke(.71f, .26f), Fire(.68f, .67f) },
      ["b_house"] = new[] { Smoke(.62f, .22f) }, ["b_house_earth"] = new[] { Smoke(.665f, .03f) }, ["b_house_old"] = new[] { Smoke(.69f, .03f) }, ["b_house_star"] = new[] { Smoke(.67f, .03f) },
      ["b_tavern"] = new[] { Smoke(.69f, .1f) }, ["b_tavern_earth"] = new[] { Smoke(.69f, .1f) }, ["b_tavern_old"] = new[] { Smoke(.675f, .1f) }, ["b_tavern_star"] = new[] { Smoke(.69f, .16f), Sparkle(.7f, .08f, Gold) },
      ["b_smithy1"] = new[] { Smoke(.62f, .23f), Fire(.55f, .7f) }, ["b_smithy2"] = new[] { Smoke(.27f, .29f), Smoke(.61f, .23f), Fire(.4f, .74f) }, ["b_smithy3"] = new[] { Smoke(.27f, .27f), Smoke(.63f, .17f), Fire(.37f, .76f) },
      ["b_smithy_earth"] = new[] { Smoke(.68f, .23f), Fire(.74f, .78f) }, ["b_smithy_old"] = new[] { Smoke(.69f, .21f), Fire(.74f, .73f) }, ["b_smithy_star"] = new[] { Fire(.74f, .74f), Sparkle(.68f, .1f, Gold) },
      ["b_lodge"] = new[] { Smoke(.33f, .08f) }, ["b_lodge_earth"] = new[] { Smoke(.7f, .09f) }, ["b_lodge_old"] = new[] { Smoke(.675f, .13f) }, ["b_lodge_star"] = new[] { Smoke(.67f, .12f), Sparkle(.46f, .1f, Gold) },
      ["b_thief"] = new[] { Smoke(.345f, .03f) }, ["b_hall"] = new[] { Fire(.945f, .6f) },
      ["b_magic1"] = new[] { Smoke(.7f, .1f), Sparkle(.55f, .82f, Blue) }, ["b_magic2"] = new[] { Smoke(.655f, .28f), Sparkle(.5f, .82f, Purple) }, ["b_magic3"] = new[] { Sparkle(.44f, .25f, Purple), Sparkle(.68f, .2f, Purple) },
      ["b_magic_old"] = new[] { Sparkle(.5f, .09f, Purple) }, ["b_magic_star"] = new[] { Sparkle(.5f, .1f, Gold) }, ["b_guildhall_star"] = new[] { Sparkle(.345f, .07f, Gold) },
      ["b_friary"] = new[] { Sparkle(.255f, .09f, Gold) }, ["b_tidetemple"] = new[] { Sparkle(.49f, .1f, Silver) }, ["b_observatory"] = new[] { Sparkle(.8f, .08f, Silver) },
      ["b_earthhall"] = new[] { Fire(.1f, .49f), Fire(.445f, .65f), Fire(.835f, .46f) }, ["b_grove"] = new[] { Sparkle(.5f, .7f, Green) }, ["b_ossuary"] = new[] { Fire(.13f, .62f), Fire(.4f, .72f) },
      ["b_drowned"] = new[] { Sparkle(.4f, .7f, Green), Sparkle(.66f, .65f, Green) }, ["b_voidspire"] = new[] { Sparkle(.47f, .19f, Purple) }, ["b_spire"] = new[] { Sparkle(.31f, .13f, Purple) }, ["b_shrine"] = new[] { Sparkle(.53f, .65f, Blue) },
      ["place_hamlet"] = new[] { Smoke(.265f, .21f), Smoke(.765f, .26f) }, ["place_hamlet_held"] = new[] { Smoke(.36f, .22f), Smoke(.78f, .28f), Fire(.34f, .36f), Fire(.75f, .42f), Fire(.15f, .57f) },
      ["place_ruin"] = new[] { Sparkle(.66f, .7f, Gold), Sparkle(.68f, .35f, Gold) }, ["place_library"] = new[] { Sparkle(.6f, .4f, Paper), Fire(.355f, .73f) }, ["place_hoard"] = new[] { Sparkle(.6f, .72f, Gold) },
      ["place_shrine"] = new[] { Sparkle(.49f, .37f, Blue), Fire(.29f, .54f), Fire(.72f, .55f), Fire(.64f, .64f) },
      ["l_cairn"] = new[] { Smoke(.51f, .24f), Fire(.67f, .7f), Fire(.33f, .73f) }, ["l_rift"] = new[] { Smoke(.55f, .3f), Fire(.5f, .58f), Fire(.65f, .6f) }, ["l_spire"] = new[] { Sparkle(.5f, .3f, Silver), Sparkle(.4f, .7f, Silver) },
      ["l_gtotem"] = new[] { Fire(.69f, .8f) }, ["l_warren3"] = new[] { Fire(.37f, .77f), Fire(.63f, .77f) },
    };

    public static LivelySpot[] Of(string picture) => picture != null && spots.TryGetValue(picture, out var s) ? s : None;

    static LivelySpot Smoke(float x, float y) => new LivelySpot(SpotKind.Smoke, x, y, Color.white);
    static LivelySpot Fire(float x, float y) => new LivelySpot(SpotKind.Fire, x, y, Color.white);
    static LivelySpot Sparkle(float x, float y, Color color) => new LivelySpot(SpotKind.Sparkle, x, y, color);
  }
}
