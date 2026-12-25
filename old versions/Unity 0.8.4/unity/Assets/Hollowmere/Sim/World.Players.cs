using System;

namespace Hollowmere.Sim
{
  // What players can do. Every command is checked here, whoever sent it.
  public sealed partial class World
  {
    public const int ArchersCost = 120, HeroesPerGuild = 4;
    public const float TrainingTime = 20;
    static readonly int[] KeepCost = { 0, 0, 500, 1000 };
    static readonly float[] KeepWork = { 0, 0, 80, 120 };

    public static int KeepUpgradeCost(int tier) => tier < KeepCost.Length ? KeepCost[tier] : 0;

    /// <summary>What a player can place. Houses and taverns go up by themselves.</summary>
    public static bool Available(BuildingType t) => t.Hero != null || t.Shop || t.Key == "tower" || t.Key == "shrine" || t.Key == "guildhall" || t.Key == "statue";

    void Apply(Command c)
    {
      if (c.Player < 0 || c.Player >= Kingdoms.Count) return;
      var k = Kingdoms[c.Player];
      if (k.Lost) return;
      switch (c.Kind)
      {
        case CommandKind.Build: Build(k, c.Key, c.X, c.Y); break;
        case CommandKind.Recruit: Recruit(k, Own(k, c.Target)); break;
        case CommandKind.PostBounty: PostBounty(k, c); break;
        case CommandKind.CancelBounty: CancelBounty(k, c.Target); break;
        case CommandKind.UpgradeKeep: UpgradeKeep(k); break;
        case CommandKind.PostArchers: PostArchers(k, Own(k, c.Target)); break;
        case CommandKind.ChooseFaith: ChooseFaith(k, c.Key); break;
        case CommandKind.Demolish: Demolish(k, Own(k, c.Target)); break;
        case CommandKind.Research: StartResearch(k, c.Key); break;
        case CommandKind.UpgradeShop: UpgradeShop(k, Own(k, c.Target)); break;
        case CommandKind.UpgradeTemple: UpgradeTemple(k, Own(k, c.Target)); break;
        case CommandKind.CastPower: CastPower(k, Own(k, c.Target), c.Key, c.X, c.Y); break;
        case CommandKind.Resign: if (Kingdoms.Count > 1) Fall(k); break;
        case CommandKind.SetCollectorLimit: k.CollectorLimit = Math.Min(600, Math.Max(50, c.Amount)); break;
      }
    }

    Building Own(Kingdom k, int id) => Buildings.Find(b => b.Id == id && b.Kingdom == k && !b.Dead);

    /// <summary>Each guild makes the others 20% dearer and another of its kind 40% dearer. Each watchtower makes the next 50% dearer, and each statue the next 150 gold.</summary>
    public int CostOf(Kingdom k, string key)
    {
      var t = GameData.Buildings[key];
      int same = 0, guilds = 0;
      foreach (var b in Buildings)
      {
        if (b.Kingdom != k || b.Dead) continue;
        if (b.Type == t) same++;
        if (b.Type.Hero != null) guilds++;
      }
      float cost = t.Cost;
      if (key == "statue") return t.Cost + 150 * same;
      if (key == "tower") cost *= 1 + .5f * same;
      else if (t.Hero != null) cost *= 1 + .2f * (guilds - same) + .4f * same;
      else return t.Cost;
      return (int)MathF.Round(cost / 10, MidpointRounding.AwayFromZero) * 10;
    }

    /// <summary>Why this building cannot go here, or null if it can.</summary>
    public string BuildProblem(Kingdom k, string key, float x, float y)
    {
      if (key == null || !GameData.Buildings.TryGetValue(key, out var t) || !Available(t)) return "That can't be built.";
      if (k.KeepTier < t.KeepTier) return "Needs the Crown Keep at tier " + t.KeepTier + ".";
      if (t.Faith != null && t.Faith != k.Faith) return "Your realm follows another faith.";
      float r = t.Radius * BuildingScale;
      if (!(x >= r + 20 && y >= r + 20 && x <= Map.Width - r - 20 && y <= Map.Height - r - 20)) return "Too close to the edge of the map.";
      if (!k.Seen(x, y)) return "That land is unexplored.";
      foreach (var b in Buildings) if (b.Distance(x, y) < b.Radius + r + 10) return "Too close to another building.";
      foreach (var l in Lairs) if (l.Distance(x, y) < l.Radius + r + (l.Type.Town ? 20 : 140)) return "Too close to a lair.";
      foreach (var p in Places) if (k.Seen(p.X, p.Y) && p.Distance(x, y) < p.Radius + r + 20) return "Too close to a " + (p.Type.Key == "hamlet" ? "hamlet." : "place in the wilds.");
      if (!Buildings.Exists(b => b.Kingdom == k && b.Type.Key != "house" && b.Distance(x, y) < 440)) return "Build closer to your town.";
      if (k.Gold < CostOf(k, key)) return "Not enough gold.";
      return null;
    }

