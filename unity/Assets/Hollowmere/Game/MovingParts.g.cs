// Written by tools/unity/cut-moving-parts.py. Do not edit.
using System.Collections.Generic;

namespace Hollowmere.Game
{
  public static partial class MovingParts
  {
    static readonly Dictionary<string, MovingPart[]> parts = new Dictionary<string, MovingPart[]>
    {
      ["b_mill"] = new[] { new MovingPart(PartKind.Sails, "b_mill_sails", 101.7f, 102.5f, .5f, .5f) },
      ["b_keep1"] = new[] { new MovingPart(PartKind.Flag, "b_keep1_part0", 120f, 14f, 0f, 0.5f) },
      ["b_keep2"] = new[] { new MovingPart(PartKind.Flag, "b_keep2_part0", 83f, 9f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep2_part1", 202f, 9f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep2_part2", 26f, 65.5f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep2_part3", 260f, 66.5f, 0f, 0.5f) },
      ["b_keep3"] = new[] { new MovingPart(PartKind.Flag, "b_keep3_part0", 145f, 11f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep3_part1", 87f, 63.5f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep3_part2", 206f, 63.5f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep3_part3", 24f, 125f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_keep3_part4", 266f, 124f, 0f, 0.5f) },
      ["b_keep_earth"] = new[] { new MovingPart(PartKind.Flag, "b_keep_earth_part0", 107f, 15f, 0f, 0.5f) },
      ["b_keep_old"] = new[] { new MovingPart(PartKind.Eye, "b_keep_old_part0", 115f, 17.5f, 0.5f, 0.5f) },
      ["b_keep_star"] = new[] { new MovingPart(PartKind.Sun, "b_keep_star_part0", 104f, 17f, 0.5f, 0.5f) },
      ["b_market3"] = new[] { new MovingPart(PartKind.Flag, "b_market3_part0", 213f, 17.5f, 0f, 0.5f) },
      ["b_market_old"] = new[] { new MovingPart(PartKind.Eye, "b_market_old_part0", 110f, 19f, 0.5f, 0.5f) },
      ["b_guildhall"] = new[] { new MovingPart(PartKind.Flag, "b_guildhall_part0", 105f, 11.5f, 0f, 0.5f) },
      ["b_guildhall_earth"] = new[] { new MovingPart(PartKind.Flag, "b_guildhall_earth_part0", 105f, 11f, 0f, 0.5f) },
      ["b_guildhall_star"] = new[] { new MovingPart(PartKind.Sun, "b_guildhall_star_part0", 103.5f, 14f, 0.5f, 0.5f) },
      ["b_hall"] = new[] { new MovingPart(PartKind.Flag, "b_hall_part0", 200f, 25.5f, 0f, 0.5f) },
      ["b_hall_old"] = new[] { new MovingPart(PartKind.Flag, "b_hall_old_part0", 29f, 34f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_hall_old_part1", 201f, 31f, 0f, 0.5f) },
      ["b_hall_star"] = new[] { new MovingPart(PartKind.Flag, "b_hall_star_part0", 20f, 35.5f, 0f, 0.5f), new MovingPart(PartKind.Flag, "b_hall_star_part1", 192f, 32.5f, 0f, 0.5f) },
      ["b_house_star"] = new[] { new MovingPart(PartKind.Sun, "b_house_star_part0", 48f, 23f, 0.5f, 0.5f) },
      ["b_smithy_star"] = new[] { new MovingPart(PartKind.Sun, "b_smithy_star_part0", 135f, 18f, 0.5f, 0.5f) },
      ["b_tavern_star"] = new[] { new MovingPart(PartKind.Floating, "b_tavern_star_part0", 169f, 14.5f, 0.5f, 0.5f) },
      ["b_lodge_star"] = new[] { new MovingPart(PartKind.Floating, "b_lodge_star_part0", 98.5f, 16f, 0.5f, 0.5f) },
      ["b_lodge_old"] = new[] { new MovingPart(PartKind.Eye, "b_lodge_old_part0", 112f, 17f, 0.5f, 0.5f) },
      ["b_magic_star"] = new[] { new MovingPart(PartKind.Floating, "b_magic_star_part0", 92f, 18.5f, 0.5f, 0.5f) },
      ["b_magic_old"] = new[] { new MovingPart(PartKind.Eye, "b_magic_old_part0", 94.5f, 18f, 0.5f, 0.5f) },
      ["b_tidetemple"] = new[] { new MovingPart(PartKind.Floating, "b_tidetemple_part0", 108.5f, 19f, 0.5f, 0.5f) },
      ["b_tower_old"] = new[] { new MovingPart(PartKind.Eye, "b_tower_old_part0", 74f, 18.5f, 0.5f, 0.5f) },
      ["b_tower_star"] = new[] { new MovingPart(PartKind.Floating, "b_tower_star_part0", 50.5f, 9f, 0.5f, 0.5f) },
      ["b_shrine_star"] = new[] { new MovingPart(PartKind.Sun, "b_shrine_star_part0", 80f, 26f, 0.5f, 0.5f) },
      ["b_spire_earth"] = new[] { new MovingPart(PartKind.Flag, "b_spire_earth_part0", 34f, 14f, 0f, 0.5f) },
      ["b_spire_old"] = new[] { new MovingPart(PartKind.Eye, "b_spire_old_part0", 53f, 16.5f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_old_part1", 10f, 77.5f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_old_part2", 97f, 77.5f, 0.5f, 0.5f) },
      ["b_spire_star"] = new[] { new MovingPart(PartKind.Sun, "b_spire_star_part0", 53.5f, 14.5f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_star_part1", 22f, 48f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_star_part2", 81.5f, 49f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_star_part3", 10f, 84.5f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_spire_star_part4", 95f, 84.5f, 0.5f, 0.5f) },
      ["b_voidspire"] = new[] { new MovingPart(PartKind.Floating, "b_voidspire_part0", 51f, 101.5f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_voidspire_part1", 40.5f, 131f, 0.5f, 0.5f), new MovingPart(PartKind.Floating, "b_voidspire_part2", 148f, 132.5f, 0.5f, 0.5f) },
      ["l_gtower"] = new[] { new MovingPart(PartKind.Flag, "l_gtower_part0", 169f, 49f, 0f, 0.5f) },
      ["l_warren2"] = new[] { new MovingPart(PartKind.Flag, "l_warren2_part0", 218f, 16.5f, 0f, 0.5f) },
      ["l_warren3"] = new[] { new MovingPart(PartKind.Flag, "l_warren3_part0", 215f, 17f, 0f, 0.5f) },
      ["l_warren5"] = new[] { new MovingPart(PartKind.FlagLeft, "l_warren5_part0", 112f, 78f, 1f, 0.5f), new MovingPart(PartKind.Flag, "l_warren5_part1", 307f, 78f, 0f, 0.5f) },
      ["place_hamlet"] = new[] { new MovingPart(PartKind.Hanging, "place_hamlet_part0", 156.5f, 35f, 0.5f, 0f) },
    };
  }
}
