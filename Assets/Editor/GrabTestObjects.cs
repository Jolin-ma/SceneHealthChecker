using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Test helper for this sample project: builds one good and four broken grab objects,
// so GrabCheck can be tried without a headset. Undo (Ctrl+Z) removes them.
public static class GrabTestObjects
{
    [MenuItem("Tools/Scene Health Checker Tests/Create Grab Test Objects")]
    public static void Create()
    {
        Type grabbable = Find("Oculus.Interaction.Grabbable");
        Type controllerGrab = Find("Oculus.Interaction.GrabInteractable");
        Type handGrab = Find("Oculus.Interaction.HandGrab.HandGrabInteractable");
        if (grabbable == null || controllerGrab == null || handGrab == null)
        {
            Debug.LogWarning("Meta Interaction SDK is not installed, so no test objects were created.");
            return;
        }

        var parent = new GameObject("GrabTests");

        // Set up correctly: should not be reported.
        GameObject good = Cube(parent, "Good", 0);
        Component moves = good.AddComponent(grabbable);
        Link(good.AddComponent(controllerGrab), good.GetComponent<Rigidbody>(), moves);
        Link(good.AddComponent(handGrab), good.GetComponent<Rigidbody>(), moves);

        // Critical: no Rigidbody assigned.
        GameObject noBody = Cube(parent, "NoRigidbody", 1);
        Link(noBody.AddComponent(controllerGrab), null, noBody.AddComponent(grabbable));
        UnityEngine.Object.DestroyImmediate(noBody.GetComponent<Rigidbody>());

        // Critical: nothing to touch.
        GameObject noCollider = Cube(parent, "NoCollider", 2);
        UnityEngine.Object.DestroyImmediate(noCollider.GetComponent<Collider>());
        Link(noCollider.AddComponent(handGrab), noCollider.GetComponent<Rigidbody>(),
            noCollider.AddComponent(grabbable));

        // Warning: grab is not linked to anything that moves the object.
        GameObject notLinked = Cube(parent, "NotLinked", 3);
        Link(notLinked.AddComponent(controllerGrab), notLinked.GetComponent<Rigidbody>(), null);

        // Info: Grabbable with nothing to detect the grab.
        Cube(parent, "OnlyGrabbable", 4).AddComponent(grabbable);

        Undo.RegisterCreatedObjectUndo(parent, "Create grab test objects");
        Selection.activeGameObject = parent;
    }

    private static GameObject Cube(GameObject parent, string name, int index)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent.transform);
        cube.transform.position = new Vector3(index * 0.4f, 1f, 0f);
        cube.transform.localScale = Vector3.one * 0.2f;
        cube.AddComponent<Rigidbody>().isKinematic = true;
        return cube;
    }

    // Sets both fields, overriding whatever the component filled in by itself.
    private static void Link(Component interactable, Rigidbody body, Component grabbable)
    {
        var fields = new SerializedObject(interactable);
        fields.FindProperty("_rigidbody").objectReferenceValue = body;
        fields.FindProperty("_pointableElement").objectReferenceValue = grabbable;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Type Find(string fullName)
    {
        return TypeCache.GetTypesDerivedFrom<MonoBehaviour>().FirstOrDefault(t => t.FullName == fullName);
    }
}
