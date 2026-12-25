using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum SpotKind { Smoke, Fire, Sparkle, Mist }

  /// <summary>A part of a building's picture that moves: a chimney, a flame, something magic or creeping mist.</summary>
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
    static readonly Color Purple = Look.Hex("#c48aff"), Gold = Look.Hex("#ffe08a"), Silver = Look.Hex("#d8ecff"), Green = Look.Hex("#8affb0"), Blue = Look.Hex("#80e4ff"), Paper = Look.Hex("#fff2d0"), Bone = Look.Hex("#d4dcd8"), Sewer = Look.Hex("#a8c070"), Bog = Look.Hex("#b8d060");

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
      ["b_keep_old"] = new[] { Sparkle(0.47f, 0.1f, Purple) },
      ["b_keep_star"] = new[] { Sparkle(0.46f, 0.08f, Gold) },
      ["b_market1"] = new[] { Sparkle(0.45f, 0.55f, Gold) },
      ["b_market2"] = new[] { Sparkle(0.5f, 0.7f, Gold) },
      ["b_market3"] = new[] { Sparkle(0.33f, 0.45f, Gold) },
      ["b_market_old"] = new[] { Sparkle(0.19f, 0.72f, Purple), Sparkle(0.77f, 0.72f, Purple) },
      ["b_market_star"] = new[] { Fire(0.07f, 0.44f), Fire(0.93f, 0.45f), Fire(0.58f, 0.65f) },
      ["b_towerA"] = new[] { Fire(0.165f, 0.11f), Fire(0.65f, 0.1f), Fire(0.18f, 0.59f), Fire(0.35f, 0.63f) },
      ["b_tower_old"] = new[] { Sparkle(0.59f, 0.6f, Purple) },
      ["b_tower_star"] = new[] { Sparkle(0.37f, 0.06f, Gold) },
      ["b_statue"] = new[] { Fire(0.32f, 0.51f), Fire(0.725f, 0.51f), Fire(0.215f, 0.71f), Fire(0.86f, 0.7f) },
      ["b_statue_star"] = new[] { Sparkle(0.49f, 0.14f, Gold) },
      ["b_hall_old"] = new[] { Sparkle(0.27f, 0.42f, Purple) },
      ["b_guildhall_old"] = new[] { Sparkle(0.675f, 0.42f, Purple) },
      ["b_spire_old"] = new[] { Sparkle(0.36f, 0.5f, Purple) },
      ["b_spire_star"] = new[] { Fire(0.31f, 0.5f), Fire(0.48f, 0.5f) },
      ["b_shrine_earth"] = new[] { Sparkle(0.4f, 0.4f, Gold) },
      ["b_shrine_old"] = new[] { Sparkle(0.44f, 0.37f, Purple) },
      ["b_shrine_star"] = new[] { Sparkle(0.45f, 0.46f, Blue), Sparkle(0.42f, 0.16f, Gold) },
      ["b_magic_earth"] = new[] { Fire(0.075f, 0.57f) },
      ["b_pallid"] = new[] { Mist(0.5f, 0.95f, Bone) },
      ["l_den"] = new[] { Fire(0.52f, 0.6f) },
      ["l_ghut"] = new[] { Smoke(.57f, .24f), Fire(0.77f, 0.82f) },
      ["l_grate"] = new[] { Mist(0.5f, 0.5f, Sewer) },
      ["l_grave"] = new[] { Mist(0.5f, 0.75f, Bone), Mist(0.3f, 0.85f, Bone) },
      ["l_hgrave"] = new[] { Mist(0.5f, 0.6f, Bone) },
      ["l_mire"] = new[] { Mist(0.45f, 0.55f, Sewer), Sparkle(0.4f, 0.6f, Bog) },
      ["l_nest"] = new[] { Mist(0.5f, 0.6f, Bone) },
      ["l_gtower"] = new[] { Fire(0.08f, 0.65f) },
      ["l_warren1"] = new[] { Fire(0.285f, 0.72f) },
      ["l_warren2"] = new[] { Fire(0.53f, 0.85f) },
      ["l_warren4"] = new[] { Fire(0.36f, 0.7f), Fire(0.64f, 0.7f) },
      ["l_warren5"] = new[] { Fire(0.33f, 0.78f), Fire(0.665f, 0.77f), Fire(0.4f, 0.84f), Fire(0.595f, 0.84f) },
      ["l_gtotem"] = new[] { Fire(.69f, .8f) }, ["l_warren3"] = new[] { Fire(.37f, .77f), Fire(.63f, .77f) },
    };

    public static LivelySpot[] Of(string picture) => picture != null && spots.TryGetValue(picture, out var s) ? s : None;

    static LivelySpot Smoke(float x, float y) => new LivelySpot(SpotKind.Smoke, x, y, Color.white);
    static LivelySpot Fire(float x, float y) => new LivelySpot(SpotKind.Fire, x, y, Color.white);
    static LivelySpot Mist(float x, float y, Color color) => new LivelySpot(SpotKind.Mist, x, y, color);
    static LivelySpot Sparkle(float x, float y, Color color) => new LivelySpot(SpotKind.Sparkle, x, y, color);
  }
}
