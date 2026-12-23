using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the files that are uploaded to itch.io. The results are in the Builds folder of the project.
public static class ReleaseBuild
{
    private const string BuildFolder = "Builds";

    [MenuItem("Cursed Cursor/Build for Web")]
    public static void BuildWeb()
    {
#if UNITY_WEBGL
        UnityEditor.WebGL.UserBuildSettings.codeOptimization = UnityEditor.WebGL.WasmCodeOptimization.DiskSizeLTO;

        Build(BuildTarget.WebGL, "Web", "");
#else
        Debug.LogError("Install Web Build Support in Unity Hub and switch to Web in File > Build Profiles before building for Web.");
#endif
    }

    [MenuItem("Cursed Cursor/Build for Windows")]
    public static void BuildWindows()
    {
        Build(BuildTarget.StandaloneWindows64, "Windows", PlayerSettings.productName + ".exe");
    }

    private static void Build(BuildTarget target, string platform, string fileName)
    {
        string folder = Path.Combine(BuildFolder, platform);

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, true);
        }

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = Path.Combine(folder, fileName),
            target = target
        });

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception($"{platform} build: {report.summary.result}");
        }

        // Debug files that are not for the players
        foreach (string debugFolder in Directory.GetDirectories(folder, "*DoNotShip"))
        {
            Directory.Delete(debugFolder, true);
        }

        string zip = Path.Combine(BuildFolder, $"CursedCursor-{PlayerSettings.bundleVersion}-{platform}.zip");
        File.Delete(zip);
        ZipFile.CreateFromDirectory(folder, zip);
        Debug.Log($"{platform} build is ready: {zip}");
    }
}
