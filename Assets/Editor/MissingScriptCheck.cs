using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Flags objects with a component whose script can no longer be found.
public class MissingScriptCheck : ISceneCheck
{
    public string Name => "Missing Script";

    public void Run(GameObject go, List<Issue> issues)
    {
        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missing == 0) return;

        var issue = new Issue
        {
            Severity = Severity.Critical,
            Category = Name,
            Details = $"({missing} missing)",
            Why = "The component does nothing, so whatever it was meant to do is broken.",
            HowToFix = "Select the object. In the Inspector, assign the right script or remove the component.",
            Size = missing
        };
        issue.Objects.Add(go);
        issues.Add(issue);
    }
}
