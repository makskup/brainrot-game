using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BrainrotYandexBuildTools
{
    private const string OutputPath = "Build/Yandex";
    private const string ArchivePath = "Build/Brainrot-Yandex-upload.zip";
    private const string TemplateName = "PROJECT:BrainrotYandex";

    [MenuItem("Tools/Brainrot Yandex/Build Upload Zip")]
    public static void BuildUploadZip()
    {
        BuildWebGL(true);
    }

    [MenuItem("Tools/Brainrot Yandex/Build Local WebGL")]
    public static void BuildLocalWebGL()
    {
        BuildWebGL(false);
    }

    private static void BuildWebGL(bool createZip)
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            Debug.LogError("Could not switch build target to WebGL.");
            return;
        }

        PlayerSettings.WebGL.template = TemplateName;
        Directory.CreateDirectory(OutputPath);

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("Build Settings has no enabled scenes.");
            return;
        }

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Brainrot Yandex WebGL build failed: " + report.summary.result);
            return;
        }

        PatchLoaderText();

        if (createZip)
            WriteUploadArchive();

        Debug.Log("Brainrot Yandex WebGL build is ready: " + Path.GetFullPath(OutputPath));
    }

    [MenuItem("Tools/Brainrot Yandex/Open Build Folder")]
    public static void OpenBuildFolder()
    {
        Directory.CreateDirectory(OutputPath);
        EditorUtility.RevealInFinder(Path.GetFullPath(OutputPath));
    }

    private static void PatchLoaderText()
    {
        string loaderPath = Path.Combine(OutputPath, "Build", "Yandex.loader.js");
        if (!File.Exists(loaderPath))
            return;

        string content = File.ReadAllText(loaderPath);
        const string url = "https://bugzilla.mozilla.org/show_bug.cgi?id=1670675";
        if (!content.Contains(url))
            return;

        content = content.Replace(
            "See <a href=\"" + url + "\">" + url + "</a> for more information.",
            "See Mozilla Bugzilla issue 1670675 for more information.");
        content = content.Replace(url, "Mozilla Bugzilla issue 1670675");
        File.WriteAllText(loaderPath, content);
    }

    private static void WriteUploadArchive()
    {
        string outputFullPath = Path.GetFullPath(OutputPath);
        string archiveFullPath = Path.GetFullPath(ArchivePath);

        if (File.Exists(archiveFullPath))
            File.Delete(archiveFullPath);

        Directory.CreateDirectory(Path.GetDirectoryName(archiveFullPath));

        using ZipArchive archive = ZipFile.Open(archiveFullPath, ZipArchiveMode.Create);
        foreach (string filePath in Directory.GetFiles(outputFullPath, "*", SearchOption.AllDirectories))
        {
            string entryName = Path.GetRelativePath(outputFullPath, filePath).Replace('\\', '/');
            archive.CreateEntryFromFile(filePath, entryName, System.IO.Compression.CompressionLevel.Optimal);
        }

        Debug.Log("Brainrot Yandex upload archive: " + archiveFullPath);
    }
}
