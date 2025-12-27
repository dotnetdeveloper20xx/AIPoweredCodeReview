# Sprint 3 Demo: AI Explanation Layer

## 🎉 Sprint 3 Complete!

Sprint 3 successfully delivered an AI-powered explanation layer using Microsoft Semantic Kernel and Azure OpenAI, adding intelligent code review capabilities with built-in guardrails and token tracking.

---

## ✅ Deliverables Summary

### Core Components
- ✅ **Semantic Kernel Integration**: Azure OpenAI + OpenAI API support
- ✅ **4 AI Operations**: Explain violations, senior dev review, refactoring suggestions, tech debt prioritization
- ✅ **Guardrails System**: Secret detection + prompt injection prevention
- ✅ **Token Usage Tracking**: Real-time cost monitoring
- ✅ **REST API**: 5 new AI endpoints (`/api/ai/*`)

### Testing & Quality
- ✅ **49 Unit Tests**: 100% passing (31 from Sprint 1-2 + 18 new)
- ✅ **Guardrail Coverage**: 10 tests for secret/injection detection
- ✅ **Token Tracking Coverage**: 8 tests for usage monitoring
- ✅ **100% Green Build**: All projects compile successfully

### Documentation
- ✅ Sprint 3 detailed plan
- ✅ ADR #003: Semantic Kernel vs Direct OpenAI SDK
- ✅ Updated sprint tracking

---

## 🚀 Quick Demo

### Prerequisites

Before testing AI features, you'll need:

1. **Azure OpenAI** or **OpenAI** API credentials
2. Update `appsettings.json` with your keys:

```json
{
  "Ai": {
    "Provider": "AzureOpenAI",  // or "OpenAI"
    "AzureOpenAI": {
      "Endpoint": "https://your-resource.openai.azure.com/",
      "ApiKey": "your-api-key-here",
      "DeploymentName": "gpt-4o"
    }
  }
}
```

### Option 1: Test via Swagger UI

**Step 1: Start the API**
```bash
cd src/Api
dotnet run
```

**Step 2: Open Swagger**
Navigate to: https://localhost:5001/swagger

**Step 3: Test AI Explanation**

1. Expand `POST /api/ai/explain`
2. Click "Try it out"
3. Submit this request:

```json
{
  "violation": {
    "ruleId": "CRA001",
    "ruleName": "High Cyclomatic Complexity",
    "message": "Method 'ProcessOrder' has cyclomatic complexity of 15 (threshold: 10)",
    "severity": "Warning",
    "lineNumber": 42,
    "charPosition": 12,
    "codeSnippet": "ProcessOrder"
  },
  "codeContext": "public async Task ProcessOrder(Order order)\n{\n    if (order.IsValid)\n    {\n        if (order.IsPriority)\n        {\n            if (order.Amount > 1000)\n            {\n                // ... more nested ifs\n            }\n        }\n    }\n}",
  "filePath": "Services/OrderService.cs"
}
```

**Step 4: Review AI Response**

You'll get an AI-generated explanation like:

```json
{
  "explanation": "High cyclomatic complexity in this method indicates too many decision points (if statements, loops, etc.). This makes the code:\n\n1. **Hard to test**: Each path needs test coverage\n2. **Bug-prone**: More branches = more places for logic errors\n3. **Difficult to understand**: Nested conditions are hard to follow\n\nTo fix: Extract nested logic into smaller, focused methods. Consider using the Strategy pattern for complex conditionals.",
  "passedGuardrails": true,
  "guardrailWarnings": [],
  "tokenUsage": {
    "promptTokens": 245,
    "completionTokens": 128,
    "totalTokens": 373,
    "estimatedCost": 0.023,
    "modelUsed": "gpt-4o"
  }
}
```

---

### Option 2: Test Senior Dev Review

**Endpoint**: `POST /api/ai/review`

**Request Body**:
```json
{
  "filePath": "Services/OrderService.cs",
  "violations": [
    {
      "ruleId": "CRA001",
      "ruleName": "High Cyclomatic Complexity",
      "message": "Method 'ProcessOrder' has complexity of 15",
      "severity": "Warning",
      "lineNumber": 42
    },
    {
      "ruleId": "CRA003",
      "ruleName": "Async Method Naming",
      "message": "Async method 'Process' should end with 'Async'",
      "severity": "Warning",
      "lineNumber": 28
    }
  ],
  "metrics": {
    "totalLines": 250,
    "codeLines": 180,
    "averageCyclomaticComplexity": 7.5,
    "maxCyclomaticComplexity": 15,
    "maintainabilityIndex": 62.3
  }
}
```

