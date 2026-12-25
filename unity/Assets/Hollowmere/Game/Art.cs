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
    static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>(), centered = new Dictionary<string, Sprite>(), partSprites = new Dictionary<string, Sprite>();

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

    /// <summary>A sprite that is placed by its middle and is one unit wide, or null if there is no such picture.</summary>
    public static Sprite Centered(string name)
    {
      if (centered.TryGetValue(name, out var s) && s != null) return s;
      var t = Texture(name);
      return centered[name] = t == null ? null : Middle(t);
    }

    /// <summary>A moving part of a building, placed by the point it is held by and at the same scale as the building.</summary>
    public static Sprite Part(MovingPart p)
    {
      if (partSprites.TryGetValue(p.Picture, out var s) && s != null) return s;
      var t = Texture(p.Picture);
      return partSprites[p.Picture] = t == null ? null : UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(p.Hold.x, 1 - p.Hold.y), PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }

    public static Sprite Middle(Texture2D t) => UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), t.width, 0, SpriteMeshType.FullRect);

    static Sprite Standing(Texture2D t) => UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect);

    public static string HeroName(Hero h, bool swinging)
    {
      // there is no picture of a stag yet, so MapView draws a pale panther
      if (h.Form != BeastForm.None) return h.Form == BeastForm.Panther || h.Form == BeastForm.Stag ? "p_panther" : IsWildshaper(h) ? "p_direbear" : "p_bear";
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
    public static float HeroSize(Hero h) => h.Form == BeastForm.None ? .33f * Growth(h) : h.Form == BeastForm.Stag ? .4f : h.Form == BeastForm.Panther ? .36f : IsWildshaper(h) ? .46f : .4f;

    /// <summary>A Leviathan Spawn gets bigger with every mutation.</summary>
    static float Growth(Hero h) => h.Subclass != null && h.Subclass.Name == "Leviathan Spawn" ? 1 + .05f * Mathf.Min(8, h.Mutations.Count + h.Growths.Count) : 1;

    /// <summary>Which of the three mutated looks fits a hero: tentacles, shell or scales, whichever it has most of.</summary>
    static int MutationLook(Hero h)
    {
      var count = new int[4];
      foreach (var m in h.Mutations) count[System.Array.IndexOf(Shells, m.Key) >= 0 ? 2 : System.Array.IndexOf(Scales, m.Key) >= 0 ? 3 : 1]++;
      return count[3] > count[1] && count[3] > count[2] ? 3 : count[2] > count[1] ? 2 : 1;
    }
    static readonly string[] Shells = { "shell", "spines", "plates", "maw" }, Scales = { "scales", "ink", "eyes" };

    public static string PetName(Pet p)
    {
      switch (p.Type.Key)
      {
        case "decoy": return "h_thief_s2";
        case "alpha": return "p_direwolf";
        case "deathknight": return "p_boneknight";
        default: return "p_" + p.Type.Key;
      }
    }

    /// <summary>How wide a beast or skeleton is drawn. Stronger kinds share a picture with the common ones, only larger.</summary>
    public static float PetSize(Pet p) => p.Type.Key == "decoy" ? .33f : p.Type.SpriteSize * (p.Type.Key == "alpha" ? 1.3f : p.Type.Key == "deathknight" ? 1.25f : 1);

    public static string MonsterName(MonsterType t, bool swinging) => swinging && Has("m_" + t.Sprite + "_atk") ? "m_" + t.Sprite + "_atk" : "m_" + t.Sprite;

    const int VillagerLooks = 12;
    public static string TownsmanName(Townsman t, bool swinging)
    {
      if (t.Role == TownRole.Villager) return "t_villager" + t.Id % VillagerLooks;
      if (t.Role == TownRole.Collector) return "t_collector";
      return (t.Role == TownRole.Guard ? "t_guard" : "t_worker") + (swinging ? "_atk" : "");
    }

    const int TreeLooks = 4;
    public static string TreeName(Region region, int look) => "tree_" + region.Key + look % TreeLooks;

    /// <summary>What is left of a monster.</summary>
    public static string RemainsName(MonsterType t)
    {
      switch (t.Family)
      {
        case "gnar": return "r_goblin";
        case "spider": return "r_spider";
        case "bone": case "ossuary": case "rider": return "r_bones";
        case "wraith": case "fetch": return "r_cloth";
        case "frost": return "r_ice";
        case "imp": return "r_ember";
        case "hulk": case "colossus": return "r_mud";
        default: return "r_beast";
      }
    }

    const int VeteranLevel = 10;
    /// <summary>Marks where a hero fell until there is a graveyard.</summary>
    public static string HeadstoneName(Grave g) => g.Level >= VeteranLevel ? "s_grave_veteran" : "s_grave";

    public static string BountyName(Bounty b) => b.Target == null ? "s_bounty_scout" : "s_bounty";
    public static string ItemName(ItemType i) => "i_" + i.Key;
    /// <summary>The picture a god power leaves on the ground. Not every power has one.</summary>
    public static string PowerName(string power) => "fx_" + power;

    /// <summary>What an attack from afar looks like in the air. All of these pictures point to the right.</summary>
    public static string ShotName(Projectile p)
    {
      if (p.Source is Hero h) return p.Magic ? "shot_magic" : h.Class.Key == "thief" ? "shot_bolt" : "shot_arrow";
      if (p.Source is Lair) return "shot_crude";
      if (!(p.Source is Monster m)) return p.Magic ? "shot_magic" : "shot_arrow";
      if (m.Type.Key == "slinger") return "shot_stone";
      switch (m.Type.Family)
      {
        case "wraith": return "shot_ash";
        case "frost": return "shot_ice";
        case "imp": return "shot_fire";
        case "spider": case "ossuary": return "shot_web";
        default: return p.Magic ? "shot_hex" : "shot_crude";
      }
    }

    static readonly Dictionary<string, Color> trails = new Dictionary<string, Color>
    {
      ["shot_magic"] = Color.white, ["shot_hex"] = Look.Hex("#90f060"), ["shot_ash"] = Look.Hex("#ff8a50"), ["shot_ice"] = Look.Hex("#b0ecff"), ["shot_fire"] = Look.Hex("#ffb040"),
    };
    /// <summary>What a shot sheds in flight, if anything.</summary>
    public static bool ShotTrail(Projectile p, out Color c)
    {
      if (!trails.TryGetValue(ShotName(p), out c)) return false;
      c *= ShotColor(p);
      return true;
    }

    /// <summary>What some creatures shed wherever they go, and how many specks a second. None for most.</summary>
    public static float Shed(Unit u, out Color c)
    {
      c = Color.white;
      if (u is Pet pet) { c = Look.Hex("#90c860"); return pet.Type.Key == "treant" ? .8f : 0; }
      if (!(u is Monster m)) return 0;
      switch (m.Type.Family)
      {
        case "imp": c = Look.Hex("#ff9a40"); return m.Type.Key == "fiend" ? 5 : 2.5f;
        case "wraith": c = Look.Hex("#b0a8a0"); return 3;
        case "frost": c = Look.Hex("#d0f0ff"); return m.Type.Behaviour == "wisp" ? 4 : 1.5f;
        case "hulk": c = Look.Hex("#8ca050"); return 1.2f;
        case "fetch": c = Look.Hex("#c0a0ff"); return 1.5f;
      }
      if (m.Type.Key == "slime" || m.Type.Key == "plague") { c = Look.Hex("#a0d050"); return 1; }
      return 0;
    }

    static readonly Dictionary<string, Color> magic = new Dictionary<string, Color>
    {
      ["hex"] = Look.Hex("#e08aff"), ["tide"] = Look.Hex("#8ad0ff"), ["star"] = Look.Hex("#bcd0ff"), ["stone"] = Look.Hex("#e8c890"), ["grove"] = Look.Hex("#a8ec80"), ["grave"] = Look.Hex("#9cf0c0"),
      ["deep"] = Look.Hex("#6cdccc"), ["void"] = Look.Hex("#b488ff"), ["pallid"] = Look.Hex("#ff9c9c"), ["friar"] = Look.Hex("#ffdc70"),
    };

    /// <summary>The magic of each class has its own colour. Other shots are painted in theirs.</summary>
    public static Color ShotColor(Projectile p) => p.Magic && p.Source is Hero h ? MagicColor(h) : Color.white;
    public static Color MagicColor(Unit u) => u is Hero h && magic.TryGetValue(h.Class.Key, out var c) ? c : u is Hero ? Color.white : new Color(1, .75f, .5f);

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
