using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Hollowmere.Sim;
using Xunit;

/// <summary>What the end screen tells about a game.</summary>
public class EpilogueTests
{
  static World NewGame(int seed = 3, int players = 1, MatchMode mode = MatchMode.Solo) => new World(new MatchSetup { Seed = seed, Region = "vale", Players = players, Mode = mode });

  static void Run(World w, float seconds) { for (int i = 0; i < seconds * 30 && !w.Over; i++) { w.Tick(); w.Events.Clear(); } }

  static Hero Hire(World w, Kingdom k)
  {
    k.Gold += 1000;
    var hall = w.Buildings.Find(b => b.Kingdom == k && b.Type.Key == "hall");
    for (float ring = 130; hall == null && ring < 900; ring += 10)
      for (int i = 0; i < 24 && hall == null; i++)
      {
        float x = k.Keep.X + MathF.Cos(i * MathF.PI / 12) * ring, y = k.Keep.Y + MathF.Sin(i * MathF.PI / 12) * ring;
        if (w.BuildProblem(k, "hall", x, y) != null) continue;
        w.Submit(new Command { Kind = CommandKind.Build, Player = w.Kingdoms.IndexOf(k), Key = "hall", X = x, Y = y });
        w.Tick();
        hall = w.Buildings.Last();
      }
    if (!hall.Done) { hall.Done = true; hall.Hp = hall.MaxHp; }
    int before = k.Roll.Count;
    w.Submit(new Command { Kind = CommandKind.Recruit, Player = w.Kingdoms.IndexOf(k), Target = hall.Id });
    for (int i = 0; i < 3000 && k.Roll.Count == before; i++) w.Tick();
    return k.Roll.Last();
  }

  /// <summary>One blow that nothing survives, by the game's own rules.</summary>
  static void Hit(World w, Entity target, Entity source)
  {
    target.Hp = 1;
    typeof(World).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(w, new object[] { target, 50f, source, null, false, null, 0f });
  }

  /// <summary>Puts a monster beside a hero who is nearly dead and waits for the end.</summary>
  static Monster KillWith(World w, Hero h, string kind)
  {
    h.X = 200; h.Y = 200; h.Pack.Clear();
    var m = new Monster { Id = 900000 + h.Id, Type = GameData.Monsters[kind], X = 205, Y = 200, Level = 3, Hp = 5000, MaxHp = 5000, Xp = 60 }; // the kill takes it to level 4
    w.Monsters.Add(m);
    Hit(w, h, m);
    Assert.True(h.Dead);
    Assert.Equal(4, m.Level);
    m.Dead = true;
    w.Tick();
    return m;
  }

  [Fact]
  public void TheScariestMonsterKilledTheMostHeroes()
  {
    var w = NewGame();
    var k = w.Kingdoms[0];
    foreach (string kind in new[] { "rat", "ghoul", "ghoul" }) KillWith(w, Hire(w, k), kind);
    var story = new Epilogue(w, k);
    Assert.Equal(GameData.Monsters["ghoul"].Name, story.Scariest.Name);
    Assert.Equal(2, story.Scariest.HeroesKilled);
    Assert.Contains(story.Tales, t => t.Title == "Scariest monster" && t.About == story.Scariest.Name && t.Detail == "killed 2 heroes");
  }

  [Fact]
  public void NothingIsScaryWhenNobodyDied()
  {
    var w = NewGame();
    Hire(w, w.Kingdoms[0]);
    var story = new Epilogue(w, w.Kingdoms[0]);
    Assert.Null(story.Scariest);
    Assert.DoesNotContain(story.Tales, t => t.Title == "Scariest monster");
  }

  [Fact]
  public void TheLedgerSaysWhatKilledAHeroAndWhen()
  {
    var w = NewGame();
    var k = w.Kingdoms[0];
    var fallen = Hire(w, k);
    var living = Hire(w, k);
    int day = w.Day;
    KillWith(w, fallen, "rat");
    var story = new Epilogue(w, k);
    var row = story.Heroes.Single(r => r.Hero == fallen);
    Assert.Equal("Slain by " + World.AOrAn(GameData.Monsters["rat"].Name) + " (level 3)", row.Fate);
    Assert.Equal(day, row.Day);
    Assert.Equal("Survived", story.Heroes.Single(r => r.Hero == living).Fate);
    var type = Assert.Single(story.Classes);
    Assert.Equal((2, 1), (type.Hired, type.Fallen));
  }

  [Fact]
  public void AHeroFromAnOlderSaveIsLookedUpOnTheGravestone()
  {
    var w = NewGame();
    var h = Hire(w, w.Kingdoms[0]);
    KillWith(w, h, "rat");
    h.Fate = null; h.FellAt = -1;
    var row = Assert.Single(new Epilogue(w, w.Kingdoms[0]).Heroes);
    Assert.StartsWith("Slain by ", row.Fate);
    Assert.True(row.Day > 0);
  }

  [Fact]
  public void TheMostBoughtItemCountsEveryClass()
  {
    var w = NewGame();
    var k = w.Kingdoms[0];
    string tonic = GameData.Items["tonic"].Name, ration = GameData.Items["ration"].Name;
    ClassTally a = new ClassTally(), b = new ClassTally();
    a.Bought[ration] = 3; a.Bought[tonic] = 2; b.Bought[tonic] = 2;
    k.Ledger.Classes["A"] = a; k.Ledger.Classes["B"] = b;
    var tale = new Epilogue(w, k).Tales.Single(t => t.Title == "Most bought item");
    Assert.Equal((tonic, "4 bought", GameData.Items["tonic"]), (tale.About, tale.Detail, tale.Item));
  }

  [Fact]
  public void HeroesWhoGoDownWithTheirKeepDidNotFall()
  {
    var w = NewGame(players: 2, mode: MatchMode.Rivals);
    var k = w.Kingdoms[1];
    var h = Hire(w, k);
    Hit(w, k.Keep, null);
    Assert.True(k.Lost && h.Dead);
    var story = new Epilogue(w, k);
    Assert.Equal("Lost with the Crown Keep", Assert.Single(story.Heroes).Fate);
    Assert.Equal(0, Assert.Single(story.Classes).Fallen);
  }

  [Fact]
  public void AFullGameAddsUpAndSurvivesASave()
  {
    var w = NewGame(5);
    var k = w.Kingdoms[0];
    for (int i = 0; i < 4; i++) Hire(w, k);
    for (int i = 0; i < 40 && !w.Over; i++) { Run(w, 30); if (!w.Over && k.HeroesHired < 30) Hire(w, k); }
    Assert.True(k.HeroesFallen > 0);
    Check(w);
    var save = new MemoryStream();
    SaveGame.Write(w, save);
    Check(SaveGame.Read(new MemoryStream(save.ToArray())));

    static void Check(World w)
    {
      var k = w.Kingdoms[0];
      uint before = w.Fingerprint();
      var story = new Epilogue(w, k);
      Assert.Equal(before, w.Fingerprint());
      Assert.Equal(k.HeroesHired, story.Heroes.Count);
      Assert.Equal(k.HeroesFallen, story.Classes.Sum(c => c.Fallen));
      Assert.Equal(k.HeroesFallen, story.Heroes.Count(r => r.Fate != "Survived"));
      Assert.Equal(k.Roll.Sum(h => h.Kills), story.SlainByHeroes);
      Assert.Equal(w.Tally.Monsters.Values.Sum(t => t.Killed), story.MonstersSlain);
      Assert.All(story.Heroes, r => Assert.False(string.IsNullOrEmpty(r.Fate)));
    }
  }
}
