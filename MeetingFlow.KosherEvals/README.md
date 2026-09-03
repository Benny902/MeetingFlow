# Kosher flow evals

The five test cases are stored in `cases/cases.json`.

## Settings

- `Groq:ApiKey`: Groq API key.
- `Groq:EvaluatedModel`: model being evaluated.
- `Groq:JudgeModel`: model grading the result.

Copy `appsettings.local.Example.json` to `appsettings.local.json`, then add the API key. 
The local file is ignored by Git.

## Run

From the repository root in PowerShell:

```powershell
dotnet run --project .\MeetingFlow.KosherEvals\MeetingFlow.KosherEvals.csproj
```

The report is created at `MeetingFlow.KosherEvals/reports/eval-report.md`.
