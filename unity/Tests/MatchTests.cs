using System;
using System.Collections.Generic;
using System.Linq;
using Hollowmere.Sim;
using Xunit;

/// <summary>Several kingdoms on one map.</summary>
public class MatchTests
{
  static World New(MatchMode mode, int players, int seed = 3, string region = "vale") => new World(new MatchSetup { Mode = mode, Players = players, Seed = seed, Region = region });

  static void Run(World w, float seconds, Func<bool> until = null, Action before = null)
  {
    for (int i = 0; i < seconds * 30 && !w.Over && until?.Invoke() != true; i++) { before?.Invoke(); w.Tick(); w.Events.Clear(); }
  }

  static void Send(World w, int player, CommandKind kind, string key = null, int target = 0, float x = 0, float y = 0, int amount = 0)
  {
    w.Submit(new Command { Player = player, Kind = kind, Key = key, Target = target, X = x, Y = y, Amount = amount });
    w.Tick();
  }

  static Building Guild(World w, int player, string key = "hall")
  {
    var k = w.Kingdoms[player];
    k.Gold = 50000;
    for (int ring = 130; ring < 430; ring += 15)
      for (int i = 0; i < 24; i++)
      {
        float a = i * MathF.PI / 12, x = k.Keep.X + MathF.Cos(a) * ring, y = k.Keep.Y + MathF.Sin(a) * ring;
        if (w.BuildProblem(k, key, x, y) != null) continue;
        Send(w, player, CommandKind.Build, key, x: x, y: y);
        var b = w.Buildings.Last();
        Run(w, 200, () => b.Done, w.Monsters.Clear);
        Assert.True(b.Done);
        return b;
      }
    throw new InvalidOperationException("no room");
  }

  static List<Hero> Heroes(World w, int player, int count)
  {
    var hall = Guild(w, player);
    for (int i = 0; i < count; i++) Send(w, player, CommandKind.Recruit, target: hall.Id);
    var k = w.Kingdoms[player];
    Run(w, 200, () => w.Heroes.Count(h => h.Kingdom == k) >= count, w.Monsters.Clear);
    return w.Heroes.FindAll(h => h.Kingdom == k);
  }

  [Theory]
  [InlineData(2, "vale")] [InlineData(3, "frost")] [InlineData(4, "ember")] [InlineData(4, "gloom")]
  public void EveryoneStartsApartWithLairsAround(int players, string region)
  {
    for (int seed = 1; seed <= 10; seed++)
    {
      var w = New(MatchMode.Allied, players, seed, region);
      Assert.Equal(players, w.Kingdoms.Count);
      foreach (var k in w.Kingdoms)
      {
        Assert.True(k.Seen(k.Keep.X, k.Keep.Y));
        Assert.InRange(k.Keep.X, 600, Map.Width - 600);
        Assert.InRange(k.Keep.Y, 600, Map.Height - 600);
        Assert.All(w.Kingdoms.Where(o => o != k), o => Assert.True(o.Keep.Distance(k.Keep) > 1800));
        Assert.All(w.Lairs, l => Assert.True(l.Distance(k.Keep) > 450, l.Name + " is " + l.Distance(k.Keep) + " from a Keep"));
        Assert.Contains(w.Lairs, l => l.Distance(k.Keep) < 1500);
        Assert.Contains(w.Buildings, b => b.Kingdom == k && b.Type.Key == "house");
      }
      Assert.True(w.LairsLeft >= w.Region.Lairs.Length);
    }
  }

  [Fact]
  public void AlliesShareWhatTheySee()
  {
    var allied = New(MatchMode.Allied, 2);
    Assert.True(allied.Kingdoms[0].Seen(allied.Kingdoms[1].Keep.X, allied.Kingdoms[1].Keep.Y));
    var rivals = New(MatchMode.Rivals, 2);
    Assert.False(rivals.Kingdoms[0].Seen(rivals.Kingdoms[1].Keep.X, rivals.Kingdoms[1].Keep.Y));
  }

  [Fact]
  public void AlliesWinTogetherWhenTheLastLairFalls()
  {
    var w = New(MatchMode.Allied, 2);
    var hero = Heroes(w, 0, 1)[0];
    foreach (var l in w.Lairs.ToArray()) if (!l.Type.Invulnerable && !l.Type.Outbuilding) l.Hp = 1;
    Run(w, 900, () => false, () =>
    {
      w.Monsters.Clear();
      var next = w.Lairs.Find(l => !l.Type.Town && !l.Type.Outbuilding);
      if (next == null) return;
      next.Hp = 1; hero.Hp = hero.MaxHp; hero.FearFor = 0; hero.Inside = false;
      hero.X = next.X + next.Radius; hero.Y = next.Y; hero.Foe = next;
    });
    Assert.True(w.Over);
    Assert.All(w.Kingdoms, k => Assert.True(w.WonBy(k)));
  }

  [Fact]
  public void AnAllysFallDoesNotEndTheGame()
  {
    var w = New(MatchMode.Allied, 2);
    Fell(w, 1);
    Assert.False(w.Over);
    Assert.True(w.Kingdoms[1].Lost);
    Assert.DoesNotContain(w.Buildings, b => b.Kingdom == w.Kingdoms[1]);
    Assert.DoesNotContain(w.Townsfolk, t => t.Kingdom == w.Kingdoms[1]);
    Fell(w, 0);
    Assert.True(w.Over);
    Assert.All(w.Kingdoms, k => Assert.False(w.WonBy(k)));
  }

  static void Fell(World w, int player) { var keep = w.Kingdoms[player].Keep; keep.Hp = .01f; keep.BurnFor = 5; Run(w, 2); }

