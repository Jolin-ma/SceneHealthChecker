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
    public GameObject Target;   // where
    public string Category;     // what kind of problem
    public string Details;      // what was measured
    public string Why;          // why it matters
    public string HowToFix;
}