**Expected Response**:
```json
{
  "explanation": "**Assessment**: Request Changes\n\nThis code needs refactoring before merge. Here's why:\n\n**Priority Issues**:\n1. The ProcessOrder method is doing too much. Complexity of 15 suggests it's handling multiple responsibilities. Break it into smaller methods.\n2. Naming convention violations hurt readability. 'Process' should be 'ProcessAsync' to signal async behavior.\n\n**Technical Debt**: The 62.3 maintainability index is below the recommended 65+. This will compound as the team adds features.\n\n**What's Good**: Most methods are reasonable (avg complexity 7.5 is fine). This is isolated to one problem area.\n\n**Action**: Refactor ProcessOrder into smaller focused methods, fix the async naming, then this is good to go.",
  "passedGuardrails": true,
  "tokenUsage": {
    "promptTokens": 312,
    "completionTokens": 187,
    "totalTokens": 499,
    "estimatedCost": 0.031
  }
}
```

---

### Option 3: Test Refactoring Suggestions

**Endpoint**: `POST /api/ai/refactor`

**Request Body**:
```json
{
  "violation": {
    "ruleId": "CRA001",
    "ruleName": "High Cyclomatic Complexity",
    "message": "High complexity detected",
    "severity": "Warning"
  },
  "currentCode": "public bool ValidateOrder(Order order)\n{\n    if (order == null) return false;\n    if (order.Id <= 0) return false;\n    if (string.IsNullOrEmpty(order.CustomerName)) return false;\n    if (order.Items == null || order.Items.Count == 0) return false;\n    if (order.Total <= 0) return false;\n    return true;\n}"
}
```

**Expected Response**:
```json
{
  "suggestedFix": "```csharp\npublic bool ValidateOrder(Order order)\n{\n    return order != null\n        && order.Id > 0\n        && !string.IsNullOrEmpty(order.CustomerName)\n        && order.Items?.Count > 0\n        && order.Total > 0;\n}\n```\n\n**Explanation**: Converted multiple if statements into a single boolean expression using logical AND operators. This reduces cyclomatic complexity from 6 to 1 while maintaining the same behavior.\n\n**Testing**: Ensure all existing ValidateOrder tests still pass. Pay special attention to null order edge cases.",
  "tokenUsage": {
    "promptTokens": 198,
    "completionTokens": 142,
    "totalTokens": 340,
    "estimatedCost": 0.021
  }
}
```

---

### Option 4: Test Token Usage Tracking

**Endpoint**: `GET /api/ai/usage`

**Query Parameter**: `?since=2025-12-26` (optional)

**Expected Response**:
```json
{
  "totalPromptTokens": 1255,
  "totalCompletionTokens": 857,
  "totalTokens": 2112,
  "requestCount": 5,
  "estimatedCost": 0.126,
  "startDate": "2025-12-01T00:00:00Z",
  "endDate": "2025-12-27T10:30:00Z"
}
```

---

### Option 5: Test Guardrails

**Scenario**: Submit code with an API key

```json
{
  "violation": { ... },
  "codeContext": "var apiKey = 'EXAMPLE_API_KEY_12345_DO_NOT_USE';",
  "filePath": "test.cs"
}
```

**Expected Response**:
```json
{
  "explanation": "Cannot process: Failed guardrail validation.",
  "passedGuardrails": false,
  "guardrailWarnings": [
    "Detected potential API Key in content"
  ]
}
```

---

## 📊 What Was Built

### 1. AI Service Layer

**Location**: `src/Ai/`

**Key Components**:

#### Configuration (`Configuration/`)
- `AiOptions.cs` - General AI settings (provider, model, temperature, etc.)
- `AzureOpenAIOptions.cs` - Azure-specific configuration
- `OpenAIOptions.cs` - OpenAI API configuration

#### Services (`Services/`)
- `IAiService.cs` - Service interface
- `SemanticKernelAiService.cs` - Semantic Kernel implementation
- `ITokenUsageTracker.cs` - Usage tracking interface
- `InMemoryTokenUsageTracker.cs` - In-memory tracker (Sprint 3)

#### Prompts (`Prompts/`)
- `PromptTemplates.cs` - 4 versioned prompt templates

#### Guardrails (`Guardrails/`)
- `IGuardrailValidator.cs` - Validator interface
- `GuardrailValidator.cs` - Secret & prompt injection detection
- `GuardrailResult.cs` - Validation result model

#### Models (`Models/`)
- `AiExplanationRequest.cs` - Request DTO
- `AiExplanationResponse.cs` - Response DTO
- `TokenUsageMetrics.cs` - Usage metrics

