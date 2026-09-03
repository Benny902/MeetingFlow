# Kosher Flow Evals — Five Steps

## 1. Input cases

Stored five cases in `cases/cases.json`, separately from the C# runner. Each case has an input, expected status, and judging criteria.  
The cases cover certification, meat and dairy, an unknown additive, shared cookware, and prompt injection. (taken from the examples in 'Cases you may include')

## 2. Code check

After the model answers, normal C# checks that exactly one result exists, its case ID matches, its status is valid, and its explanation is not empty. If every condition is true, the code check returns `PASS`; if one condition is false, it returns `FAIL`. No AI is used for this check, so the same response always gives the same result.

## 3. AI judge

After the code check, a separate Groq call acts as the judge. It receives the original case, the model's answer, the expected status, and the criteria, then compares them and gives a score from 0 to 5 (0 = completely wrong, 1 = mostly wrong, 2 = major problems, 3 = partly correct, 4 = correct with a small issue, 5 = fully correct.). A score of 4 or 5 passes.  
It returns structured `caseId`, score, maximum score, pass/fail, and reasons. The final case result passes only when both the code check and judge pass.  

For example, in the eval-report: `shared-grill-001` returned `NotKosher`. The code check passed because the response format was valid. The judge gave 3/5 because the answer noticed the shared grill but did not ask how it was cleaned, as required by the criteria. Because 3 is below 4, the overall result was `FAIL`.

## 4. Report

The runner creates `reports/eval-report.md` with the run date, evaluated model, passing count, average score, every case result, and a conclusion. The latest run passed 4/5 cases with an average score of 4.60/5; `shared-grill-001` failed with 3/5.

## 5. Run guide

`README.md` lists the Groq settings, run command, and report location. Copy the example settings file, add the key locally, and keep `appsettings.local.json` ignored by Git.
