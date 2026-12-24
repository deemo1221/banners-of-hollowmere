using System.Collections.Generic;
using System.Net.Sockets;
using Hollowmere.Net;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>The screens before an online match: hosting or joining, and the lobby where everyone gathers.</summary>
  sealed class Online
  {
    const string NameKey = "player name", AddressKey = "last address";
    readonly GameRoot game;
    string name = "", address = "", problem;
    List<HostAddress> addresses = new List<HostAddress>();

    public Online(GameRoot game) { this.game = game; }

    public void Reset()
    {
      name = PlayerPrefs.GetString(NameKey, "");
      address = PlayerPrefs.GetString(AddressKey, "");
      problem = null;
    }

    public void Draw(bool escape)
    {
      // one frame's layout and drawing must agree, so this only changes between them
      if (Event.current.type == EventType.Layout && game.Online?.Ended != null) { problem = game.Online.Ended; game.LeaveOnline(); }
      if (game.Online == null) DrawEntry(escape);
      else if (game.Online is GuestGame guest && guest.Players.Count == 0) DrawJoining(escape);
      else DrawLobby(game.Online, escape);
    }

    void DrawEntry(bool escape)
    {
      const float width = 560, height = 470;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 16, width, 44), "Multiplayer", 28, Look.Gold);
      Look.Text(new Rect(x + 30, y + 78, 120, 40), "Your name", 17, Look.Ink, TextAnchor.MiddleLeft);
      name = Look.Input(new Rect(x + 160, y + 78, width - 190, 40), name, Wire.NameLength);
      if (Look.Go(new Rect(x + 30, y + 140, width - 60, 48), "Host a game", name.Trim() != "", 19)) { Host(); return; }
      Look.Text(new Rect(x + 30, y + 194, width - 60, 26), "Everyone else joins your PC.", 14, Look.Dim, TextAnchor.MiddleCenter);
      Look.Text(new Rect(x + 30, y + 240, 120, 40), "Host's address", 17, Look.Ink, TextAnchor.MiddleLeft);
      address = Look.Input(new Rect(x + 160, y + 240, width - 190, 40), address, 100);
      if (Look.Button(new Rect(x + 30, y + 296, width - 60, 48), "Join a game", enabled: name.Trim() != "" && address.Trim() != "", size: 20)) { Join(); return; }
      Look.Text(new Rect(x + 30, y + 350, width - 60, 46), problem ?? (name.Trim() == "" ? "Type a name first, so the others know who you are." : ""), 15, problem != null ? Look.Red : Look.Dim, TextAnchor.MiddleCenter);
      if (Look.Button(new Rect(x + width / 2 - 110, y + height - 58, 220, 42), "Back") || escape) game.ShowMainMenu();
    }

    void Remember()
    {
      PlayerPrefs.SetString(NameKey, name.Trim());
      PlayerPrefs.SetString(AddressKey, address.Trim());
      PlayerPrefs.Save();
      problem = null;
    }

    void Host()
    {
      Remember();
      try { game.Enter(new HostGame(name)); addresses = HostGame.Addresses(); }
      catch (SocketException) { problem = "This PC can't host right now. Another game on it may already be hosting."; }
    }

    void Join() { Remember(); game.Enter(new GuestGame(address, name)); }

    void DrawJoining(bool escape)
    {
      const float width = 480, height = 190;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2;
      Look.Card(new Rect(x, y, width, height));
      Look.Text(new Rect(x + 20, y + 24, width - 40, 70), "Looking for the game at " + address.Trim() + "...", 20, Look.Gold, TextAnchor.MiddleCenter, Lettering.Bold);
      if (Look.Button(new Rect(x + width / 2 - 110, y + height - 62, 220, 42), "Cancel") || escape) game.LeaveOnline();
    }

    void DrawLobby(IOnlineGame lobby, bool escape)
    {
      const float width = 860, height = 660, left = 380;
      float x = (Look.Width - width) / 2, y = (Look.Height - height) / 2, right = x + left + 30, wide = width - left - 60;
      var host = lobby as HostGame;
      Look.Card(new Rect(x, y, width, height));
      Look.Title(new Rect(x, y + 14, width, 44), lobby.Players[0] + "'s game", 28, Look.Gold);

      Look.Text(new Rect(x + 30, y + 72, left - 30, 28), "Players (" + lobby.Players.Count + " of " + MatchSetup.MaxPlayers + ")", 18, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);
      for (int i = 0; i < MatchSetup.MaxPlayers; i++)
      {
        var r = new Rect(x + 30, y + 106 + i * 46, left - 30, 40);
        Look.Box(r, Look.Shade, Look.Line);
        bool here = i < lobby.Players.Count;
        if (here) Look.Shape(new Rect(r.x + 12, r.y + 13, 14, 14), MapView.ColorOf(i), 4);
        Look.Text(new Rect(r.x + 36, r.y, r.width - 44, r.height), here ? lobby.Players[i] : "Open", 18, here ? Look.Ink : Look.Dim, TextAnchor.MiddleLeft, here ? Lettering.Bold : Lettering.Regular);
      }
      float below = y + 106 + MatchSetup.MaxPlayers * 46 + 14;
      if (host != null) DrawAddresses(x + 30, below, left - 30);
      else Look.Paragraph(x + 30, below, left - 30, "The host chooses how and where you play, and starts the game when everyone is here.", 15, Look.Dim);

      Look.Text(new Rect(right, y + 72, wide, 28), "How you win", 18, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);
      Choice(new Rect(right, y + 106, wide / 2 - 5, 44), "Allied", lobby.Mode == MatchMode.Allied, MatchMode.Allied, lobby.Region);
      Choice(new Rect(right + wide / 2 + 5, y + 106, wide / 2 - 5, 44), "Rivals", lobby.Mode == MatchMode.Rivals, MatchMode.Rivals, lobby.Region);
      Look.Paragraph(right, y + 160, wide, lobby.Mode == MatchMode.Allied
        ? "Everyone has their own kingdom, and you win together by destroying every lair. You share what you see, and your heroes help each other."
        : "Everyone has their own kingdom, and the last Crown Keep standing wins. Heroes fight rivals they meet. Post bounties on rival towers, guilds and Keeps to send them there.", 15, Look.Ink);

      Look.Text(new Rect(right, y + 262, wide, 28), "Map", 18, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title);
      float line = y + 296;
      foreach (var region in GameData.Regions) { Choice(new Rect(right, line, wide, 44), region.Name, lobby.Region == region.Key, lobby.Mode, region.Key); line += 52; }
      Choice(new Rect(right, line, wide, 44), "Random map", lobby.Region == null, lobby.Mode, null);

      if (Look.Button(new Rect(x + 30, y + height - 62, 220, 44), host != null ? "Close the lobby" : "Leave", size: 18) || escape) { game.LeaveOnline(); return; }
      if (host == null) { Look.Text(new Rect(x + width - 380, y + height - 62, 350, 44), "Waiting for " + lobby.Players[0] + " to start...", 17, Look.Dim, TextAnchor.MiddleRight); return; }
      if (Look.Go(new Rect(x + width - 290, y + height - 62, 260, 44), host.CanStart ? "Start the game" : "Waiting for players...", host.CanStart, 18)) host.Start(System.Environment.TickCount & int.MaxValue);

      // only the host's buttons do anything
      void Choice(Rect r, string label, bool on, MatchMode mode, string region) { if (Look.Button(r, label, on, host != null || on, 17) && host != null) host.Choose(mode, region); }
    }

    void DrawAddresses(float x, float y, float width)
    {
      y = Look.Paragraph(x, y, width, "Others on the same network join with:", 15, Look.Ink) + 2;
      if (addresses.Count == 0) y = Look.Paragraph(x, y, width, "This PC is not on a network.", 17, Look.Red);
      for (int i = 0; i < addresses.Count && i < 3; i++)
      {
        Look.Text(new Rect(x, y, 160, 30), addresses[i].Text, 19, Look.Gold, TextAnchor.MiddleLeft, Lettering.Bold);
        Look.Text(new Rect(x + 160, y, width - 240, 30), addresses[i].Network, 13, Look.Dim, TextAnchor.MiddleLeft);
        if (Look.Button(new Rect(x + width - 74, y, 74, 28), "Copy", size: 14)) GUIUtility.systemCopyBuffer = addresses[i].Text;
        y += 34;
      }
      Look.Paragraph(x, y + 6, width, "Over the internet, they need your public address, and your router has to pass TCP port " + Wire.Port + " on to this PC. The README explains how.", 14, Look.Dim);
    }
  }
}
