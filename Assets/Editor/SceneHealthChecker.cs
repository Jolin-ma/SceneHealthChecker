using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Editor-only tool window that scans the open scene(s) for common mobile/XR performance problems.
// Shows what the checks find. Each check is its own class (see ISceneCheck).
public class SceneHealthChecker : EditorWindow
{
    private readonly List<Issue> _issues = new List<Issue>();

    // Budgets, editable in the window. Defaults are a starting point for mobile / standalone XR.
    private int _triangleBudget = 10000;
    private int _maxTextureSize = 1024;

    private ListView _resultsList;
    private Label _summaryLabel;
    private Label _detailLabel;

    [MenuItem("Tools/Scene Health Checker")]
    public static void ShowWindow()
    {
        var window = GetWindow<SceneHealthChecker>();
        window.titleContent = new GUIContent("Scene Health");
        window.minSize = new Vector2(320, 240);
    }

    public void CreateGUI()
    {
        var triField = new IntegerField("Triangle budget per object") { value = _triangleBudget };
        triField.RegisterValueChangedCallback(evt => _triangleBudget = Mathf.Max(1, evt.newValue));
        rootVisualElement.Add(triField);

        var texField = new IntegerField("Max texture size (px)") { value = _maxTextureSize };
        texField.RegisterValueChangedCallback(evt => _maxTextureSize = Mathf.Max(1, evt.newValue));
        rootVisualElement.Add(texField);

        var scanButton = new Button(Scan) { text = "Scan Scene" };
        rootVisualElement.Add(scanButton);

        _summaryLabel = new Label("Press Scan Scene to check the open scene(s).");
        _summaryLabel.style.marginTop = 4;
        _summaryLabel.style.marginBottom = 4;
        rootVisualElement.Add(_summaryLabel);

        _resultsList = new ListView
        {
            itemsSource = _issues,
            makeItem = () => new Label(),
            bindItem = (element, index) =>
            {
                Issue issue = _issues[index];
                string name = issue.Target == null ? "(deleted)" : GetPath(issue.Target.transform);
                ((Label)element).text = $"{issue.Severity}: [{issue.Category}] {name}  {issue.Details}";
            },
            selectionType = SelectionType.Single,
            fixedItemHeight = 18
        };
        _resultsList.style.flexGrow = 1;
        _resultsList.selectionChanged += OnRowSelected;
        rootVisualElement.Add(_resultsList);

        _detailLabel = new Label();
        _detailLabel.style.whiteSpace = WhiteSpace.Normal;
        _detailLabel.style.marginTop = 4;
        _detailLabel.style.marginBottom = 4;
        rootVisualElement.Add(_detailLabel);
    }

    // ---------- Scan ----------

    private void Scan()
    {
        _issues.Clear();
        _resultsList.ClearSelection();
        _detailLabel.text = "";

        var polygons = new PolygonCheck(_triangleBudget);
        ISceneCheck[] checks =
        {
            polygons,
            new TextureCheck(_maxTextureSize),
            new MissingScriptCheck()
        };

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    foreach (ISceneCheck check in checks)
                        check.Run(t.gameObject, _issues);
                }
            }
        }

        // Most urgent first. OrderBy keeps the scan order within each severity.
        List<Issue> sorted = _issues.OrderBy(issue => issue.Severity).ToList();
        _issues.Clear();
        _issues.AddRange(sorted);

        _summaryLabel.text = (_issues.Count == 0 ? "No issues found." : $"{_issues.Count} issue(s).")
            + $" Triangles: {polygons.TotalTriangles:N0}";

        _resultsList.Rebuild();
    }

    // ---------- Selection ----------

    private void OnRowSelected(IEnumerable<object> selectedItems)
    {
        foreach (object item in selectedItems)
        {
            if (item is not Issue issue) continue;

            _detailLabel.text = $"Why: {issue.Why}\nHow to fix: {issue.HowToFix}";

            if (issue.Target != null)
            {
                Selection.activeGameObject = issue.Target;
                EditorGUIUtility.PingObject(issue.Target);
            }
        }
    }

    private static string GetPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
