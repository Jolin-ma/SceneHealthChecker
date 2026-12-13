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
}

// Runs every check over the open scene(s). It has no UI, so the window, the report
// and later a command-line run can all use the same scan.
public static class SceneScanner
{
    public static ScanResult Scan(int triangleBudget, int maxTextureSize)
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
                .Where(name => issues.All(issue => issue.Category != name))
                .ToList(),
            SceneNames = sceneNames,
            TotalTriangles = polygons.TotalTriangles,
            TriangleBudget = triangleBudget,
            MaxTextureSize = maxTextureSize
        };
    }
}
