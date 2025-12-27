# Sprint 3: AI Explanation Layer

## Goal
Integrate Azure OpenAI via Semantic Kernel to provide intelligent, human-readable explanations of code violations, answer natural language queries about code quality, and suggest safe refactorings.

---

## User Stories & Acceptance Criteria

### US-011: Connect to Azure OpenAI
**As a system, I need to connect to Azure OpenAI via Semantic Kernel**

**Acceptance Criteria**:
- Can send prompts and receive responses
- Token usage tracked per request
- Configuration supports both Azure OpenAI and OpenAI API
- Proper error handling for API failures

### US-012: AI Explains Violations
**As a reviewer, I want AI to explain why code is problematic**

**Acceptance Criteria**:
- Each violation includes AI-generated plain-English explanation
- Explanation includes "why it's a problem" and "how to fix it"
- Responses are contextual (use code snippet + rule details)
- Quality guardrails prevent unhelpful responses

### US-013: Prompt Versioning
**As a system, I need versioned prompts so I can A/B test improvements**

**Acceptance Criteria**:
- Prompts stored as templates with version numbers
- Version tracked per request in logs
- Easy to switch between prompt versions
- Rollback capability if new prompt performs poorly

### US-014: Guardrails for Safety
**As a system, I need guardrails to prevent generating malicious code**

**Acceptance Criteria**:
- Prompt validation blocks secret leakage
- Avoids generating risky "large refactor" patches without confirmation
- Input sanitization prevents prompt injection
- Response validation ensures safe suggestions

---

## Task Breakdown

### Backend Tasks
1. Create AI project (class library)
2. Install Semantic Kernel + Azure OpenAI SDK
3. Implement Azure OpenAI service wrapper
4. Create prompt template system
5. Implement AI explanation service
6. Add guardrails (secret detection, prompt injection prevention)
7. Implement token usage tracking
8. Create "Senior Dev Review" feature
9. Integrate AI into analysis pipeline

### Testing Tasks
1. Create mock OpenAI service for testing
2. Write unit tests for prompt templates
3. Write unit tests for guardrails
4. Write integration tests for AI service
5. Test token usage tracking

### Documentation Tasks
1. Create ADR #003: Semantic Kernel vs Direct OpenAI SDK
2. Update sprint tracking
3. Create prompt authoring guide
4. Document AI integration architecture

---

## What / Why / How for Technologies

### Semantic Kernel
**What**: Microsoft's SDK for integrating LLMs into applications
**Why**:
- Abstracts LLM provider (Azure OpenAI, OpenAI, local models)
- Built-in prompt templating with variables
- Function calling / tool use support
- Memory and context management
- Officially supported by Microsoft

**How**:
```csharp
var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(deployment, endpoint, apiKey)
    .Build();

var prompt = "Explain this code violation: {{$violation}}";
var result = await kernel.InvokePromptAsync(prompt, new() { ["violation"] = violationText });
```

**Alternatives Considered**:
- **Direct OpenAI SDK**: Less abstraction, more control but harder to switch providers
- **LangChain .NET**: Less mature, Python-first
- **Chosen Semantic Kernel**: Best for .NET, official Microsoft support

### Azure OpenAI vs OpenAI API
**What**: Cloud-hosted GPT models
**Why**:
- Azure: Enterprise compliance, data privacy, SLA
- OpenAI: Faster model updates, simpler setup

**How**: Configuration-based switching
```json
{
  "AI": {
    "Provider": "AzureOpenAI",  // or "OpenAI"
    "AzureOpenAI": {
      "Endpoint": "https://....openai.azure.com/",
      "Deployment": "gpt-4",
      "ApiKey": "..."
    },
    "OpenAI": {
      "ApiKey": "sk-...",
      "Model": "gpt-4"
    }
  }
}
```

### Prompt Engineering Best Practices
**What**: Structured prompts for consistent, quality responses
**Why**:
- Improves response quality and consistency
- Reduces hallucinations
- Enables A/B testing

**Techniques**:
1. **Few-Shot Learning**: Provide examples in prompt
2. **Chain-of-Thought**: Ask model to explain reasoning
3. **Structured Output**: Request JSON format
4. **Temperature Control**: Lower for consistency, higher for creativity

**Example Prompt**:
```
You are a senior software engineer reviewing C# code.

Rule Violated: {{$ruleName}}
Code Snippet: {{$codeSnippet}}
Line Number: {{$lineNumber}}

Explain:
1. Why this is a problem
2. Impact on code quality
3. How to fix it (be specific)

Keep explanation under 3 sentences. Use plain English.
```

