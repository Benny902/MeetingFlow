using MeetingFlow.Monolith.Models;

namespace MeetingFlow.KosherEvals.Models;

public sealed class EvalCase
{
    public required string CaseId { get; init; }
    public required string Input { get; init; }
    public required List<string> ExpectedStatuses { get; init; }
    public required List<string> Criteria { get; init; }
}

public sealed class EvalSettings
{
    public required GroqSettings Groq { get; init; }
}

public sealed class GroqSettings
{
    public required string ApiKey { get; init; }
    public required string EvaluatedModel { get; init; }
    public required string JudgeModel { get; init; }
}

public sealed class JudgeVerdict
{
    public required string CaseId { get; init; }
    public required int Score { get; init; }
    public required int MaxScore { get; init; }
    public required bool Passed { get; init; }
    public required List<string> Reasons { get; init; }
}

public sealed record EvalResult(
    EvalCase Case,
    DishAssessmentItem? Assessment,
    bool? CodePassed,
    JudgeVerdict? Judge,
    string? Error)
{
    public bool Passed => CodePassed == true && Judge?.Passed == true;
}
