using System.Collections.Generic;
using UnityEngine;

// How urgent a finding is. Listed from most to least urgent, which is also the sort order.
public enum Severity
{
    Critical,
    Warning,
    Info
}

// One problem found by a scan. Every check produces these, so the list UI
// doesn't need to know which check found what.
public class Issue
{
    public Severity Severity;
    public string Category;     // what kind of problem
    public string Details;      // what was measured
    public string Why;          // why it matters
    public string HowToFix;
    public long Size;           // triangles or pixels, so the biggest problems list first

    // Where. Usually one object; a shared texture lists every object that uses it.
    public readonly List<GameObject> Objects = new List<GameObject>();

    // "Room/Shelf/Jar", as shown in the Hierarchy.
    public static string PathOf(GameObject go)
    {
        if (go == null) return "(deleted)";

        Transform t = go.transform;
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