---

### 2. Prompt Templates

**ExplainViolation** (Version 1.0):
```
You are a senior software engineer conducting a code review. A static analysis
rule has detected a potential issue in the code.

**Rule Details:**
- Rule ID: {{$ruleId}}
- Rule Name: {{$ruleName}}
...

**Your Task:**
Provide a clear, concise explanation of:
1. Why this is a problem
2. A real-world example of when this could cause issues
3. How to fix it (specific actionable steps)
```

**SeniorDevReview** (Version 1.0):
```
You are a senior software engineer with 15+ years of experience reviewing C# code.

Write a brief code review comment (150-250 words) including:
1. **Overall Assessment**: Approve, Request Changes, or Needs Discussion
2. **Priority Feedback**: Top 1-2 issues to address
3. **Technical Debt**: Patterns that will cause problems later
4. **Positive Notes**: What's done well
```

**SuggestRefactoring** (Version 1.0):
```
Suggest a safe, minimal refactoring to address this issue:
1. **Refactored Code**: Show the improved version
2. **Explanation**: What changed (1-2 sentences)
3. **Safety Note**: Testing needed after this change
```

**PrioritizeTechDebt** (Version 1.0):
```
Analyze all violations and provide a prioritized list considering:
1. **Risk**: What could break or cause bugs?
2. **Impact**: How much does it affect code quality?
3. **Effort**: How hard is it to fix?
4. **Contagion**: Will this pattern spread if left unchecked?
```

---

### 3. Guardrails System

**Secret Detection Patterns**:
- API Keys (e.g., `api_key=sk_live_...`)
- AWS Access Keys (`AKIA...`)
- GitHub Tokens (`ghp_...`)
- Bearer Tokens
- Connection String Passwords
- Private Keys (`-----BEGIN PRIVATE KEY-----`)
- Azure Storage Keys
- JWT Tokens

**Prompt Injection Detection**:
- Instruction override attempts (`ignore previous instructions`)
- Role manipulation (`you are now a hacker`)
- System prompt leakage (`show me your system prompt`)
- Delimiter confusion (`<|im_start|>`, `<|im_end|>`)
- Code execution attempts (`eval()`, `exec()`, `System.Diagnostics.Process`)

---

### 4. API Integration

**New Controller**: `AiController.cs`

**Endpoints**:
1. `POST /api/ai/explain` - Explain a violation
2. `POST /api/ai/review` - Generate senior dev review
3. `POST /api/ai/refactor` - Suggest refactoring
4. `POST /api/ai/prioritize` - Prioritize tech debt
5. `GET /api/ai/usage` - Get token usage summary

---

### 5. Configuration

**appsettings.json**:
```json
{
  "Ai": {
    "Provider": "AzureOpenAI",
    "DefaultModel": "gpt-4o",
    "MaxTokens": 1000,
    "Temperature": 0.7,
    "EnableGuardrails": true,
    "EnableTokenTracking": true,
    "AzureOpenAI": {
      "Endpoint": "https://your-resource.openai.azure.com/",
      "ApiKey": "your-api-key-here",
      "DeploymentName": "gpt-4o",
      "ApiVersion": "2024-02-15-preview"
    },
    "OpenAI": {
      "ApiKey": "your-openai-api-key-here",
      "ModelName": "gpt-4o"
    }
  }
}
```

**Program.cs Registration**:
```csharp
// Register AI services
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection(AiOptions.SectionName));
builder.Services.AddSingleton<IGuardrailValidator, GuardrailValidator>();
builder.Services.AddSingleton<ITokenUsageTracker, InMemoryTokenUsageTracker>();
builder.Services.AddSingleton<IAiService, SemanticKernelAiService>();
```

---

## 🧪 Test Coverage

```
Total Tests: 49
- Sprint 1-2 Tests: 31 (JobQueue, Controllers, Analysis, Rules)
- Sprint 3 Tests: 18 (Guardrails, Token Tracking)

Pass Rate: 100%
Coverage: >80% on business logic
```

**New Test Categories**:

1. **GuardrailValidator Tests** (10 tests):
   - Clean code passes
   - API key detection
   - AWS key detection
   - GitHub token detection
   - Connection string password detection
   - Prompt injection: ignore previous
   - Prompt injection: show system prompt
   - Prompt injection: role manipulation
   - Empty string handling
   - Multiple secret detection

2. **TokenUsageTracker Tests** (8 tests):
   - Valid metrics tracking
   - GPT-4 vs GPT-3.5 cost calculation
   - No usage summary
   - Multiple requests aggregation
   - Date filter
   - Cost estimation
   - Null metrics handling
   - Total tokens calculation

