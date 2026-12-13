using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Flags objects with a component whose script can no longer be found.
public class MissingScriptCheck : ISceneCheck
{
    public void Run(GameObject go, List<Issue> issues)
    {
        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missing == 0) return;

        issues.Add(new Issue
        {
            Severity = Severity.Critical,
            Target = go,
            Category = "Missing Script",
            Details = $"({missing} missing)",
            Why = "The component does nothing, so whatever it was meant to do is broken.",
            HowToFix = "Select the object. In the Inspector, assign the right script or remove the component."
        });
    }
}
