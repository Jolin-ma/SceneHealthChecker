using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Flags textures whose largest side exceeds the limit. A texture is one problem with
// one fix, so it is reported once, with every object that uses it.
public class TextureCheck : ISceneCheck
{
    private readonly int _maxTextureSize;

    // Textures already reported in this scan.
    private readonly Dictionary<Texture, Issue> _reported = new Dictionary<Texture, Issue>();

    public string Name => "Big Texture";

    public TextureCheck(int maxTextureSize)
    {
        _maxTextureSize = maxTextureSize;
    }

    public void Run(GameObject go, List<Issue> issues)
    {
        if (!go.TryGetComponent(out Renderer renderer)) return;

        foreach (Material material in renderer.sharedMaterials)
        {
            if (material == null) continue;

            // Ask the material which texture slots its shader has (_BaseMap, _BumpMap, ...)
            // instead of hardcoding names, so this works with any shader.
            foreach (string slot in material.GetTexturePropertyNames())
            {
                Texture tex = material.GetTexture(slot);
                if (tex == null) continue;

                // tex.width/height are the IMPORTED size (after the import Max Size is applied).
                if (Mathf.Max(tex.width, tex.height) <= _maxTextureSize) continue;

                if (!_reported.TryGetValue(tex, out Issue issue))
                {
                    issue = CreateIssue(tex);
                    _reported.Add(tex, issue);
                    issues.Add(issue);
                }

                // The same texture can be in several slots on one object.
                if (!issue.Objects.Contains(go)) issue.Objects.Add(go);
            }
        }
    }

    private Issue CreateIssue(Texture tex)
    {
        // Textures inside a model file share names like "image_0", so show the file too.
        string path = AssetDatabase.GetAssetPath(tex);
        bool insideModel = path.EndsWith(".glb") || path.EndsWith(".gltf") || path.EndsWith(".fbx");
        string name = insideModel ? $"{tex.name} in {Path.GetFileName(path)}" : tex.name;

        return new Issue
        {
            Severity = Severity.Warning,
            Category = Name,
            Details = $"({name} {tex.width}x{tex.height}, max {_maxTextureSize})",
            Why = "Large textures use more memory and bandwidth, which standalone headsets have little of.",
            HowToFix = insideModel
                ? "This texture is inside a model file. Resize it in a 3D tool, or extract it and lower its Max Size."
                : "Select the texture asset and lower Max Size in its import settings.",
            Size = (long)tex.width * tex.height
        };
    }
}
