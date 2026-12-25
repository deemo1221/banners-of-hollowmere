using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  // The page of a bounty, opened by a click on its banner. It works like the reward flags of the old kingdom sims: the banner and its gold,
  // buttons that add more, who is on the way, and a way to take it down.
  public sealed partial class Hud
  {
    Bounty FindBounty(int id) => id == 0 ? null : World.Bounties.Find(b => b.Id == id && b.Kingdom == Kingdom && !b.Done);
    Bounty ShownBounty => FindBounty(bountyShown);

    void OpenBounty(Bounty b) { Select(null); bountyShown = b.Id; }
    void Raise(Bounty b, int by) => Send(CommandKind.PostBounty, target: b.Target?.Id ?? 0, x: b.X, y: b.Y, amount: by);

    static string BountyTitle(Bounty b) => b.Target != null ? "Attack bounty" : "Scouting bounty";

    void BountyDetails(Bounty b)
    {
      var heroes = World.Heroes.FindAll(h => Sim.World.IsAfter(h, b));
      heroes.Sort((x, y) => x.Level != y.Level ? y.Level - x.Level : x.Id - y.Id);

      Title(BountyTitle(b), b.Target != null ? "On " + An(b.Target) : "On a spot to be scouted");

      // the banner in a frame, with its gold beside it
      const float frame = 124, banner = 58;
      var r = new Rect(0, line + 2, wide, frame);
      Look.Box(r, new Color(0, 0, 0, .22f), Look.Gold, 8);
      Look.Picture(new Rect(r.x + 14, r.y + 9, banner, frame - 18), Art.Texture(Art.BountyName(b)));
      float x = r.x + banner + 30, room = r.xMax - x - 8;
      Look.Text(new Rect(x, r.y + 16, room, 18), "Reward", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      Look.Text(new Rect(x, r.y + 33, room, 32), b.Reward + " gold", 25, Look.Gold, TextAnchor.MiddleLeft, Lettering.Title, false);
      Look.Text(new Rect(x, r.y + 70, room, 18), HeroCount(heroes.Count) + " going", 15, heroes.Count > 0 ? Look.Ink : Look.Dim, TextAnchor.MiddleLeft, Lettering.Bold, false);
      Look.Text(new Rect(x, r.y + 89, room, 18), "Posted " + Clock(World.Time - b.PostedAt) + " ago", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
      line += frame + 10;

      if (!Kingdom.Lost)
      {
        Look.Text(new Rect(0, line, wide, 18), "Add gold", 14, Look.Dim, TextAnchor.MiddleLeft, Lettering.Regular, false);
        line += 21;
        const float gap = 4;
        float width = (wide - gap * (Rewards.Length - 1)) / Rewards.Length;
        for (int i = 0; i < Rewards.Length; i++)
          if (Look.Button(new Rect(i * (width + gap), line, width, 36), "+" + Rewards[i], false, Kingdom.Gold >= Rewards[i])) Raise(b, Rewards[i]);
        line += 42;
      }
      if (Act(b.Target != null ? "Show target" : "Show spot")) Map.LookAt(b.AtX, b.AtY);
      if (!Kingdom.Lost && Act("Cancel bounty")) Send(CommandKind.CancelBounty, target: b.Id);

      if (b.Target != null && Map.Visible(b.Target))
      {
        Heading(b.Target.Name);
        HealthLine(b.Target);
      }

      Heading(heroes.Count == 0 ? "Heroes" : "Heroes (" + heroes.Count + ")");
      if (heroes.Count == 0) Write("Nobody is going for it yet. Heroes take a while to make up their minds, and more gold tempts more of them.", true);
      else line += 4;
      foreach (var h in heroes) HeroLine(h, h.Name, true, true);
      Write(heroes.Count == 0 ? "The gold comes back to your treasury if you cancel." : "Click a hero to see where they are. The gold comes back to your treasury if you cancel.", true);
    }
  }
}
