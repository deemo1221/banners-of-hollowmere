using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Finds the picture for everything in the game. Pictures come from Resources/Sprites, written by the scripts in tools/unity.</summary>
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
      if (h.Form != BeastForm.None) return h.Form == BeastForm.Panther ? "p_panther" : IsWildshaper(h) ? "p_direbear" : "p_bear";
      string prefix = "h_" + h.Class.Key;
      if (h.Subclass != null) return prefix + (h.Subclass == h.Class.Subclasses[0] ? "_s1" : "_s2");
      if (h.Mutations.Count > 0 && Has(prefix + "_m" + MutationLook(h))) return prefix + "_m" + MutationLook(h);
      // gear shows from tier 2: the starting look is already better than the tier 1 pictures. Gear pictures have no swing of their own
      int tier = Mathf.Max(h.Weapon?.Tier ?? 0, h.Armor?.Tier ?? 0);
      if (tier > 1 && Has(prefix + "_g" + tier)) return prefix + "_g" + tier;
      return prefix + (swinging ? "_atk" : "_base");
    }

    static bool IsWildshaper(Hero h) => h.Subclass != null && h.Subclass.Name == "Wildshaper";

    /// <summary>How wide a hero is drawn. The beasts a Grovekeeper turns into are bigger pictures.</summary>
    public static float HeroSize(Hero h) => h.Form == BeastForm.None ? .33f : h.Form == BeastForm.Panther ? .36f : IsWildshaper(h) ? .46f : .4f;

    /// <summary>Which of the three mutated looks fits a hero: tentacles, shell or scales, whichever it has most of.</summary>
    static int MutationLook(Hero h)
    {
      var count = new int[4];
      foreach (var m in h.Mutations) count[System.Array.IndexOf(Shells, m.Key) >= 0 ? 2 : System.Array.IndexOf(Scales, m.Key) >= 0 ? 3 : 1]++;
      return count[3] > count[1] && count[3] > count[2] ? 3 : count[2] > count[1] ? 2 : 1;
    }
    static readonly string[] Shells = { "shell", "spines", "plates", "maw" }, Scales = { "scales", "ink", "eyes" };

    public static string PetName(Pet p) => "p_" + p.Type.Key;

    public static string MonsterName(MonsterType t, bool swinging) => swinging && Has("m_" + t.Sprite + "_atk") ? "m_" + t.Sprite + "_atk" : "m_" + t.Sprite;

    const int VillagerLooks = 12;
    public static string TownsmanName(Townsman t, bool swinging) => t.Role == TownRole.Villager ? "t_villager" + t.Id % VillagerLooks : (t.Role == TownRole.Guard ? "t_guard" : "t_worker") + (swinging ? "_atk" : "");

    public static string BuildingName(string type, int tier = 1, string faith = null, bool armed = false)
    {
      string name = "b_" + type;
      if (type == "keep" && (faith == null || tier < 3)) return name + tier;
      if (faith != null && Has(name + "_" + faith)) return name + "_" + faith;
      if (GameData.Buildings[type].Shop) return name + tier;
      return armed && Has(name + "A") ? name + "A" : name;
    }

    /// <summary>A decoration can come in up to three looks, such as b_stalls, b_stalls1 and b_stalls2.</summary>
    public static string BuildingName(Building b)
    {
      if (!b.Type.Decoration) return BuildingName(b.Type.Key, b.Type.Shop ? b.Kingdom.ShopTiers[b.Type.Key] : b.Kingdom.KeepTier, b.Kingdom.Faith, b.Armed);
      string name = "b_" + b.Type.Key;
      return b.Id % 3 > 0 && Has(name + b.Id % 3) ? name + b.Id % 3 : name;
    }

    /// <summary>A gnarling village's main building has a picture for each size.</summary>
    public static string LairName(string type, int size) => "l_" + type + (type == "warren" ? size.ToString() : "");

    public static string PlaceName(Place p, float time)
    {
      string name = "place_" + p.Type.Key;
      return p.Used ? name + "_used" : p.Held ? name + "_held" : p.ReadyAt > time ? name + "_rest" : name;
    }
  }
}
