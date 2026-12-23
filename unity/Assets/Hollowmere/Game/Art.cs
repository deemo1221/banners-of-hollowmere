using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Finds the picture for everything in the game. Pictures come from Resources/Sprites, written by tools/unity/export-sprites.py.</summary>
  public static class Art
  {
    /// <summary>Map pixels per Unity unit. The rules measure in map pixels with y pointing down.</summary>
    public const float PixelsPerUnit = 32;

    static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    public static Texture2D Texture(string name)
    {
      if (!textures.TryGetValue(name, out var t)) textures[name] = t = Resources.Load<Texture2D>("Sprites/" + name);
      return t;
    }

    static bool Has(string name) => Texture(name) != null;

    /// <summary>A sprite that stands on its bottom edge and is one unit high per texture pixel height, so views can scale it to any size.</summary>
    public static Sprite Sprite(string name)
    {
      if (sprites.TryGetValue(name, out var s) && s != null) return s;
      var t = Texture(name);
      return sprites[name] = t == null ? null : Standing(t);
    }

    public static Sprite Standing(Texture2D t) => UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect);

    public static string HeroName(Hero h, bool swinging)
    {
      string prefix = "h_" + h.Class.Key;
      if (h.Subclass != null) return prefix + (h.Subclass == h.Class.Subclasses[0] ? "_s1" : "_s2");
      // gear shows from tier 2: the starting look is already better than the tier 1 pictures. Gear pictures have no swing of their own
      int tier = Mathf.Max(h.Weapon?.Tier ?? 0, h.Armor?.Tier ?? 0);
      if (tier > 1 && Has(prefix + "_g" + tier)) return prefix + "_g" + tier;
      return prefix + (swinging ? "_atk" : "_base");
    }

    public static string MonsterName(MonsterType t, bool swinging) => swinging && Has("m_" + t.Sprite + "_atk") ? "m_" + t.Sprite + "_atk" : "m_" + t.Sprite;

    public static string TownsmanName(Townsman t, bool swinging) => (t.Role == TownRole.Guard ? "t_guard" : "t_worker") + (swinging ? "_atk" : "");

    public static string BuildingName(string type, int tier = 1, string faith = null, bool armed = false)
    {
      string name = "b_" + type;
      if (type == "keep" && (faith == null || tier < 3)) return name + tier;
      if (faith != null && Has(name + "_" + faith)) return name + "_" + faith;
      if (GameData.Buildings[type].Shop) return name + tier;
      return armed && Has(name + "A") ? name + "A" : name;
    }

    /// <summary>Gnarling camps look bigger the more goblins live there.</summary>
    public static string LairName(string type, int size = 1) => "l_" + type + (type == "warren" ? Mathf.Clamp(size, 1, 5).ToString() : "");
  }
}
