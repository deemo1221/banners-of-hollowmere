using System.Collections.Generic;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // The ledger page about whatever is selected, in the same order and shape as in the browser game.
  public sealed partial class Hud
  {
    /// <summary>The width words can take, and where the next line goes.</summary>
    float wide, line;
    /// <summary>Buttons sit side by side for as long as they fit. This is where the next one goes.</summary>
    float buttonAt;
    bool buttonsOpen;
    int heroTab, hallTab, partyTab;
    /// <summary>What the page is about. Another page starts at its top again.</summary>
    string listShown = "";

    void DrawDetails(Rect r)
    {
      var bounty = ShownBounty;
      if (bounty == null) bountyShown = 0; // it was claimed or cancelled
      var e = World.Find(selected);
      if (e != null && !Map.Visible(e)) e = null;
      if (e == null) { following = rosterOpen = false; }
      string about = bountyShown + "." + selected + "." + rosterOpen + (e is Hero ? heroTab : e is Building b0 && b0.Type.Hero != null ? hallTab : partyTab);
      if (about != listShown) { listShown = about; details.At = 0; }
      Look.BeginScroll(r, details);
      wide = r.width - 10;
      float start = line = -details.At;
      if (bounty != null) BountyDetails(bounty); else if (e == null) RealmDetails(); else if (rosterOpen) DrawRoster(); else Describe(e);
      EndButtons();
      Look.EndScroll(details, line - start + 4);
    }

    void Describe(Entity e)
    {
      string owner = e.Kingdom != null && e.Kingdom != Kingdom ? (World.Friendly(e.Kingdom, Kingdom) ? ", serves your ally " : ", serves your rival ") + e.Kingdom.Name : "";
      switch (e)
      {
        case Building b: BuildingDetails(b, owner); break;
        case Hero h: HeroDetails(h, owner); break;
        case Monster m: MonsterDetails(m); break;
        case Lair l: LairDetails(l); break;
        case Place p: PlaceDetails(p); break;
        case Pet pet:
          Title(pet.Name, "Summoned by " + pet.Owner.Name + owner);
          HealthLine(pet);
          Pairs("Health", HealthOf(pet), "Damage", Mathf.RoundToInt(pet.Attack).ToString(), "Serves", "until its summoner falls");
          if (Act("Show its owner")) { Select(pet.Owner); Map.LookAt(pet.Owner.X, pet.Owner.Y); }
          break;
        case Townsman t: TownsmanDetails(t, owner); break;
      }
    }

    // ---------- pieces of a page ----------

    void Title(string text, string under = null)
    {
      line = Look.Paragraph(0, line, wide, text, 19, Look.Gold, Lettering.Title) - 2;
      if (under != null) line = Look.Paragraph(0, line, wide, under, 14, Look.Dim) + 2;
    }

    void Write(string text, bool dim = false) { EndButtons(); line = Look.Paragraph(0, line + 2, wide, text, dim ? 14 : 15, dim ? Look.Dim : Look.Ink) + 2; }
    void Heading(string text) { EndButtons(); line = Look.Paragraph(0, line + 6, wide, text, 16, Look.Gold, Lettering.Title); }

    /// <summary>Names on the left and what they stand at on the right, in two straight columns.</summary>
    void Pairs(params string[] cells)
    {
      EndButtons();
      float names = 0;
      for (int i = 0; i < cells.Length; i += 2) names = Mathf.Max(names, Look.WidthOf(cells[i], 15));
      names = Mathf.Min(names + 10, wide * .6f);
      for (int i = 0; i < cells.Length; i += 2)
      {
        Look.Text(new Rect(0, line, names, 20), cells[i], 15, Look.Dim, TextAnchor.UpperLeft, Lettering.Regular, false);
        line = Mathf.Max(line + 21, Look.Paragraph(names, line, wide - names, cells[i + 1], 15, Look.Ink) - 1);
      }
      line += 4;
    }

    void Meter(float share, Color c) { EndButtons(); Look.Bar(new Rect(0, line + 4, wide, 8), share, c); line += 18; }
    void HealthLine(Entity e) => Meter(e.HpShare, e is Monster || e is Lair ? Hurt : Look.Green);
    void ManaLine(Unit u) { if (Sim.World.UsesMana(u)) { line -= 6; Meter(u.ManaShare, ManaBlue); } }
    static string ManaOf(Unit u) => Sim.World.UsesMana(u) ? Mathf.FloorToInt(u.Mana) + " / " + Mathf.RoundToInt(u.MaxMana) : "No skill that needs it yet";
    static string HealthOf(Entity e) => Mathf.CeilToInt(e.Hp) + " / " + Mathf.CeilToInt(e.MaxHp);

    void Quote(string text)
    {
      EndButtons();
      float height = Look.HeightOf(text, wide - 20, 15, Lettering.Italic) + 8;
      Look.Quote(new Rect(0, line + 2, wide, height));
      Look.Text(new Rect(12, line + 6, wide - 20, height), text, 15, Color.white, TextAnchor.UpperLeft, Lettering.Italic);
      line += height + 8;
    }

    bool Act(string text, bool enabled = true, bool on = false)
    {
      float width = Mathf.Min(wide, Look.ButtonWidth(text));
      if (buttonsOpen && buttonAt + width > wide) EndButtons();
      if (!buttonsOpen) { buttonsOpen = true; buttonAt = 0; line += 4; }
      bool clicked = Look.Button(new Rect(buttonAt, line, width, 38), text, on, enabled);
      buttonAt += width + 6;
      return clicked;
    }

    void EndButtons()
    {
      if (!buttonsOpen) return;
      buttonsOpen = false;
      line += 44;
    }

    /// <summary>A bold line with a button behind it, or below it if there is no room.</summary>
    bool ActBeside(string text, string action, bool enabled)
    {
      EndButtons();
      float left = Look.WidthOf(text, 15, Lettering.Bold) + 8, width = Look.ButtonWidth(action, 14, 10);
      bool fits = left + width <= wide;
      Look.Text(new Rect(0, line, wide, 34), text, 15, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold, false);
      if (!fits) line += 32;
      bool clicked = Look.Button(new Rect(fits ? left : 0, line, width, 34), action, false, enabled, 14);
      line += 40;
      return clicked;
    }

    int Tabs(int chosen, params string[] names)
    {
      const float gap = 4;
      float width = (wide - gap * (names.Length - 1)) / names.Length;
      for (int i = 0; i < names.Length; i++) if (Look.Button(new Rect(i * (width + gap), line, width, 32), names[i], chosen == i, true, 14)) chosen = i;
      line += 36;
      return chosen;
    }

    /// <summary>One thing on a list, in a box of its own: a picture, a bold name with something small behind it, a description and how it stands. Returns whether its button was clicked.</summary>
    bool Item(Texture2D picture, string name, string small, string description, string state, Color stateColor, string action = null, bool enabled = true, bool locked = false, float progress = -1, bool lit = false)
    {
      EndButtons();
      const float pad = 8, icon = 36;
      float x = picture == null ? pad : pad + icon + 8, room = wide - x - pad, alpha = locked ? .55f : 1;
      float nameWidth = Look.WidthOf(name, 14, Lettering.Bold);
      bool beside = string.IsNullOrEmpty(small) || nameWidth + 6 + Look.WidthOf(small, 13) <= room;
      float words = string.IsNullOrEmpty(description) ? 0 : Look.HeightOf(description, room, 14) + 1;
      float height = pad * 2 - 3 + 19 + (beside ? 0 : 17) + words + (string.IsNullOrEmpty(state) ? 0 : 18) + (action == null ? 0 : 38);
      if (picture != null) height = Mathf.Max(height, icon + 12);
      Look.Box(new Rect(0, line, wide, height), new Color(0, 0, 0, .13f), Look.Alpha(Look.Line, alpha), 6);
      Look.Picture(new Rect(pad - 1, line + 6, icon, icon), picture, alpha);
      float y = line + pad - 2;
      Look.Text(new Rect(x, y, room, 18), name, 14, Look.Alpha(Look.Ink, alpha), TextAnchor.MiddleLeft, Lettering.Bold, false);
      if (!beside) y += 17;
      if (!string.IsNullOrEmpty(small)) Look.Text(new Rect(beside ? x + nameWidth + 6 : x, y, room, 18), small, 13, Look.Alpha(Look.Dim, alpha), TextAnchor.MiddleLeft, Lettering.Regular, false);
      y += 19;
      if (words > 0) { Look.Text(new Rect(x, y, room, words), description, 14, Look.Alpha(Look.Ink, alpha)); y += words; }
      if (!string.IsNullOrEmpty(state))
      {
        Look.Text(new Rect(x, y, room, 17), state, 13, Look.Alpha(stateColor, alpha), TextAnchor.MiddleLeft, Lettering.Regular, false);
        if (progress >= 0) { float from = x + Look.WidthOf(state, 13) + 8; Look.Bar(new Rect(from, y + 6, wide - pad - from, 6), progress, Look.Gold); }
        y += 18;
      }
      bool clicked = action != null && Look.Button(new Rect(x, y + 3, Look.ButtonWidth(action, 14, 10), 32), action, lit, enabled, 14);
      line += height + 6;
      return clicked;
    }

    // ---------- nothing selected ----------

    void RealmDetails()
    {
      Title(Several ? Kingdom.Name : "Your realm");
      Write("Select a hero, building, monster or place to see more. Heroes act on their own, so post bounties to steer them.");
      Write("Tip: guild halls must finish building before they can recruit.", true);
      bool weak = Kingdom.Defence < Kingdom.DefenceWanted;
      Pairs("Map", World.Region.Name, "Town", Kingdom.Attack > 0 ? weak ? "Under attack, outmatched!" : "Under attack, holding" : weak ? "Thinly defended" : "Safe",
        "Faith", Kingdom.Faith != null ? GameData.Faiths[Kingdom.Faith].Name : "None yet", "Taxes", Kingdom.Banked + " gold so far");
      if (!Kingdom.Lost && Act("Heroes")) OpenRoster();
      if (!Kingdom.Lost && Act("Crown Keep")) { Select(Kingdom.Keep); Map.LookAt(Kingdom.Keep.X, Kingdom.Keep.Y); }
    }

    void OpenRoster() { Select(Kingdom.Keep); rosterOpen = true; }

    // ---------- buildings ----------

    void BuildingDetails(Building b, string owner)
    {
      Title(b.Name, (b.Ruin ? "Ruined, peasants rebuilding: " + Percent(b.Progress) : !b.Done ? "Under construction, " + Percent(b.Progress) : b.HpShare < 1 ? "Standing, damaged" : "Standing") + owner);
      bool own = b.Kingdom == Kingdom;
      if (!b.Done)
      {
        Meter(b.Progress, Look.Gold);
        if (!b.Ruin) Pairs("Health", HealthOf(b));
        Write(b.Type.Description);
        if (World.RivalTarget(Kingdom, b)) BountyAction(b);
        return;
      }
      bool hall = own && b.Type.Hero != null, parties = own && b.Type.Key == "guildhall";
      if (hall)
      {
        hallTab = Tabs(hallTab, "Recruit & upgrade", "Heroes");
        if (hallTab == 1) { HealthLine(b); HallHeroes(b); return; }
      }
      if (parties && Kingdom.Parties.Count > 0)
      {
        var names = new List<string> { "All" };
        for (int i = 0; i < Kingdom.Parties.Count; i++) names.Add((Kingdom.Parties.Count > 3 ? "P" : "Party ") + (i + 1));
        partyTab = Tabs(Mathf.Min(partyTab, Kingdom.Parties.Count), names.ToArray());
        if (partyTab > 0) { PartyDetails(Kingdom.Parties[partyTab - 1]); return; }
      }
      HealthLine(b);
      if (hall) Recruiting(b);
      if (!own || b.Type.Decoration) Pairs("Health", HealthOf(b));
      else if (hall) Pairs("Health", HealthOf(b), "Coffer", Mathf.FloorToInt(b.Coffer) + " gold waiting", "Heroes", World.HeroesOf(b) + " / " + Sim.World.HeroesPerGuild + (b.Training > 0 ? ", " + b.Training + " training (next in " + Mathf.CeilToInt(b.TrainingLeft) + "s)" : ""));
      else Pairs("Health", HealthOf(b), "Coffer", Mathf.FloorToInt(b.Coffer) + " gold waiting");
      Write(b.Type.Description);
      if (b.Order != null) Quote((b.Order.Kind == WorkKind.Archers ? "Posting archers" : b.Order.Kind == WorkKind.Temple ? "Raising the temple" : "Under upgrade") + ", " + Percent(b.Order.Progress) + " done.");
      if (!own)
      {
        if (b == b.Kingdom.Keep) Pairs("Keep tier", b.Kingdom.KeepTier + " of 3");
        if (b.Armed) Write("Archers are on watch.");
        if (World.RivalTarget(Kingdom, b)) BountyAction(b);
        return;
      }
      if (b == Kingdom.Keep) { KeepDetails(b); return; }
      if (b.Type.Decoration) return;
      if (Sim.World.IsTemple(b)) TempleDetails(b);
      if (b.Type.Shop) ShopDetails(b);
      if (parties) PartySummary();
      if (b.Type.Key == "tavern") Pairs("Drinking", World.Heroes.FindAll(h => h.Tavern == b).Count + " heroes right now");
      if (b.Type.Key == "tower")
      {
        if (b.Armed) Write("Archers: posted. This tower shoots at monsters that come near.");
        else
        {
          Write("Archers: none. This tower will not shoot until you post archers.");
          if (Act("Post archers (" + Sim.World.ArchersCost + " gold)", b.Order == null && Kingdom.Gold >= Sim.World.ArchersCost)) Send(CommandKind.PostArchers, target: b.Id);
        }
      }
      DemolishAction(b);
    }

    static string Percent(float share) => Mathf.FloorToInt(share * 100) + "%";

    /// <summary>Asks for a second click, because there is no way back.</summary>
    void DemolishAction(Building b)
    {
      bool sure = demolishing == b.Id && Time.unscaledTime < demolishUntil;
      EndButtons();
      if (!Act(sure ? "Click again to demolish" : "Demolish", true, sure)) return;
      if (sure) { Send(CommandKind.Demolish, target: b.Id); selected = demolishing = 0; return; }
      demolishing = b.Id;
      demolishUntil = Time.unscaledTime + 4;
    }
    int demolishing;
    float demolishUntil;

    void Recruiting(Building b)
    {
      var type = GameData.Heroes[b.Type.Hero];
      if (Act("Recruit " + type.Name + " (" + type.Cost + ")", World.HeroesOf(b) < Sim.World.HeroesPerGuild && Kingdom.Gold >= type.Cost)) Send(CommandKind.Recruit, target: b.Id);
      var names = new List<string>();
      foreach (var h in World.Heroes) if (h.Home == b) names.Add(h.Name + " (lv " + h.Level + ")");
      Write(names.Count == 0 ? "No heroes yet." : string.Join(", ", names), true);
    }

    void HallHeroes(Building b)
    {
      var heroes = World.Heroes.FindAll(h => h.Home == b);
      foreach (var h in heroes) HeroLine(h, h.Name);
      Write(heroes.Count == 0 ? "No heroes from this hall yet. Recruit one on the Recruit & upgrade tab." : "Click a name to fly to that hero and select them.", true);
    }

    /// <summary>One hero on a list: name, level, health and what they are doing. A click on it goes there.</summary>
    void HeroLine(Hero h, string name, bool withPicture = false, bool justLook = false)
    {
      EndButtons();
      const float height = 61;
      var r = new Rect(0, line, wide, height);
      if (Look.Plate(r)) { if (justLook) Map.LookAt(h.X, h.Y); else GoTo(h); }
      float x = 8;
      if (withPicture) { Look.Picture(new Rect(6, line + 7, 36, 44), Art.Texture(Art.HeroName(h, false))); x = 48; }
      string small = "lv " + h.Level + " " + h.Title;
      float room = wide - x - 8, smallWidth = Look.WidthOf(small, 13);
      Look.Text(new Rect(x, line + 4, room, 19), name, 15, Look.Ink, TextAnchor.MiddleLeft, Lettering.Bold, false);
      Look.Text(new Rect(wide - 8 - smallWidth - 2, line + 4, smallWidth + 2, 19), small, 13, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);
      Look.Bar(new Rect(x, line + 26, room, 6), h.HpShare, h.HpShare < .35f ? Hurt : Look.Green);
      if (Sim.World.UsesMana(h)) Look.Bar(new Rect(x, line + 33, room, 4), h.ManaShare, ManaBlue);
      Look.Text(new Rect(x, line + 38, room, 18), Doing(h).TrimEnd('.'), 13, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      line += height + 5;
    }

    void GoTo(Hero h)
    {
      bool roster = rosterOpen;
      Select(h);
      heroTab = 0;
      fromRoster = roster;
      following = true;
    }

    void TempleDetails(Building b)
    {
      int next = b.TempleLevel + 1;
      string level = "Temple level " + b.TempleLevel + " of 3";
      if (next > 3) Bold(level);
      else if (Kingdom.KeepTier < next) { Bold(level); Write("Level " + next + " needs Keep tier " + next + ".", true); }
      else if (ActBeside(level, "Raise to level " + next + " (" + Sim.World.TempleUpgradeCost(next) + ")", b.Order == null && Kingdom.Gold >= Sim.World.TempleUpgradeCost(next))) Send(CommandKind.UpgradeTemple, target: b.Id);
      foreach (var p in Powers)
      {
        if (p.Temple != b.Type.Key) continue;
        bool locked = b.TempleLevel < p.Level, taken = casting == p;
        string problem = World.PowerProblem(b, p);
        if (Item(null, p.Name, "level " + p.Level + ", " + p.Cost + " gold, every " + p.Every + "s", p.Description, taken ? "Choose a target on the map" : problem, taken ? Look.Gold : Look.Dim, locked ? null : taken ? "Cancel" : "Cast", taken || problem == null, locked, -1, taken)) TakeUp(p);
      }
    }

    void Bold(string text) { EndButtons(); line = Look.Paragraph(0, line + 4, wide, text, 15, Look.Ink, Lettering.Bold) + 2; }

    /// <summary>What the shop can sell. Heroes buy only what has been researched.</summary>
    void ShopDetails(Building b)
    {
      string shop = b.Type.Key, name;
      int tier = Kingdom.ShopTiers[shop], next = tier + 1;
      name = "Tier " + tier + " of 3";
      bool busy = World.Buildings.Exists(o => o.Kingdom == Kingdom && o.Type == b.Type && o.Order != null);
      if (next > 3) Bold(name);
      else if (busy) { Bold(name); Write("Peasants are upgrading it.", true); }
      else if (Kingdom.KeepTier < next) { Bold(name); Write("Tier " + next + " needs Keep tier " + next + ".", true); }
      else if (ActBeside(name, "Upgrade to tier " + next + " (" + Sim.World.ShopUpgradeCost(next) + ")", Kingdom.Gold >= Sim.World.ShopUpgradeCost(next))) Send(CommandKind.UpgradeShop, target: b.Id);
      var underway = Kingdom.Researching.Find(r => r.Item.Shop == shop);
      foreach (var i in GameData.Items.Values)
      {
        if (i.Shop != shop) continue;
        bool open = i.Tier <= tier, known = Kingdom.Researched.Contains(i.Key), now = underway != null && underway.Item == i;
        float share = now ? 1 - underway.Left / Sim.World.ResearchTime(i) : -1;
        string action = open && !known && !now ? "Research (" + i.ResearchCost + ", " + Sim.World.ResearchTime(i) + "s)" : null;
        if (Item(Art.Texture(Art.ItemName(i)), i.Name, "tier " + i.Tier + (i.Weight > 0 ? ", weight " + i.Weight : "") + ", sells for " + i.Price, i.Description, known ? "On sale" + CarriedBy(i) : !open ? "Needs tier " + i.Tier : now ? "Researching, " + Percent(share) : null, open ? Look.Green : Look.Dim, action, underway == null && Kingdom.Gold >= i.ResearchCost, !open, share))
          Send(CommandKind.Research, i.Key);
      }
    }

    /// <summary>How many of the player's heroes are strong enough for something heavy.</summary>
    string CarriedBy(ItemType i)
    {
      var mine = World.Heroes.FindAll(h => h.Kingdom == Kingdom);
      return i.Weight == 0 || mine.Count == 0 ? "" : ", light enough for " + mine.FindAll(h => Sim.World.CarryLimit(h) >= i.Weight).Count + " of " + mine.Count + " heroes";
    }

    void KeepDetails(Building keep)
    {
      string tier = "Keep tier " + Kingdom.KeepTier + " of 3";
      if (Kingdom.KeepTier >= 3) Bold(tier);
      else
      {
        int cost = Sim.World.KeepUpgradeCost(Kingdom.KeepTier + 1);
        if (ActBeside(tier, keep.Order != null ? "Upgrading..." : "Upgrade to tier " + (Kingdom.KeepTier + 1) + " (" + cost + ")", keep.Order == null && Kingdom.Gold >= cost)) Send(CommandKind.UpgradeKeep);
      }
      if (Kingdom.Faith != null) Pairs("Faith", GameData.Faiths[Kingdom.Faith].Name);
      else if (Kingdom.KeepTier < 2) Pairs("Faith", "chosen when the Keep reaches tier 2");
      else if (ActBeside("Faith: none yet", "Choose a faith", true)) OpenFaiths();
      Pairs("Guards", Count(TownRole.Guard), "Peasants", Count(TownRole.Peasant), "Taxes", Kingdom.Banked + " gold so far");
      if (Act("All heroes (" + World.Heroes.FindAll(h => h.Kingdom == Kingdom).Count + ")")) rosterOpen = true;
      CollectorLimit();

      string Count(TownRole role) => World.Townsfolk.FindAll(t => t.Kingdom == Kingdom && t.Role == role && t.Post == null).Count.ToString();
    }

    void CollectorLimit()
    {
      const int least = 50, most = 600, step = 25;
      EndButtons();
      line = Look.Paragraph(0, line + 6, wide, "Tax collectors carry up to " + Kingdom.CollectorLimit + " gold before heading home", 15, Look.Ink);
      float share = (Kingdom.CollectorLimit - least) / (float)(most - least), moved = Look.Slider(new Rect(0, line, wide, 24), share);
      int limit = least + Mathf.RoundToInt(moved * (most - least) / step) * step;
      if (moved != share && limit != Kingdom.CollectorLimit) Send(CommandKind.SetCollectorLimit, amount: limit);
      line += 26;
      Write("Applies to every collector. Lower means safer trips, higher means fewer trips.", true);
    }

    // ---------- parties ----------

    void PartySummary()
    {
      if (Kingdom.Parties.Count == 0) { Write("No parties yet. Heroes in town who get on well will band together here.", true); return; }
      foreach (var p in Kingdom.Parties)
      {
        var names = new List<string>();
        foreach (var h in p.Members) names.Add(h.Name + (h == p.Leader ? " (leader)" : ""));
        Item(null, p.Title, null, string.Join(", ", names), PartyDoing(p), Look.Dim);
      }
    }

    void PartyDetails(Party p)
    {
      float health = 0, full = 0;
      foreach (var h in p.Members) { health += Mathf.Max(0, h.Hp); full += h.MaxHp; }
      Bold(p.Title);
      Write("Led by " + p.Leader.Name, true);
      Pairs("Doing", PartyDoing(p), "Total health", Mathf.CeilToInt(health) + " / " + Mathf.RoundToInt(full), "Members", p.Members.Count + " of " + Sim.World.PartySize);
      float share = full <= 0 ? 0 : health / full;
      Meter(share, share < .35f ? Hurt : Look.Green);
      foreach (var h in p.Members) HeroLine(h, h.Name + (h == p.Leader ? " (leader)" : ""));
      Write("Click a name to fly to that hero.", true);
    }

    static string PartyDoing(Party p) => p.State == PartyState.Gathering ? "Gathering at the Guild Hall" : p.State == PartyState.Out ? "Out adventuring" : "Resting in town";

    // ---------- heroes ----------

    void HeroDetails(Hero h, string owner)
    {
      Title(h.Name, "Level " + h.Level + " " + h.Title + (h.Subclass != null ? " (" + h.Class.Name + ")" : "") + owner); // personalities stay hidden: players work them out
      heroTab = Tabs(heroTab, "Overview", "Inventory & stats");
      HealthLine(h);
      ManaLine(h);
      if (heroTab == 1) { GearDetails(h); return; }
      var rows = new List<string> { "Health", HealthOf(h), "Mana", ManaOf(h), "Experience", Mathf.FloorToInt(h.Xp) + " / " + Mathf.RoundToInt(Sim.World.XpNeeded(h)), "Purse", Mathf.FloorToInt(h.Gold) + " gold", "Kills", h.Kills.ToString() };
      bool hostile = World.Hostile(Kingdom, h);
      if (World.Friendly(h.Kingdom, Kingdom)) { rows.Add("Doing"); rows.Add(Doing(h).TrimEnd('.')); }
      if (h.Wards.Count > 0) { rows.Add("Shield"); rows.Add(ShieldOf(h) + " damage"); }
      if (!hostile)
      {
        rows.Add("Party"); rows.Add(h.Party == null ? "None" : h.Party.Title + ", " + (h.Party.Leader == h ? "leader" : "led by " + h.Party.Leader.Name) + " (" + h.Party.Members.Count + " of " + Sim.World.PartySize + ")");
        rows.Add("Friends"); rows.Add(Known(h, 1));
        rows.Add("Rivals"); rows.Add(Known(h, -1));
      }
      Pairs(rows.ToArray());
      if (!hostile && !string.IsNullOrEmpty(h.Thought)) Quote("\u201C" + h.Thought + "\u201D");
      SkillRows(h);
      string now = SignatureNow(h);
      SkillRow(h.Class.Signature, Look.Gold, now == "" ? "signature" : now, h.Class.SignatureText);
      if (h.Subclass != null) Write(h.Subclass.Description, true);
      if (hostile) { BountyAction(h); return; }
      if (Act("Follow", true, following)) following = !following;
      if (fromRoster && Act("All heroes")) OpenRoster();
    }

    /// <summary>How much damage its shields can still take.</summary>
    static int ShieldOf(Hero h)
    {
      float left = 0;
      foreach (var w in h.Wards) left += w.Left;
      return Mathf.CeilToInt(left);
    }

    /// <summary>The three heroes this one likes best, or least, in words.</summary>
    string Known(Hero h, int side)
    {
      var met = World.Heroes.FindAll(o => o != h && !o.Dead && Sim.World.BondOf(h, o) is float v && v * side >= 10);
      met.Sort((a, b) => side * Sim.World.BondOf(h, b).Value.CompareTo(Sim.World.BondOf(h, a).Value));
      if (met.Count > 3) met.RemoveRange(3, met.Count - 3);
      var words = met.ConvertAll(o => o.Name + " (" + Sim.World.BondWord(Sim.World.BondOf(h, o).Value).ToLowerInvariant() + ")");
      return words.Count == 0 ? "None yet" : string.Join(", ", words);
    }

    static readonly string[] StatKeys = { "str", "dex", "con", "int", "wis", "cha" }, StatNames = { "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma" };

    void GearDetails(Hero h)
    {
      Heading("Equipment, weight " + Sim.World.WeightOf(h) + " of " + Sim.World.CarryLimit(h));
      Worn("Weapon", h.Weapon, "Basic weapon");
      Worn("Armor", h.Armor, "Plain clothes");
      Worn("Off-hand", h.Shield, "Nothing");
      for (int i = 0; i < 2; i++) Worn("Ring " + (i + 1), i < h.Rings.Count ? h.Rings[i] : null, "Empty");
      Heading("Pack, " + Sim.World.PackSize(h) + " of " + Sim.World.PotionSlots(h) + " slots");
      bool any = false;
      foreach (var i in GameData.Items.Values)
        if (h.Pack.TryGetValue(i.Key, out int n) && n > 0) { any = true; Item(Art.Texture(Art.ItemName(i)), i.Name, "x" + n, i.Description, null, Look.Dim); }
      if (!any) Write("Empty.", true);
      Heading("Ability scores");
      StatRow("Ability", "Rolled", "Items", "Total", Look.Dim, Lettering.Regular);
      for (int i = 0; i < StatKeys.Length; i++)
      {
        int rolled = h.Stats[StatKeys[i]], total = Sim.World.StatOf(h, StatKeys[i]);
        StatRow(StatNames[i], rolled.ToString(), total == rolled ? "" : (total > rolled ? "+" : "") + (total - rolled), total.ToString(), h.Class.MainStat == StatKeys[i] ? Look.Gold : Look.Ink, Lettering.Bold);
      }
      Heading("Combat");
      Pairs("Damage type", h.Class.Magic ? "Magic" : "Physical", "Damage per hit", Mathf.RoundToInt(Sim.World.AttackOf(h) * Sim.World.HeftOf(h)).ToString(), "One action every", h.AttackEvery.ToString("0.00") + "s", "Mana a second", (.1f * Sim.World.StatOf(h, "wis")).ToString("0.0") + " in a fight", "Range", h.Range > 40 ? Mathf.RoundToInt(h.Range).ToString() : "Melee", "Move speed", Mathf.RoundToInt(h.Speed).ToString());

      void Worn(string slot, ItemType i, string none) => Item(i == null ? null : Art.Texture(Art.ItemName(i)), i == null ? none : i.Name, slot.ToLowerInvariant() + (i != null && i.Weight > 0 ? ", weight " + i.Weight : ""), i?.Description, null, Look.Dim);

      void StatRow(string name, string rolled, string items, string total, Color c, Lettering letters)
      {
        Look.Text(new Rect(0, line, 110, 21), name, 14, c, TextAnchor.MiddleLeft, Lettering.Regular, false);
        Look.Text(new Rect(100, line, 50, 21), rolled, 14, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);
        Look.Text(new Rect(150, line, 50, 21), items, 14, Look.Dim, TextAnchor.MiddleRight, Lettering.Regular, false);
        Look.Text(new Rect(200, line, wide - 200, 21), total, 14, c, TextAnchor.MiddleRight, letters, false);
        Look.Fill(new Rect(0, line + 21, wide, 1), Look.Alpha(Look.Line, .5f));
        line += 23;
      }
    }

    void SkillRows(Unit u)
    {
      foreach (var s in u.Skills)
      {
        // a mutation that an Abyssal Maw lent wears off again
        var lent = (u as Hero)?.Growths.Find(g => g.Learned == s);
        string when = lent != null ? "gone in " + Mathf.CeilToInt(lent.Until - World.Time) + "s" : s.Skill.Ability == null ? "always on" : s.Cooldown > 1 ? "again in " + Mathf.CeilToInt(s.Cooldown) + "s" : !Sim.World.Affords(u, s.Skill.Ability) ? "not enough mana" : "ready";
        SkillRow(s.Skill.Name, Look.Skill, when, s.Skill.Description);
      }
    }

    void SkillRow(string name, Color c, string small, string description)
    {
      EndButtons();
      float width = Look.WidthOf(name, 14, Lettering.Medium);
      Look.Text(new Rect(0, line, wide, 18), name, 14, c, TextAnchor.MiddleLeft, Lettering.Medium, false);
      Look.Text(new Rect(width + 5, line, wide, 18), "(" + small + ")", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      line = Look.Paragraph(0, line + 18, wide, description, 14, Look.Ink) + 3;
    }

    /// <summary>How the thing only this class can do stands right now.</summary>
    string SignatureNow(Hero h)
    {
      switch (h.Class.Key)
      {
        case "sword": return h.Momentum > 0 ? "x" + h.Momentum : "";
        case "tide": return World.HighTide(h) ? "high tide" : "low tide";
        case "grove": case "grave": return World.Pets.FindAll(p => p.Owner == h).Count + " of " + Sim.World.PetLimit(h);
        case "pallid": return h.Show != null ? "Act I, " + h.Show.Seats.Count + " watching" : NextIn("next show");
        case "star": return h.ShineUntil > World.Time ? "shining for " + Mathf.CeilToInt(h.ShineUntil - World.Time) + "s" : NextIn("next leap");
        default: return "";
      }

      string NextIn(string what)
      {
        int seconds = Mathf.CeilToInt(World.SignatureReadyIn(h));
        return seconds > 0 ? what + " in " + seconds + "s" : what + " ready";
      }
    }

    string Doing(Hero h)
    {
      if (h.Tavern != null) return "Drinking at the Tavern.";
      if (h.Inside) return "Resting at the guild.";
      if (h.StoneUntil > World.Time) return "Turned to stone.";
      if (h.Flight != null) return "Falling from the sky.";
      if (h.Form == BeastForm.Stag) return "Running to safety as a stag.";
      if (h.FearFor > 0) return "Running for their life.";
      if (h.Show != null) return "Performing for " + h.Show.Seats.Count + (h.Show.Seats.Count == 1 ? " monster." : " monsters.");
      if (h.HiddenUntil > World.Time) return "Sneaking up on " + (h.Foe == null ? "someone" : An(h.Foe)) + ".";
      if (h.Brawling != null) return (h.BrawlToDeath ? "Fighting to the death with " : "Brawling with ") + h.Brawling.Name + ".";
      if (h.Retreating) return "Hurt and heading home.";
      if (h.Foe != null) return "Fighting " + An(h.Foe) + ".";
      if (h.Bounty != null) return h.Bounty.Target != null ? "After the bounty on " + An(h.Bounty.Target) + "." : "Scouting for a bounty.";
      if (h.Following != null) return "Following " + h.Following.Name + ".";
      if (h.Party != null && h.Party.State == PartyState.Gathering) return "Meeting " + h.Party.Name + " at the Guild Hall.";
      if (h.Party != null && h.Party.State == PartyState.Out) return (h.Party.Leader == h ? "Leading " : "Out with ") + h.Party.Name + ".";
      if (h.Goal == null) return "Taking a break.";
      switch (h.Goal.Kind)
      {
        case GoalKind.Explore: return h.Goal.About != null ? "Hunting " + An(h.Goal.About) + "." : "Exploring the wilds.";
        case GoalKind.Defend: return "Rushing to defend the town.";
        case GoalKind.Lair: return "Heading for a lair.";
        case GoalKind.Place: return "Heading for " + An(h.Goal.About) + ".";
        case GoalKind.Shop: return "Off to buy " + Sim.World.WithArticle(h.Goal.Item) + ".";
        case GoalKind.Tavern: return "Heading to the Tavern.";
        case GoalKind.Rob: return "Up to no good.";
        case GoalKind.Watch: return "Keeping watch at the edge of town.";
        default: return "Wandering near town.";
      }
    }

    static string An(Entity e) => Sim.World.AOrAn(e.Name);

    // ---------- townsfolk ----------

    void TownsmanDetails(Townsman t, string owner)
    {
      string role = t.Role == TownRole.Villager ? "Villager" : t.Role == TownRole.Peasant ? "Peasant" : t.Role == TownRole.Collector ? "Tax collector" : t.Post != null ? "Watchtower guard" : "Town guard";
      Title(t.Name, role + owner);
      HealthLine(t);
      if (t.Role == TownRole.Collector) Pairs("Health", HealthOf(t), "Carrying", t.Carrying + " of " + t.Kingdom.CollectorLimit + " gold");
      else if (t.Role == TownRole.Villager) Pairs("Health", HealthOf(t), "Carrying", t.Carrying + " gold", "Doing", VillagerDoing(t));
      else Pairs("Health", HealthOf(t));
      if (t.Role == TownRole.Collector && t.Kingdom == Kingdom) CollectorLimit();
      Write(t.Role == TownRole.Villager ? "A townsperson taking gold from home to a building in town, where a tax collector will pick it up. Flees from monsters."
        : t.Role == TownRole.Peasant ? "Builds new buildings, upgrades them, rebuilds ruins and repairs damage. Upgrade the Keep for more."
        : t.Role == TownRole.Guard ? "A free militiaman who holds off monsters among the houses until heroes arrive. Not strong enough to be your real defense. Upgrade the Keep for more."
        : "Walks to the fullest coffers and carries the gold back to the Keep. Collectors ignore monsters and keep working, so keep the streets clear to protect them.");
    }

    static string VillagerDoing(Townsman t) => t.ScaredFor > 0 ? "Running from monsters!" : t.Stops > 0 || t.Job == null ? "Strolling around town" : "Bringing it to the " + t.Job.Name;

    // ---------- monsters and lairs ----------

    void MonsterDetails(Monster m)
    {
      Title(m.Name, Doing(m).TrimEnd('.'));
      HealthLine(m);
      ManaLine(m);
      Pairs("Health", HealthOf(m), "Mana", ManaOf(m), "One action every", m.AttackEvery.ToString("0.00") + "s", "Level", m.Level.ToString(), "Danger", m.Threat.ToString("0.0"), "Category", CategoryOf(m.Type), "Armor", Percent(m.Type.Armor), "Magic resist", Percent(m.Type.MagicResist), "Attacks with", m.Type.Magic ? "Magic" : "Weapons");
      SkillRows(m);
      BountyAction(m);
    }

    /// <summary>Its category and what that means in heroes.</summary>
    static string CategoryOf(MonsterType t)
    {
      string heroes = t.HeroesNeeded > 1 ? "takes " + t.HeroesNeeded.ToString("0") + " heroes" : t.HeroesNeeded > .5f ? "a match for 1 hero" : "1 hero beats " + (1 / t.HeroesNeeded).ToString("0");
      return (t.Category == MonsterCategory.MultiParty ? "Multi-party" : t.Category.ToString()) + ", " + heroes;
    }

    string Doing(Monster m)
    {
      if (m.Warband != null && m.Raiding) return m.Warband.Leader == m ? Several ? "Leading a warband to a town!" : "Leading a warband to your town!" : "Marching in a warband!";
      if (m.Warband != null) return m.Warband.Leader == m ? "Gathering an army." : "Joining the War Leader's army.";
      if (m.LeavesAt > 0) return "Leaderless: weakened, and about to slip away.";
      if (m.Raiding) return Several ? "Raiding a town!" : "Raiding your town!";
      if (m.Hunting != null) return Several ? "Coming for the houses!" : "Coming for your houses!";
      if (m.Tour != null) return "Going from village to village to gather an army.";
      if (m.Scouts != null) return "Scouting around its village.";
      if (m.Shape != null) return "Wearing the shape of " + m.Shape.Name + ".";
      if (m.Trailing != null) return "Following the scent of " + m.Trailing.Name + ".";
      if (m.Band?.Place != null) return "Keeping to the " + m.Band.Place.Name + ".";
      return m.Home == null ? "Wandering the wilds." : "Keeping near its lair.";
    }

    void LairDetails(Lair l)
    {
      Title(l.Name, l.Type.Outbuilding ? "Goblin outbuilding" : l.Size > 0 ? "Heart of a " + GameData.Villages[l.Size - 1].Name + ", size " + l.Size + " of " + GameData.Villages.Length : l.Type.Key == "hgrave" ? l.Buried.Count + " of " + Sim.World.GravesPerYard + " graves filled" : l.Type.Invulnerable ? "Town blight: cannot be destroyed" : World.Rivalry ? "Monster lair" : "Monster lair: destroy it to win");
      if (l.Type.Key == "hgrave") { GraveyardDetails(l); return; }
      HealthLine(l);
      if (l.Type.Outbuilding)
      {
        Pairs("Health", HealthOf(l));
        Write(l.Type.Key == "ghut" ? "Houses more goblins and sends one out every so often." : l.Type.Key == "gtower" ? "Shoots arrows at heroes who come close." : "Heals nearby goblins and makes them fight harder.");
        Write("Part of a goblin village. It is rebuilt for as long as the " + l.Parent.Name + " stands, and does not have to be destroyed to win.", true);
        BountyAction(l);
        return;
      }
      int home = 0;
      foreach (var m in World.Monsters) if (m.Home == l && !m.Raiding) home++;
      if (l.Type.Invulnerable) { Pairs("Monsters", home + " living here"); Write("Rats and worse climb out as the town grows."); return; }
      Pairs("Health", HealthOf(l), "Monsters", home + " living here");
      if (l.Size > 0) Write("It grows over time and raises huts, watchtowers and war totems. Destroy it and the rest is abandoned.");
      if (World.Rivalry) Write("It troubles every town near it. Heroes earn gold and experience here.");
      BountyAction(l);
    }

    /// <summary>Who lies here, the latest first.</summary>
    void GraveyardDetails(Lair l)
    {
      Write("It cannot be destroyed. The dead march on the town every few minutes, and the more heroes rest here, the more undead it keeps.", true);
      for (int i = l.Buried.Count - 1; i >= 0; i--)
      {
        var g = l.Buried[i];
        Item(null, g.Name, "level " + g.Level + " " + g.Title + ", day " + g.Day, g.Cause, null, Look.Dim);
      }
    }

    void PlaceDetails(Place p)
    {
      Title(p.Name, p.Type.Key == "hamlet" ? p.Held ? "Held by monsters" : "Free" : p.Type.Key == "shrine" ? p.ReadyAt > World.Time ? "Recharging, ready in " + Mathf.CeilToInt(p.ReadyAt - World.Time) + "s" : "Ready to bless a hero" : p.Used ? "Already searched" : p.Woken && World.Monsters.Exists(m => m.Band?.Place == p) ? "Its guardians are awake" : "Not yet searched");
      Write(p.Type.Description);
      if (p.Type.Key == "hamlet") Write(p.Held ? "The heroes who free it split " + Sim.World.HamletPay + " gold." : "The villagers are going about their work.");
      if (p.TimesFreed > 0) Pairs("Freed", p.TimesFreed == 1 ? "once" : p.TimesFreed + " times");
      Write("Heroes visit places on their own. A scouting bounty brings them closer.", true);
    }

    /// <summary>On the page of something a bounty can be put on: a button to post one, or the way to the page of the one it has.</summary>
    void BountyAction(Entity target)
    {
      if (Kingdom.Lost) return;
      var bounty = World.Bounties.Find(b => b.Target == target && b.Kingdom == Kingdom && !b.Done);
      if (bounty != null) { if (Act("Open its " + bounty.Reward + " gold bounty")) OpenBounty(bounty); }
      else if (Act("Post " + reward + " gold bounty", Kingdom.Gold >= reward)) Send(CommandKind.PostBounty, target: target.Id, amount: reward);
    }

    // ---------- list of heroes ----------

    void DrawRoster()
    {
      var heroes = World.Heroes.FindAll(h => h.Kingdom == Kingdom);
      heroes.Sort(CompareHeroes);
      Title("Heroes (" + heroes.Count + ")");
      if (Look.Button(new Rect(wide - 64, line - 26, 64, 28), "Back", false, true, 14)) rosterOpen = false;
      line += 6;
      sortByClass = Tabs(sortByClass ? 1 : 0, "By level", "By class") == 1;
      line += 2;
      if (heroes.Count == 0) Write("No heroes yet. Build a guild hall and recruit some.");
      foreach (var h in heroes) HeroLine(h, h.Name, true);
    }

    /// <summary>By level: strongest first. By class: classes in A to Z order, strongest first within each.</summary>
    int CompareHeroes(Hero a, Hero b)
    {
      int order = sortByClass ? string.CompareOrdinal(a.Class.Name, b.Class.Name) : 0;
      if (order == 0) order = b.Level.CompareTo(a.Level);
      if (order == 0) order = string.CompareOrdinal(a.Class.Name, b.Class.Name);
      return order != 0 ? order : a.Id.CompareTo(b.Id);
    }
  }
}
