using System.Collections.Generic;
using UnityEngine;

// The shared shape of every check. The window only knows about this, so a new check
// is a new class plus one line in SceneHealthChecker.Scan.
public interface ISceneCheck
{
    // Look at one GameObject and add any problems found to the list.
    void Run(GameObject go, List<Issue> issues);
}