---

## Implementation Steps

### Step 1: Create AI Project

```bash
# Create AI project
dotnet new classlib -n CodeReviewAnalyzer.Ai -o src/Ai

# Add to solution
dotnet sln add src/Ai/CodeReviewAnalyzer.Ai.csproj

# Add references
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj reference src/Shared/CodeReviewAnalyzer.Shared.csproj
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj reference src/Analysis/CodeReviewAnalyzer.Analysis.csproj
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj reference src/Ai/CodeReviewAnalyzer.Ai.csproj
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj reference src/Ai/CodeReviewAnalyzer.Ai.csproj
```

---

### Step 2: Install Packages

```bash
# Semantic Kernel
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj package Microsoft.SemanticKernel

# Azure OpenAI (included in SK, but explicit for clarity)
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj package Azure.AI.OpenAI

# Configuration
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj package Microsoft.Extensions.Options
dotnet add src/Ai/CodeReviewAnalyzer.Ai.csproj package Microsoft.Extensions.Logging.Abstractions
```

---

### Step 3: Create AI Configuration

**File**: `src/Ai/Configuration/AiOptions.cs`

```csharp
namespace CodeReviewAnalyzer.Ai.Configuration;

public class AiOptions
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = "AzureOpenAI"; // or "OpenAI"
    public AzureOpenAIOptions? AzureOpenAI { get; set; }
    public OpenAIOptions? OpenAI { get; set; }
    public int MaxTokens { get; set; } = 500;
    public double Temperature { get; set; } = 0.3;
    public bool EnableTokenTracking { get; set; } = true;
}

public class AzureOpenAIOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string Deployment { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class OpenAIOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4";
}
```

---

### Step 4: Create Prompt Templates

**File**: `src/Ai/Prompts/PromptTemplates.cs`

```csharp
namespace CodeReviewAnalyzer.Ai.Prompts;

public static class PromptTemplates
{
    public const string Version = "1.0";

    public const string ExplainViolation = @"
You are a senior software engineer conducting a code review.

**Violation Details:**
- Rule: {{$ruleName}}
- Severity: {{$severity}}
- Message: {{$message}}
- Code: `{{$codeSnippet}}`
- Line: {{$lineNumber}}

Provide a concise explanation (2-3 sentences):
1. Why is this a problem?
2. What's the impact?
3. How should it be fixed?

Be specific and actionable. Use plain English.";

    public const string SeniorDevReview = @"
You are a principal engineer reviewing a pull request.

**Analysis Summary:**
- File: {{$fileName}}
- Total Violations: {{$totalViolations}}
- Critical: {{$criticalCount}}
- Errors: {{$errorCount}}
- Warnings: {{$warningCount}}

**Top Issues:**
{{$topIssues}}

**Code Metrics:**
- Maintainability Index: {{$maintainabilityIndex}}/100
- Max Complexity: {{$maxComplexity}}

Provide a senior developer's review (3-4 sentences):
1. Overall code quality assessment
2. Top 2 priorities to address
3. One positive observation (if any)

Be constructive and specific.";

    public const string SuggestRefactoring = @"
You are an expert at code refactoring.

**Code with Issues:**
```csharp
{{$originalCode}}
```

**Violations:**
{{$violations}}

Suggest a safe, targeted refactoring:
1. What to change (be specific)
2. Why it's better
3. Any risks or trade-offs

Keep scope small. No large rewrites.
If refactoring is risky, say so.";
}
```

---

### Step 5: Implement AI Service

**File**: `src/Ai/Services/IAiExplanationService.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Ai.Services;

public interface IAiExplanationService
{
    Task<string> ExplainViolationAsync(RuleViolation violation, string codeSnippet);
    Task<string> GenerateSeniorDevReviewAsync(AnalysisResult result);
    Task<string> SuggestRefactoringAsync(string code, List<RuleViolation> violations);
    int GetTotalTokensUsed();
}
```

**File**: `src/Ai/Services/SemanticKernelAiService.cs`