    void Build(Kingdom k, string key, float x, float y)
    {
      string problem = BuildProblem(k, key, x, y);
      if (problem != null) { Toast(k, problem); return; }
      k.Gold -= CostOf(k, key);
      AddBuilding(k, key, x, y, false);
      Sound("build", x, y);
      Log(k, "Builders begin a " + GameData.Buildings[key].Name + ".");
    }

    public int HeroesOf(Building guild)
    {
      int n = guild.Training;
      foreach (var h in Heroes) if (!h.Dead && h.Home == guild) n++;
      return n;
    }

    void Recruit(Kingdom k, Building b)
    {
      if (b == null || !b.Standing || b.Type.Hero == null) return;
      var type = GameData.Heroes[b.Type.Hero];
      if (HeroesOf(b) >= HeroesPerGuild) { Toast(k, "This hall is full (4 heroes)."); return; }
      if (k.Gold < type.Cost) { Toast(k, "Not enough gold."); return; }
      k.Gold -= type.Cost;
      if (b.Training++ == 0) b.TrainingLeft = TrainingTime;
      Toast(k, "A " + type.Name + " is training (20s).");
    }

    void PostBounty(Kingdom k, Command c)
    {
      if (c.Amount <= 0) return;
      if (k.Gold < c.Amount) { Toast(k, "Not enough gold for that bounty."); return; }
      Entity target = null;
      if (c.Target != 0)
      {
        target = Find(c.Target);
        if (target == null || target.Dead || !(target is Monster || target is Lair || RivalTarget(k, target))) return;
        if (target is Lair l && l.Type.Invulnerable) { Toast(k, "The " + l.Name + " cannot be destroyed. Post bounties on the monsters it spawns instead."); return; }
      }
      else if (!(c.X >= 0 && c.Y >= 0 && c.X <= Map.Width && c.Y <= Map.Height)) return;
      k.Gold -= c.Amount;
      k.BountyFlow += c.Amount;
      var bounty = Bounties.Find(b => !b.Done && b.Kingdom == k && (target != null ? b.Target == target : b.Target == null && Math.Abs(b.X - c.X) + Math.Abs(b.Y - c.Y) < 40));
      if (bounty != null) bounty.Reward += c.Amount;
      else Bounties.Add(bounty = new Bounty { Id = nextId++, Kingdom = k, Target = target, X = c.X, Y = c.Y, Reward = c.Amount, PostedAt = Time });
      Log(k, target != null ? "A " + bounty.Reward + " gold bounty is posted on the " + target.Name + "." : "A " + bounty.Reward + " gold bounty is posted to scout new land.");
      Sound("bounty", bounty.AtX, bounty.AtY);
    }

    void CancelBounty(Kingdom k, int id)
    {
      var b = Bounties.Find(x => x.Id == id && x.Kingdom == k && !x.Done);
      if (b == null) return;
      b.Done = true;
      k.Gold += b.Reward;
    }

    void UpgradeKeep(Kingdom k)
    {
      int tier = k.KeepTier + 1;
      if (tier > 3 || k.Keep.Order != null) return;
      if (k.Gold < KeepCost[tier]) { Toast(k, "Not enough gold to upgrade the Keep."); return; }
      k.Gold -= KeepCost[tier];
      k.Keep.Order = new WorkOrder { Kind = WorkKind.KeepTier, Work = KeepWork[tier] };
      Log(k, "Peasants begin work: Crown Keep tier " + tier + ".");
    }

    void PostArchers(Kingdom k, Building b)
    {
      if (b == null || b.Type.Key != "tower" || b.Armed || b.Order != null || !b.Standing) return;
      if (k.Gold < ArchersCost) { Toast(k, "Not enough gold to post archers."); return; }
      k.Gold -= ArchersCost;
      b.Order = new WorkOrder { Kind = WorkKind.Archers, Work = 20 };
      Log(k, "Peasants begin work: archer post in a Watchtower.");
    }

    void ChooseFaith(Kingdom k, string faith)
    {
      if (k.Faith != null || k.KeepTier < 2 || faith == null || !GameData.Faiths.TryGetValue(faith, out var f)) return;
      k.Faith = faith;
      Log(k, "Hollowmere now follows " + f.Name + ".");
      Sound("level", 0, 0, k);
    }

    void Demolish(Kingdom k, Building b)
    {
      if (b == null || b == k.Keep) return;
      b.Dead = true;
      foreach (var h in Heroes) if (h.Home == b) h.Home = k.Keep;
      Puff(b.X, b.Y);
      Log(k, "The " + b.Name + " was demolished.");
    }
  }
}
