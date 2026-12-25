using System;
using System.IO;
using Hollowmere.Sim;

// dotnet run --project tools/replay -- <recording> [<new recording>]
if (args.Length < 1) { Console.WriteLine("Give the recording to play again, and optionally a file to record the new game in."); return 1; }
var tape = Rerun.Read(args[0]);
if (tape.Version != Release.Version) Console.WriteLine($"Recorded with version {tape.Version}, played again with {Release.Version}.");
var world = new World(tape.Setup);
var recorder = args.Length > 1 ? new Recorder(world, 0, Path.GetFileName(args[1]), () => new StreamWriter(args[1])) : null;
Rerun.Play(tape, recorder, world, out int drifted);
var k = world.Kingdoms[0];
Console.WriteLine($"{(world.Over ? world.Won ? "Won" : "Lost" : "Still going")} at {world.Time / 60:0.0} minutes, {k.HeroesHired} heroes hired, {k.HeroesFallen} fallen, {world.LairsLeft} lairs left.");
Console.WriteLine(drifted < 0 ? "It went exactly as recorded." : $"It differs from the recording from about minute {drifted * World.TickLength / 60:0.0} on.");
return 0;