  [Fact]
  public void TheLastRivalStandingWins()
  {
    var w = New(MatchMode.Rivals, 3);
    Fell(w, 0);
    Assert.False(w.Over);
    Fell(w, 2);
    Assert.True(w.Over);
    Assert.Equal(new[] { false, true, false }, w.Kingdoms.Select(w.WonBy));
  }

  [Fact]
  public void ResigningIsLosing()
  {
    var w = New(MatchMode.Rivals, 2);
    Send(w, 0, CommandKind.Resign);
    Assert.True(w.Over && w.WonBy(w.Kingdoms[1]) && !w.WonBy(w.Kingdoms[0]));
    var solo = new World(new MatchSetup());
    Send(solo, 0, CommandKind.Resign);
    Assert.False(solo.Over || solo.Kingdoms[0].Lost);
  }

  [Fact]
  public void NobodyCanOrderSomeoneElsesTown()
  {
    var w = New(MatchMode.Allied, 2);
    var hall = Guild(w, 1);
    int gold = w.Kingdoms[1].Gold;
    Send(w, 0, CommandKind.Recruit, target: hall.Id);
    Send(w, 0, CommandKind.Demolish, target: hall.Id);
    Assert.True(hall.Standing);
    Assert.Equal(0, hall.Training);
    Assert.Equal(gold, w.Kingdoms[1].Gold);
  }

  [Fact]
  public void RivalHeroesFightWhereTheyMeet()
  {
    var w = New(MatchMode.Rivals, 2);
    var mine = Heroes(w, 0, 3);
    var theirs = Heroes(w, 1, 1)[0];
    foreach (var h in mine) { h.X = 2880; h.Y = 1200 + 20 * mine.IndexOf(h); h.Hp = h.MaxHp; h.Inside = false; h.Goal = null; h.Foe = null; }
    theirs.X = 2930; theirs.Y = 1220; theirs.Hp = theirs.MaxHp; theirs.Inside = false; theirs.Goal = null; theirs.Gold = 100;
    w.Kingdoms[0].Reveal(2880, 1200, 12, w.Time); w.Kingdoms[1].Reveal(2880, 1200, 12, w.Time);
    Run(w, 10, () => mine.Exists(h => h.Foe == theirs) || theirs.Dead, w.Monsters.Clear);
    Assert.True(mine.Exists(h => h.Foe == theirs) || theirs.Dead);
    theirs.Hp = 1;
    float gold = mine.Sum(h => h.Gold);
    theirs.StunnedUntil = w.Time + 60;
    Run(w, 20, () => theirs.Dead, () => { w.Monsters.Clear(); foreach (var h in mine) { h.FearFor = 0; h.Foe = theirs; } });
    Assert.True(theirs.Dead);
    Assert.True(mine.Sum(h => h.Gold) >= gold + 50);
    Assert.Contains(w.Kingdoms[1].Unburied, g => g.Cause.Contains("of " + w.Kingdoms[0].Name));
  }

  [Fact]
  public void AlliedHeroesLeaveEachOtherAlone()
  {
    var w = New(MatchMode.Allied, 2);
    var a = Heroes(w, 0, 1)[0];
    var b = Heroes(w, 1, 1)[0];
    Run(w, 60, null, () => { w.Monsters.Clear(); a.X = 2880; a.Y = 1200; b.X = 2900; b.Y = 1200; Assert.NotSame(a.Foe, b); Assert.NotSame(b.Foe, a); });
  }

  [Fact]
  public void ABountySendsHeroesAgainstARivalsTower()
  {
    var w = New(MatchMode.Rivals, 2);
    var tower = Guild(w, 1, "tower");
    var heroes = Heroes(w, 0, 4);
    var k = w.Kingdoms[0];
    Send(w, 0, CommandKind.PostBounty, target: tower.Id, amount: 400);
    Assert.DoesNotContain(w.Bounties, b => b.Kingdom == w.Kingdoms[1]);
    Assert.Contains(w.Bounties, b => b.Target == tower && b.Kingdom == k);
    foreach (var t in w.Townsfolk) if (t.Kingdom == w.Kingdoms[1] && t.Role == TownRole.Guard) t.Dead = true;
    foreach (var h in heroes) { h.X = tower.X + 60; h.Y = tower.Y + 20 * heroes.IndexOf(h); h.Inside = false; h.Goal = null; h.Foe = null; }
    Run(w, 120, () => tower.Dead, () => { w.Monsters.Clear(); w.Townsfolk.RemoveAll(t => t.Kingdom == w.Kingdoms[1]); foreach (var h in heroes) h.Hp = h.MaxHp; });
    Assert.True(tower.Dead);
    Assert.DoesNotContain(w.Bounties, b => !b.Done);
  }

  [Fact]
  public void AlliesCantBeTargets()
  {
    var w = New(MatchMode.Allied, 2);
    int gold = w.Kingdoms[0].Gold;
    Send(w, 0, CommandKind.PostBounty, target: w.Kingdoms[1].Keep.Id, amount: 100);
    Assert.Empty(w.Bounties);
    Assert.Equal(gold, w.Kingdoms[0].Gold);
  }

  [Fact]
  public void MathsAreRight()
  {
    for (float x = -30; x < 30; x += .0371f)
    {
      Close(Math.Sin(x), Maths.Sin(x));
      Close(Math.Cos(x), Maths.Cos(x));
      Close(1, Maths.Exp(x) / Math.Exp(x));
      Close(1, Maths.Pow(Math.Abs(x) + .01f, x / 10) / Math.Pow(Math.Abs(x) + .01f, x / 10));
      foreach (float y in new[] { -7f, -.2f, 0, .3f, 9 }) Close(Math.Atan2(y, x), Maths.Atan2(y, x));
    }

    static void Close(double right, double got) => Assert.True(Math.Abs(right - got) < 2e-6, got + " instead of " + right);
  }
}
