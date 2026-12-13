using System.Collections.Generic;
using UnityEngine;

// The shared shape of every check. A new check is a new class plus one line
// in SceneScanner.Scan.
public interface ISceneCheck
{
    // Used as the category of its findings, and to list the checks that passed.
    string Name { get; }

    // Look at one GameObject and add any problems found to the list.
    void Run(GameObject go, List<Issue> issues);
}