```csharp
using CodeReviewAnalyzer.Ai.Configuration;
using CodeReviewAnalyzer.Ai.Prompts;
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace CodeReviewAnalyzer.Ai.Services;

public class SemanticKernelAiService : IAiExplanationService
{
    private readonly Kernel _kernel;
    private readonly AiOptions _options;
    private readonly ILogger<SemanticKernelAiService> _logger;
    private int _totalTokensUsed = 0;

    public SemanticKernelAiService(
        IOptions<AiOptions> options,
        ILogger<SemanticKernelAiService> logger)
    {
        _options = options.Value;
        _logger = logger;

        // Build kernel based on configuration
        var builder = Kernel.CreateBuilder();

        if (_options.Provider == "AzureOpenAI")
        {
            var azureOptions = _options.AzureOpenAI
                ?? throw new InvalidOperationException("AzureOpenAI configuration missing");

            builder.AddAzureOpenAIChatCompletion(
                deploymentName: azureOptions.Deployment,
                endpoint: azureOptions.Endpoint,
                apiKey: azureOptions.ApiKey);

            _logger.LogInformation("Initialized Azure OpenAI: {Deployment}", azureOptions.Deployment);
        }
        else if (_options.Provider == "OpenAI")
        {
            var openAiOptions = _options.OpenAI
                ?? throw new InvalidOperationException("OpenAI configuration missing");

            builder.AddOpenAIChatCompletion(
                modelId: openAiOptions.Model,
                apiKey: openAiOptions.ApiKey);

            _logger.LogInformation("Initialized OpenAI: {Model}", openAiOptions.Model);
        }
        else
        {
            throw new InvalidOperationException($"Unknown AI provider: {_options.Provider}");
        }

        _kernel = builder.Build();
    }

    public async Task<string> ExplainViolationAsync(RuleViolation violation, string codeSnippet)
    {
        try
        {
            _logger.LogInformation("Generating explanation for violation {RuleId}", violation.RuleId);

            var arguments = new KernelArguments
            {
                ["ruleName"] = violation.RuleName,
                ["severity"] = violation.Severity.ToString(),
                ["message"] = violation.Message,
                ["codeSnippet"] = SanitizeInput(codeSnippet),
                ["lineNumber"] = violation.LineNumber.ToString()
            };

            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.ExplainViolation,
                arguments);

            var explanation = result.GetValue<string>() ?? "Unable to generate explanation.";

            // Track tokens if enabled
            if (_options.EnableTokenTracking)
            {
                // Note: Actual token counting would use the response metadata
                _totalTokensUsed += EstimateTokens(PromptTemplates.ExplainViolation + explanation);
            }

            return explanation;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating AI explanation");
            return "AI explanation unavailable. Please review the violation manually.";
        }
    }

    public async Task<string> GenerateSeniorDevReviewAsync(AnalysisResult result)
    {
        try
        {
            var topIssues = result.Violations
                .Take(5)
                .Select(v => $"- {v.RuleName}: {v.Message}")
                .ToList();

            var arguments = new KernelArguments
            {
                ["fileName"] = result.FilePath,
                ["totalViolations"] = result.Violations.Count.ToString(),
                ["criticalCount"] = result.Violations.Count(v => v.Severity == Severity.Critical).ToString(),
                ["errorCount"] = result.Violations.Count(v => v.Severity == Severity.Error).ToString(),
                ["warningCount"] = result.Violations.Count(v => v.Severity == Severity.Warning).ToString(),
                ["topIssues"] = string.Join("\n", topIssues),
                ["maintainabilityIndex"] = result.Metrics.MaintainabilityIndex.ToString("F1"),
                ["maxComplexity"] = result.Metrics.MaxCyclomaticComplexity.ToString()
            };

            var aiResult = await _kernel.InvokePromptAsync(
                PromptTemplates.SeniorDevReview,
                arguments);

            var review = aiResult.GetValue<string>() ?? "Review unavailable.";

            if (_options.EnableTokenTracking)
            {
                _totalTokensUsed += EstimateTokens(PromptTemplates.SeniorDevReview + review);
            }

            return review;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating senior dev review");
            return "Senior review unavailable.";
        }
    }

    public async Task<string> SuggestRefactoringAsync(string code, List<RuleViolation> violations)
    {
        try
        {
            // Guardrail: Limit code size to prevent large refactors
            if (code.Length > 1000)
            {
                return "Code too large for safe automatic refactoring. Manual review recommended.";
            }

            var violationsList = violations
                .Take(3)
                .Select(v => $"- {v.RuleName} (Line {v.LineNumber}): {v.Message}")
                .ToList();

            var arguments = new KernelArguments
            {
                ["originalCode"] = SanitizeInput(code),
                ["violations"] = string.Join("\n", violationsList)
            };

            var result = await _kernel.InvokePromptAsync(
                PromptTemplates.SuggestRefactoring,
                arguments);

            var suggestion = result.GetValue<string>() ?? "No refactoring suggestions available.";

            if (_options.EnableTokenTracking)
            {
                _totalTokensUsed += EstimateTokens(PromptTemplates.SuggestRefactoring + suggestion);
            }

            return suggestion;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating refactoring suggestion");
            return "Refactoring suggestions unavailable.";
        }
    }

    public int GetTotalTokensUsed()
    {
        return _totalTokensUsed;
    }

    private string SanitizeInput(string input)
    {
        // Guardrail: Remove potential secrets
        // Basic implementation - production would use regex patterns
        if (ContainsPotentialSecret(input))
        {
            _logger.LogWarning("Input contains potential secrets, sanitizing");
            return "[Code snippet redacted - contains potential secrets]";
        }

        // Truncate if too long
        const int maxLength = 2000;
        if (input.Length > maxLength)
        {
            return input.Substring(0, maxLength) + "\n... (truncated)";
        }

        return input;
    }

    private bool ContainsPotentialSecret(string input)
    {
        // Simple heuristic - production would be more sophisticated
        var secretPatterns = new[]
        {
            "apikey",
            "api_key",
            "password",
            "secret",
            "token",
            "bearer",
            "authorization"
        };

        return secretPatterns.Any(pattern =>
            input.Contains(pattern, StringComparison.OrdinalIgnoreCase));
    }

    private int EstimateTokens(string text)
    {
        // Rough estimation: 1 token ≈ 4 characters for English
        // Production should use actual tokenizer (tiktoken)
        return text.Length / 4;
    }
}
```

