using UnityEngine;

// How urgent a finding is. Listed from most to least urgent.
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
    public GameObject Target;
    public string Category;
    public string Details;
}
