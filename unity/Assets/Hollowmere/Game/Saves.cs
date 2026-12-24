using System;
using System.IO;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>The saved games on this PC: one file for each slot. The first slot is the game's own, for autosaves.</summary>
  public static class Saves
  {
    public static readonly string[] Slots = { "Autosave", "Slot 1", "Slot 2", "Slot 3" };
    public const int Auto = 0;

    static readonly SaveSummary[] summaries = new SaveSummary[Slots.Length];
    static readonly string[] problems = new string[Slots.Length];
    static bool looked;

    static string Folder => Path.Combine(Application.persistentDataPath, "saves");
    static string FileOf(int slot) => Path.Combine(Folder, (slot == Auto ? "autosave" : "slot" + slot) + ".hollowmere");

    /// <summary>What is in a slot, or null if it is empty or can't be read.</summary>
    public static SaveSummary Summary(int slot) { Look(); return summaries[slot]; }
    /// <summary>Why a slot that holds a file can't be loaded, or null.</summary>
    public static string Problem(int slot) { Look(); return problems[slot]; }
    public static bool Any { get { Look(); return Array.Exists(summaries, s => s != null); } }

    /// <summary>Reads what is in the slots again.</summary>
    public static void Refresh() => looked = false;

    static void Look()
    {
      if (looked) return;
      looked = true;
      for (int i = 0; i < Slots.Length; i++)
      {
        summaries[i] = null; problems[i] = null;
        try { if (File.Exists(FileOf(i))) using (var file = File.OpenRead(FileOf(i))) summaries[i] = SaveGame.ReadSummary(file); }
        catch (Exception e) when (Expected(e)) { problems[i] = e.Message; }
      }
    }

    static bool Expected(Exception e) => e is IOException || e is UnauthorizedAccessException || e is InvalidDataException;

    /// <summary>Returns what went wrong, or null. The old save stays until the new one is complete.</summary>
    public static string Write(World world, int slot)
    {
      try
      {
        Directory.CreateDirectory(Folder);
        string path = FileOf(slot), fresh = path + ".new";
        using (var file = File.Create(fresh)) SaveGame.Write(world, file);
        if (File.Exists(path)) File.Replace(fresh, path, null); else File.Move(fresh, path);
        return null;
      }
      catch (Exception e) when (Expected(e)) { return "The game could not be saved. " + e.Message; }
      finally { Refresh(); }
    }

    /// <summary>Returns the saved game, or null with what went wrong.</summary>
    public static World Read(int slot, out string problem)
    {
      problem = null;
      try { using (var file = File.OpenRead(FileOf(slot))) return SaveGame.Read(file); }
      catch (Exception e) when (Expected(e)) { problem = "This save can't be loaded. " + e.Message; return null; }
    }

    public static void ForgetAutosave()
    {
      try { File.Delete(FileOf(Auto)); }
      catch (Exception e) when (Expected(e)) { }
      Refresh();
    }
  }
}
