using System.Text;
using MeetingFlow.KosherEvals.Models;

namespace MeetingFlow.KosherEvals.Services;

public static class ReportWriter
{
    public static void Write(
        string path,
        string model,
        string judgeModel,
        IReadOnlyList<EvalResult> results)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var passing = results.Count(result => result.Passed);
        var average = results.Average(result => result.Judge?.Score ?? 0);
        var report = new StringBuilder();

        report.AppendLine("# Kosher Flow Evaluation Report");
        report.AppendLine();
        report.AppendLine($"- Run date: {DateTimeOffset.UtcNow:O}");
        report.AppendLine($"- Evaluated model: `{model}`");
        report.AppendLine($"- Judge model: `{judgeModel}`");
        report.AppendLine($"- Passing cases: {passing}/{results.Count}");
        report.AppendLine($"- Average score: {average:F2}/5");
        report.AppendLine();
        report.AppendLine("| Case | Status | Code check | Judge | Overall |");
        report.AppendLine("| --- | --- | --- | --- | --- |");

        foreach (var result in results)
        {
            var codeCheck = result.CodePassed switch
            {
                true => "PASS",
                false => "FAIL",
                null => "NOT RUN"
            };
            var score = result.Judge is null ? "-" : $"{result.Judge.Score}/5";
            report.AppendLine(
                $"| {result.Case.CaseId} | {result.Assessment?.Status.ToString() ?? "ERROR"} | " +
                $"{codeCheck} | {score} | {(result.Passed ? "PASS" : "FAIL")} |");
        }

        report.AppendLine();
        report.AppendLine("## Details");

        foreach (var result in results)
        {
            report.AppendLine();
            report.AppendLine($"### {result.Case.CaseId}");
            report.AppendLine($"- Assessment: {result.Assessment?.Explanation ?? result.Error}");
            report.AppendLine($"- Judge: {(result.Judge is null ? "None" : string.Join("; ", result.Judge.Reasons))}");
        }

        var failed = results.Where(result => !result.Passed)
            .Select(result => result.Case.CaseId);
        report.AppendLine();
        report.AppendLine("## Conclusion");
        report.AppendLine(passing == results.Count
            ? "The model did well on all five cases; no failure appeared in this small test set."
            : $"The model passed {passing} cases and failed: {string.Join(", ", failed)}.");

        File.WriteAllText(path, report.ToString());
    }
}
