using System;
using System.Globalization;
using System.IO;
using Hollowmere.Sim;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Keeps a recording of every game in a folder called "replay" beside the game: next to the .exe, or in the project folder when playing in the editor.</summary>
  public static class Recordings
  {
    const string OnKey = "record games";

    /// <summary>Takes effect from the next game on.</summary>
    public static bool On
    {
      get => PlayerPrefs.GetInt(OnKey, 1) == 1;
      set { PlayerPrefs.SetInt(OnKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    static string folder;

    /// <summary>Beside the game if Windows allows it, and otherwise where the saves are.</summary>
    static string Folder()
    {
      if (folder != null && Directory.Exists(folder)) return folder;
      string beside = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "replay");
      try
      {
        Directory.CreateDirectory(beside);
        string trial = Path.Combine(beside, ".trial");
        File.WriteAllText(trial, "");
        File.Delete(trial);
        return folder = beside;
      }
      catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { }
      string saves = Path.Combine(Application.persistentDataPath, "replay");
      Directory.CreateDirectory(saves);
      return folder = saves;
    }

    public static void Begin(World world, int player)
    {
      if (!On) return;
      string name = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture) + "_" + world.Region.Key + ".jsonl";
      // others may read the file while it is being written
      new Recorder(world, player, name, () => new StreamWriter(new FileStream(Path.Combine(Folder(), name), FileMode.CreateNew, FileAccess.Write, FileShare.Read)) { AutoFlush = true });
    }

    public static void OpenFolder()
    {
      try { Application.OpenURL(new Uri(Folder()).AbsoluteUri); }
      catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("The replay folder can't be opened. " + e.Message); }
    }
  }
}
