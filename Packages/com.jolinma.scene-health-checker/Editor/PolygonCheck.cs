using System.Collections.Generic;
using UnityEngine;

// Flags meshes over the triangle budget, and totals the triangles it sees.
public class PolygonCheck : ISceneCheck
{
    private readonly int _triangleBudget;

    public string Name => "High Poly";

    // Triangles in every object checked so far, for the summary line.
    public long TotalTriangles { get; private set; }

    public PolygonCheck(int triangleBudget)
    {
        _triangleBudget = triangleBudget;
    }

    public void Run(GameObject go, List<Issue> issues)
    {
        Mesh mesh = null;
        if (go.TryGetComponent(out MeshFilter filter)) mesh = filter.sharedMesh;
        else if (go.TryGetComponent(out SkinnedMeshRenderer skinned)) mesh = skinned.sharedMesh;
        if (mesh == null) return;

        long triangles = GetTriangleCount(mesh);
        TotalTriangles += triangles;

        if (triangles <= _triangleBudget) return;

        var issue = new Issue
        {
            Severity = Severity.Warning,
            Category = Name,
            Details = $"({triangles:N0} tris, budget {_triangleBudget:N0})",
            Why = "Every triangle costs GPU time each frame, and VR draws the scene for both eyes.",
            HowToFix = "Reduce the mesh in a 3D tool, or swap in a lower-detail version.",
            Size = triangles
        };
        issue.Objects.Add(go);
        issues.Add(issue);
    }

    // Reads index counts from the submesh descriptors instead of mesh.triangles,
    // which would allocate a copy of the whole index buffer for every mesh.
    private static long GetTriangleCount(Mesh mesh)
    {
        long count = 0;
        for (int sub = 0; sub < mesh.subMeshCount; sub++)
        {
            if (mesh.GetTopology(sub) == MeshTopology.Triangles)
                count += mesh.GetIndexCount(sub) / 3;
        }
        return count;
    }
}