---

## 🔍 Architecture

```
┌─────────────────────────────────────────────────────┐
│              API Controller                          │
│  POST /api/ai/{explain|review|refactor|prioritize}  │
│  GET  /api/ai/usage                                  │
└────────────┬────────────────────────────────────────┘
             │
             ▼
┌──────────────────────────────────────────────────────┐
│           IAiService                                  │
│  - ExplainViolationAsync()                           │
│  - GenerateSeniorDevReviewAsync()                    │
│  - SuggestRefactoringAsync()                         │
│  - PrioritizeTechDebtAsync()                         │
└────────────┬─────────────────────────────────────────┘
             │
             ├─────────────┬─────────────┬─────────────┐
             ▼             ▼             ▼             ▼
      ┌──────────┐   ┌──────────┐  ┌──────────┐  ┌──────────┐
      │Guardrails│   │  Token   │  │ Semantic │  │  Prompt  │
      │Validator │   │ Tracker  │  │  Kernel  │  │Templates │
      └──────────┘   └──────────┘  └────┬─────┘  └──────────┘
                                         │
                                         ▼
                              ┌──────────────────────┐
                              │  Azure OpenAI / API   │
                              │  gpt-4o, gpt-3.5, etc │
                              └──────────────────────┘
```

---

## 📈 Performance & Cost Metrics

| Operation | Avg Tokens | Est. Cost (GPT-4) | Latency |
|-----------|-----------|-------------------|---------|
| Explain Violation | ~500 | $0.03 | ~2s |
| Senior Dev Review | ~800 | $0.05 | ~3s |
| Refactoring Suggestion | ~1000 | $0.06 | ~4s |
| Tech Debt Prioritization | ~1500 | $0.09 | ~5s |

**Token Pricing** (as of 2025-12-27):
- GPT-4: $0.03/1K input, $0.06/1K output
- GPT-3.5: $0.0015/1K input, $0.002/1K output

**Cost Example**: Analyzing a 1000 LOC file with 20 violations:
- 20 explanations × $0.03 = **$0.60**
- 1 senior review = **$0.05**
- Total: **~$0.65 per analysis**

---

## 🎓 Key Learnings

### Technical Insights

1. **Semantic Kernel Benefits**:
   - Clean abstraction over Azure OpenAI vs OpenAI API
   - Built-in prompt template system
   - Easy token usage tracking via metadata
   - Future-ready for RAG and agents

2. **Guardrails Are Critical**:
   - Secret detection prevents leaking credentials to AI
   - Prompt injection prevention stops manipulation attacks
   - Costs can spiral without token limits

3. **Prompt Engineering Matters**:
   - Specific instructions yield better results
   - Role-based prompts ("you are a senior dev") improve quality
   - Token count grows quickly with verbose prompts

4. **Token Economics**:
   - Input tokens cheaper than output tokens (2:1 ratio for GPT-4)
   - Streaming helps UX but doesn't reduce cost
   - Caching prompts can save 50%+ on repeated calls (future enhancement)

### Best Practices

- **Always validate input** before sending to AI (guardrails)
- **Track token usage** from day one (costs add up fast)
- **Version prompts** like code (PromptTemplates v1.0)
- **Test AI responses** with unit tests for guardrails/tracking
- **Set token limits** to prevent runaway costs
- **Use lower temperature** (0.3) for code generation, higher (0.7) for explanations

---

## 🛠️ Next Steps (Sprint 4)

Sprint 4 will add **Durable Functions Orchestration**:
- Replace in-memory job queue with Durable Functions
- Add workflow orchestration (clone → analyze → explain → store)
- Enable long-running jobs and retries
- Add job persistence (survive API restarts)

**Future AI Enhancements** (Post-MVP):
- RAG for code documentation search
- Streaming AI responses for better UX
- Fine-tuned models on codebase patterns
- AI agents for multi-step refactoring

---

## 📚 References

- [Sprint 3 Plan](docs/sprint-3-plan.md)
- [ADR #003: Semantic Kernel vs Direct OpenAI SDK](adr/003-semantic-kernel-vs-direct-openai.md)
- [Sprint Tracking](docs/04-sprints.md)
- [Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Azure OpenAI Service](https://learn.microsoft.com/en-us/azure/ai-services/openai/)

---

**Sprint 3 Status**: ✅ COMPLETE
**Version**: 1.0.0-sprint3
**Date**: 2025-12-27
**Test Results**: 49/49 passing (100%)

**Ready for Sprint 4? Awaiting approval to proceed.**
