using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Flags Meta Interaction SDK grab components that are set up wrong.
//
// It finds them by type name and reads their serialized fields, so the scanner still
// compiles in projects that don't have the SDK. Field names checked against SDK 205.0.0.
public class GrabCheck : ISceneCheck
{
    private const string GrabbableType = "Oculus.Interaction.Grabbable";

    // The components a controller or hand actually grabs.
    private static readonly string[] InteractableTypes =
    {
        "Oculus.Interaction.GrabInteractable",              // controller
        "Oculus.Interaction.HandGrab.HandGrabInteractable", // hand
        "Oculus.Interaction.DistanceGrabInteractable",
        "Oculus.Interaction.HandGrab.DistanceHandGrabInteractable"
    };

    public string Name => "Grab Setup";

    public void Run(GameObject go, List<Issue> issues)
    {
        foreach (MonoBehaviour component in go.GetComponents<MonoBehaviour>())
        {
            if (component == null) continue; // missing script, reported by MissingScriptCheck

            if (Array.Exists(InteractableTypes, name => IsType(component, name)))
                CheckInteractable(component, issues);
            else if (IsType(component, GrabbableType))
                CheckGrabbable(component, issues);
        }
    }

    private void CheckInteractable(MonoBehaviour component, List<Issue> issues)
    {
        var fields = new SerializedObject(component);
        SerializedProperty rigidbodyField = fields.FindProperty("_rigidbody");
        SerializedProperty linkField = fields.FindProperty("_pointableElement");
        string type = component.GetType().Name;

        if (rigidbodyField != null)
        {
            var body = rigidbodyField.objectReferenceValue as Rigidbody;
            if (body == null)
            {
                Add(issues, component, Severity.Critical, $"({type} has no Rigidbody)",
                    "The SDK needs a Rigidbody to detect the grab, so this object can't be grabbed.",
                    "Add a Rigidbody and drag it into the component's Rigidbody field.");
            }
            // Same search the SDK does: colliders on the Rigidbody and its active children.
            else if (body.GetComponentsInChildren<Collider>(!body.gameObject.activeInHierarchy).Length == 0)
            {
                Add(issues, component, Severity.Critical, $"({type}: no Collider under Rigidbody '{body.name}')",
                    "Without a collider there is nothing for a hand or controller to touch.",
                    "Add a collider to the object with the Rigidbody, or to one of its children.");
            }
        }

        if (linkField != null && linkField.objectReferenceValue == null)
        {
            Add(issues, component, Severity.Warning, $"({type} is not linked to a Grabbable)",
                "The grab can register, but the object won't follow the hand.",
                "Add a Grabbable and drag it into the component's Pointable Element field.");
        }
    }

    // A Grabbable only moves the object. Something else has to detect the grab.
    private void CheckGrabbable(MonoBehaviour grabbable, List<Issue> issues)
    {
        foreach (MonoBehaviour other in grabbable.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (other == null || other == grabbable) continue;

            SerializedProperty link = new SerializedObject(other).FindProperty("_pointableElement");
            if (link != null && link.objectReferenceValue == grabbable) return;
        }

        Add(issues, grabbable, Severity.Info, "(nothing on it or its children uses this Grabbable)",
            "Unless something elsewhere in the scene uses it, this object can't be grabbed.",
            "Add a GrabInteractable (controllers) or HandGrabInteractable (hands) and link it.");
    }

    private void Add(List<Issue> issues, Component component, Severity severity,
        string details, string why, string howToFix)
    {
        var issue = new Issue
        {
            Severity = severity,
            Category = Name,
            Details = details,
            Why = why,
            HowToFix = howToFix
        };
        issue.Objects.Add(component.gameObject);
        issues.Add(issue);
    }

    // True if the component is this type or inherits from it.
    private static bool IsType(Component component, string fullName)
    {
        for (Type type = component.GetType(); type != null; type = type.BaseType)
        {
            if (type.FullName == fullName) return true;
        }
        return false;
    }
}
