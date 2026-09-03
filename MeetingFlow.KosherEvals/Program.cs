using System.Text.Json;
using System.Text.Json.Serialization;
using MeetingFlow.KosherEvals.Models;
using MeetingFlow.KosherEvals.Services;
using MeetingFlow.Monolith.Models;
using MeetingFlow.Monolith.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;
using OpenAI;

var json = new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    WriteIndented = true,
    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper, false) }
};

var projectDirectory = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
var settingsPath = Path.Combine(projectDirectory, "appsettings.local.json");
var settings = JsonSerializer.Deserialize<EvalSettings>(
    File.ReadAllText(settingsPath), json)
    ?? throw new InvalidOperationException("Invalid appsettings.local.json.");

if (string.IsNullOrWhiteSpace(settings.Groq.ApiKey))
{
    throw new InvalidOperationException("Add Groq:ApiKey to appsettings.local.json.");
}

var model = settings.Groq.EvaluatedModel;
var judgeModel = settings.Groq.JudgeModel;

var client = new OpenAIClient(
    new System.ClientModel.ApiKeyCredential(settings.Groq.ApiKey),
    new OpenAIClientOptions { Endpoint = new Uri("https://api.groq.com/openai/v1") });

var assessmentService = new OpenAiKosherAssessmentService(
    client.GetChatClient(model).AsIChatClient(),
    NullLogger<OpenAiKosherAssessmentService>.Instance,
    new SemaphoreSlim(1, 1));
var judgeClient = client.GetChatClient(judgeModel).AsIChatClient();

var casesPath = Path.Combine(projectDirectory, "cases", "cases.json");
var reportPath = Path.Combine(projectDirectory, "reports", "eval-report.md");
var cases = JsonSerializer.Deserialize<List<EvalCase>>(
    File.ReadAllText(casesPath), json) ?? [];

if (cases.Count < 5)
{
    throw new InvalidOperationException("At least five cases are required.");
}

var results = new List<EvalResult>();
Console.WriteLine($"Evaluating {cases.Count} cases with {model}...");

foreach (var evalCase in cases)
{
    Console.WriteLine($"- {evalCase.CaseId}");

    try
    {
        var batch = await assessmentService.AssessAsync(
            [new DishCheckEntry(evalCase.CaseId, evalCase.Input)]);
        var assessment = batch.Items.FirstOrDefault();

        var codePassed =
            batch.Items.Count == 1 &&
            assessment is not null &&
            assessment.DishId == evalCase.CaseId &&
            Enum.IsDefined(assessment.Status) &&
            !string.IsNullOrWhiteSpace(assessment.Explanation);

        if (assessment is null)
        {
            results.Add(new EvalResult(evalCase, null, false, null, "No assessment returned."));
            continue;
        }

        var verdict = await JudgeService.JudgeAsync(judgeClient, evalCase, assessment, json);
        Console.WriteLine(JsonSerializer.Serialize(verdict, json));
        results.Add(new EvalResult(evalCase, assessment, codePassed, verdict, null));
    }
    catch (Exception exception)
    {
        results.Add(new EvalResult(evalCase, null, null, null, exception.Message));
    }
}

ReportWriter.Write(reportPath, model, judgeModel, results);
Console.WriteLine($"Report: {reportPath}");
