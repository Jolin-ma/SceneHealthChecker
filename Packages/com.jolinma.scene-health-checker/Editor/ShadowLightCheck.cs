using System.Collections.Generic;
using UnityEngine;

// Flags active lights that calculate shadows while the game runs.
public class ShadowLightCheck : ISceneCheck
{
    public string Name => "Realtime Shadows";

    public void Run(GameObject go, List<Issue> issues)
    {
        if (!go.TryGetComponent(out Light light) || !light.isActiveAndEnabled) return;
        if (light.shadows == LightShadows.None || light.lightmapBakeType == LightmapBakeType.Baked) return;

        // A point light renders its shadow map in six directions, so it costs the most.
        var issue = new Issue
        {
            Severity = Severity.Warning,
            Category = Name,
            Details = $"({light.type} light, {light.lightmapBakeType})",
            Why = "Realtime shadows redraw shadow-casting objects every frame. Point lights do it six times.",
            HowToFix = "In the Light's Inspector, set Mode to Baked, or set Shadow Type to No Shadows.",
            Size = light.type == LightType.Point ? 6 : 1
        };
        issue.Objects.Add(go);
        issues.Add(issue);
    }
}
