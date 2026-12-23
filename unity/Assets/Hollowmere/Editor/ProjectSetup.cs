using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Hollowmere.EditorTools
{
  /// <summary>Gets the project ready the first time it is opened: makes the scene, adds it to the build and names the game.</summary>
  [InitializeOnLoad]
  public static class ProjectSetup
  {
    const string Scene = "Assets/Hollowmere/Main.unity", Output = "Builds/Windows/Banners of Hollowmere.exe";

    static ProjectSetup() { EditorApplication.delayCall += FirstTime; }

    static void FirstTime()
    {
      if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(Scene)) return;
      SetUp();
    }

    [MenuItem("Hollowmere/Set up project")]
    static void SetUp()
    {
      if (!File.Exists(Scene))
      {
        // the game builds everything in code, so the scene only needs the default camera
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, Scene);
      }
      EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
      PlayerSettings.productName = "Banners of Hollowmere";
      PlayerSettings.runInBackground = false;
      PlayerSettings.resizableWindow = true;
      AssetDatabase.SaveAssets();
    }

    [MenuItem("Hollowmere/Build for Windows")]
    static void BuildWindows()
    {
      SetUp();
      var report = BuildPipeline.BuildPlayer(new[] { Scene }, Output, BuildTarget.StandaloneWindows64, BuildOptions.None);
      if (report.summary.result == BuildResult.Succeeded) EditorUtility.RevealInFinder(Output);
      else Debug.LogError("The Windows build failed. If Windows is not listed in Build Profiles, add Windows Build Support in Unity Hub.");
    }
  }

  /// <summary>Import settings for the game's pictures: exact size, sharp and with see-through edges.</summary>
  public sealed class PictureImport : AssetPostprocessor
  {
    void OnPreprocessTexture()
    {
      if (!assetPath.StartsWith("Assets/Hollowmere/Resources/Sprites/")) return;
      var importer = (TextureImporter)assetImporter;
      importer.textureType = TextureImporterType.Default;
      importer.npotScale = TextureImporterNPOTScale.None;
      importer.mipmapEnabled = true; // keeps them smooth when zoomed far out
      importer.alphaIsTransparency = true;
      importer.wrapMode = TextureWrapMode.Clamp;
      importer.filterMode = FilterMode.Trilinear;
      importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
  }
}
