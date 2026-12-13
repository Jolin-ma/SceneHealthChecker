using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// What one scan found, and the limits it used.
public class ScanResult
{
    public List<Issue> Issues;
    public List<string> PassedChecks;
    public List<string> SceneNames;
    public long TotalTriangles;
    public int TriangleBudget;
    public int MaxTextureSize;
    public int SceneTriangleBudget;
}

// Runs every check over the open scene(s). It has no UI, so the window, the report
// and later a command-line run can all use the same scan.
public static class SceneScanner
{
    // Low end of the range Meta suggests per frame for Quest 3 and 3S (1.3 to 1.8 million).
    // https://developers.meta.com/vr/documentation/unity/unity-perf/
    public const int Quest3SSceneTriangleBudget = 1300000;

    private const string SceneTrianglesName = "Scene Triangles";

    public static ScanResult Scan(int triangleBudget, int maxTextureSize,
        int sceneTriangleBudget = Quest3SSceneTriangleBudget)
    {
        var issues = new List<Issue>();
        var sceneNames = new List<string>();
        var polygons = new PolygonCheck(triangleBudget);
        ISceneCheck[] checks =
        {
            new MissingScriptCheck(),
            polygons,
            new TextureCheck(maxTextureSize),
            new ShadowLightCheck(),
            new GrabCheck()
        };

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            sceneNames.Add(scene.name);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    foreach (ISceneCheck check in checks)
                        check.Run(t.gameObject, issues);
                }
            }
        }

        // Checked after the loop, because it needs the total.
        if (polygons.TotalTriangles > sceneTriangleBudget)
            issues.Add(SceneTrianglesIssue(polygons.TotalTriangles, sceneTriangleBudget));

        return new ScanResult
        {
            // Most urgent first, then grouped by category with the biggest at the top.
            Issues = issues
                .OrderBy(issue => issue.Severity)
                .ThenBy(issue => issue.Category)
                .ThenByDescending(issue => issue.Size)
                .ToList(),
            PassedChecks = checks
                .Select(check => check.Name)
                .Append(SceneTrianglesName)
                .Where(name => issues.All(issue => issue.Category != name))
                .ToList(),
            SceneNames = sceneNames,
            TotalTriangles = polygons.TotalTriangles,
            TriangleBudget = triangleBudget,
            MaxTextureSize = maxTextureSize,
            SceneTriangleBudget = sceneTriangleBudget
        };
    }

    // A finding about the whole scene, so it has no objects.
    private static Issue SceneTrianglesIssue(long total, int budget)
    {
        return new Issue
        {
            Severity = Severity.Warning,
            Category = SceneTrianglesName,
            Details = $"({total:N0} tris in the scene, budget {budget:N0})",
            Why = "The headset has to hold at least 72 FPS. This counts every mesh in the scene, "
                + "so what is drawn in one frame may be lower, or higher with realtime shadows.",
            HowToFix = "Start with the High Poly findings, then check frame rate on the headset.",
            Size = total
        };
    }
}