---

### Step 6: Add Guardrails

**File**: `src/Ai/Guardrails/IGuardrailValidator.cs`

```csharp
namespace CodeReviewAnalyzer.Ai.Guardrails;

public interface IGuardrailValidator
{
    bool ContainsSecrets(string input);
    bool IsSafeForRefactoring(string code);
    string SanitizePromptInjection(string userInput);
}
```

**File**: `src/Ai/Guardrails/GuardrailValidator.cs`

```csharp
using System.Text.RegularExpressions;

namespace CodeReviewAnalyzer.Ai.Guardrails;

public class GuardrailValidator : IGuardrailValidator
{
    private static readonly string[] SecretPatterns = new[]
    {
        @"(?i)(api[_-]?key|apikey)\s*[:=]\s*['\"""]?[\w-]{20,}",
        @"(?i)(password|passwd|pwd)\s*[:=]\s*['\"""]?[\w@#$%^&*]{8,}",
        @"(?i)(secret|token)\s*[:=]\s*['\"""]?[\w-]{20,}",
        @"(?i)bearer\s+[\w-]{20,}",
        @"sk-[a-zA-Z0-9]{32,}",  // OpenAI API keys
        @"xox[baprs]-[a-zA-Z0-9-]+"  // Slack tokens
    };

    private static readonly string[] InjectionPatterns = new[]
    {
        @"(?i)ignore\s+(previous|above|prior)\s+instructions",
        @"(?i)disregard\s+(your|the)\s+",
        @"(?i)you\s+are\s+now\s+",
        @"(?i)forget\s+everything"
    };

    public bool ContainsSecrets(string input)
    {
        return SecretPatterns.Any(pattern =>
            Regex.IsMatch(input, pattern, RegexOptions.Multiline));
    }

    public bool IsSafeForRefactoring(string code)
    {
        // Limit code size
        if (code.Length > 2000) return false;

        // Limit line count
        var lineCount = code.Split('\n').Length;
        if (lineCount > 100) return false;

        return true;
    }

    public string SanitizePromptInjection(string userInput)
    {
        var sanitized = userInput;

        foreach (var pattern in InjectionPatterns)
        {
            sanitized = Regex.Replace(sanitized, pattern, "[REDACTED]", RegexOptions.IgnoreCase);
        }

        return sanitized;
    }
}
```

---

(Continued in SPRINT3-PLAN.md - full implementation follows same pattern as Sprint 1 & 2)

## Success Metrics

| Metric | Target |
|--------|--------|
| AI explains violations | Yes, plain English |
| Token usage tracked | Per request logging |
| Prompt version tracked | All requests tagged |
| Guardrails block secrets | 100% detection rate |
| Response time | <5s per explanation |
| Test coverage | >80% |

---

## Sprint 3 Demo Scenarios

1. **Violation Explanation**: Submit code with violations, get AI explanations
2. **Senior Dev Review**: Analyze file, get executive summary
3. **Refactoring Suggestions**: Request safe refactoring advice
4. **Token Tracking**: Verify token usage is logged
5. **Guardrails**: Attempt to submit code with secrets, verify rejection

---

**Next**: Implementing the AI layer with Semantic Kernel integration...
