using System;
using System.Linq;
using System.Text;

// Turns a scan result into a Markdown report. It only builds the text;
// the caller decides where to save it.
public static class ReportWriter
{
    public static string ToMarkdown(ScanResult result)
    {
        var text = new StringBuilder();
        text.AppendLine("# Scene health report");
        text.AppendLine();
        text.AppendLine($"- Scenes: {string.Join(", ", result.SceneNames)}");
        text.AppendLine($"- Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
        text.AppendLine($"- Limits: {result.TriangleBudget:N0} triangles per object, {result.MaxTextureSize} px textures");
        text.AppendLine($"- Total triangles: {result.TotalTriangles:N0} (scene budget {result.SceneTriangleBudget:N0})");
        text.AppendLine($"- Findings: {result.Issues.Count} ("
            + string.Join(", ", Enum.GetValues(typeof(Severity)).Cast<Severity>()
                .Select(s => $"{result.Issues.Count(i => i.Severity == s)} {s}"))
            + ")");
        text.AppendLine($"- Passed checks: {(result.PassedChecks.Count == 0 ? "none" : string.Join(", ", result.PassedChecks))}");

        foreach (Issue issue in result.Issues)
        {
            text.AppendLine();
            text.AppendLine($"## {issue.Severity}: {issue.Category}");
            text.AppendLine();
            text.AppendLine($"- What: {issue.Details}");
            string where = issue.Objects.Count == 0
                ? "Whole scene"
                : string.Join(", ", issue.Objects.Select(Issue.PathOf));
            text.AppendLine($"- Where: {where}");
            text.AppendLine($"- Why: {issue.Why}");
            text.AppendLine($"- How to fix: {issue.HowToFix}");
        }

        return text.ToString();
    }
}
