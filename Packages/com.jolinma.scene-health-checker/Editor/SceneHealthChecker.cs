using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

// Editor-only tool window for common mobile/XR performance problems.
// It only shows results; SceneScanner does the scanning.
public class SceneHealthChecker : EditorWindow
{
    private readonly List<Issue> _issues = new List<Issue>();
    private ScanResult _lastResult;

    // Budgets, editable in the window. Defaults are a starting point for mobile / standalone XR.
    private int _triangleBudget = 10000;
    private int _maxTextureSize = 1024;
    private int _sceneTriangleBudget = SceneScanner.Quest3SSceneTriangleBudget;

    private ListView _resultsList;
    private Label _summaryLabel;
    private Label _detailLabel;
    private Button _exportButton;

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

        var sceneField = new IntegerField("Scene triangle budget (Quest 3S)") { value = _sceneTriangleBudget };
        sceneField.RegisterValueChangedCallback(evt => _sceneTriangleBudget = Mathf.Max(1, evt.newValue));
        rootVisualElement.Add(sceneField);

        var scanButton = new Button(Scan) { text = "Scan Scene" };
        rootVisualElement.Add(scanButton);

        _exportButton = new Button(Export) { text = "Export Report" };
        _exportButton.SetEnabled(false);
        rootVisualElement.Add(_exportButton);

        _summaryLabel = new Label("Press Scan Scene to check the open scene(s).");
        _summaryLabel.style.whiteSpace = WhiteSpace.Normal;
        _summaryLabel.style.marginTop = 4;
        _summaryLabel.style.marginBottom = 4;
        rootVisualElement.Add(_summaryLabel);

        _resultsList = new ListView
        {
            itemsSource = _issues,
            makeItem = () => new Label(),
            bindItem = (element, index) => ((Label)element).text = RowText(_issues[index]),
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

    private static string RowText(Issue issue)
    {
        string where = issue.Objects.Count == 0 ? "Whole scene" : Issue.PathOf(issue.Objects[0]);
        if (issue.Objects.Count > 1) where += $" (+{issue.Objects.Count - 1} more)";

        return $"{issue.Severity}: [{issue.Category}] {where}  {issue.Details}";
    }

    // ---------- Scan ----------

    private void Scan()
    {
        _issues.Clear();
        _resultsList.ClearSelection();
        _detailLabel.text = "";

        _lastResult = SceneScanner.Scan(_triangleBudget, _maxTextureSize, _sceneTriangleBudget);
        _issues.AddRange(_lastResult.Issues);
        _exportButton.SetEnabled(true);

        _summaryLabel.text = (_issues.Count == 0 ? "No issues found." : $"{_issues.Count} issue(s).")
            + $" Triangles: {_lastResult.TotalTriangles:N0} of {_sceneTriangleBudget:N0}"
            + $" ({(double)_lastResult.TotalTriangles / _sceneTriangleBudget:P0})";
        if (_lastResult.PassedChecks.Count > 0)
            _summaryLabel.text += $"\nPassed: {string.Join(", ", _lastResult.PassedChecks)}";

        _resultsList.Rebuild();
    }

    // ---------- Export ----------

    private void Export()
    {
        // The Reports folder ignores itself, so in any project a report doesn't get
        // committed to Git by accident.
        string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Reports");
        Directory.CreateDirectory(folder);
        string ignoreFile = Path.Combine(folder, ".gitignore");
        if (!File.Exists(ignoreFile)) File.WriteAllText(ignoreFile, "*\n");

        string path = EditorUtility.SaveFilePanel("Export report", folder, "scene-health-report", "md");
        if (string.IsNullOrEmpty(path)) return;

        File.WriteAllText(path, ReportWriter.ToMarkdown(_lastResult));
        EditorUtility.RevealInFinder(path);
    }

    // ---------- Selection ----------

    private void OnRowSelected(IEnumerable<object> selectedItems)
    {
        foreach (object item in selectedItems)
        {
            if (item is not Issue issue) continue;

            _detailLabel.text = $"Why: {issue.Why}\nHow to fix: {issue.HowToFix}";

            // Select every object the finding is about.
            GameObject[] objects = issue.Objects.Where(go => go != null).ToArray();
            if (objects.Length == 0) continue;

            Selection.objects = objects;
            EditorGUIUtility.PingObject(objects[0]);
        }
    }
}
