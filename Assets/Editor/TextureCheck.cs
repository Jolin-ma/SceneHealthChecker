using System.Collections.Generic;
using UnityEngine;

// Flags any texture on an object's materials whose largest side exceeds the limit.
public class TextureCheck : ISceneCheck
{
    private readonly int _maxTextureSize;

    public TextureCheck(int maxTextureSize)
    {
        _maxTextureSize = maxTextureSize;
    }

    public void Run(GameObject go, List<Issue> issues)
    {
        if (!go.TryGetComponent(out Renderer renderer)) return;

        // The same texture is often in several slots (or several materials) on one object;
        // report it once.
        var seen = new HashSet<Texture>();
        foreach (Material material in renderer.sharedMaterials)
        {
            if (material == null) continue;

            // Ask the material which texture slots its shader has (_BaseMap, _BumpMap, ...)
            // instead of hardcoding names, so this works with any shader.
            foreach (string slot in material.GetTexturePropertyNames())
            {
                Texture tex = material.GetTexture(slot);
                if (tex == null || !seen.Add(tex)) continue;

                // tex.width/height are the IMPORTED size (after the import Max Size is applied).
                int size = Mathf.Max(tex.width, tex.height);
                if (size > _maxTextureSize)
                {
                    issues.Add(new Issue
                    {
                        Severity = Severity.Warning,
                        Target = go,
                        Category = "Big Texture",
                        Details = $"({tex.name} {tex.width}x{tex.height}, max {_maxTextureSize})",
                        Why = "Large textures use more memory and bandwidth, which standalone headsets have little of.",
                        HowToFix = "Lower Max Size in the texture's import settings. "
                            + "If the texture is inside a model file (.glb), resize it in a 3D tool instead."
                    });
                }
            }
        }
    }
}
