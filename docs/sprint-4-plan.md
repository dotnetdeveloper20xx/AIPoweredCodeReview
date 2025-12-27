# Sprint 4 Plan: Durable Functions Orchestration

**Sprint Goal**: Replace in-memory job queue with Azure Durable Functions for persistent, scalable workflow orchestration

**Duration**: Sprint 4
**Status**: 🚀 IN PROGRESS

---

## Overview

Sprint 4 transforms our ephemeral in-memory job queue into a robust, persistent orchestration layer using Azure Durable Functions. This enables:
- **Persistence**: Jobs survive API restarts
- **Long-Running Workflows**: Handle multi-step analysis pipelines
- **Automatic Retries**: Resilient error handling
- **Scalability**: Parallel execution of analysis tasks
- **Monitoring**: Built-in workflow tracking and history

---

## User Stories

### US-015: Durable Job Queue
**As a** developer
**I want** jobs to persist across API restarts
**So that** in-progress analyses aren't lost when the system updates

**Acceptance Criteria**:
- ✅ Jobs stored in durable storage (Azure Storage)
- ✅ Jobs resume after API restart
- ✅ Job status queryable via API

### US-016: Workflow Orchestration
**As a** system
**I want** to orchestrate multi-step analysis workflows
**So that** I can clone → analyze → explain → store in a reliable pipeline

**Acceptance Criteria**:
- ✅ Orchestrator function coordinates workflow steps
- ✅ Each step is an atomic activity function
- ✅ Failed steps retry automatically

### US-017: Parallel Analysis
**As a** system
**I want** to analyze multiple files in parallel
**So that** large repositories complete faster

**Acceptance Criteria**:
- ✅ Fan-out/fan-in pattern for multi-file analysis
- ✅ Configurable parallelism limits

### US-018: Job History & Replay
**As a** developer
**I want** to view job execution history
**So that** I can debug failures and understand workflow behavior

**Acceptance Criteria**:
- ✅ Durable Functions history API exposed
- ✅ Can query job status, inputs, outputs
- ✅ Failed jobs show error details

---

## Architecture Changes

### Before (Sprint 1-3)
```
┌─────────────────┐
│  API Controller │
│  POST /jobs     │
└────────┬────────┘
         │
         ▼
┌─────────────────────┐
│ InMemoryJobQueue    │ ← Lost on restart
│ ConcurrentDict      │
└─────────────────────┘
         │
         ▼
┌─────────────────────┐
│ Background Thread   │ ← Manual polling
│ (simulated work)    │
└─────────────────────┘
```

### After (Sprint 4)
```
┌─────────────────┐
│  API Controller │
│  POST /jobs     │
└────────┬────────┘
         │
         ▼
┌──────────────────────────┐
│ Durable Functions Client │
│ StartNewOrchestrationAsync│
└────────┬─────────────────┘
         │
         ▼
┌──────────────────────────────────────┐
│  Orchestrator Function               │
│  1. Clone Repo (activity)            │
│  2. Analyze Files (fan-out)          │
│     - File 1 → Activity              │
│     - File 2 → Activity              │
│     - File 3 → Activity              │
│  3. Generate AI Explanations (fan-out│
│  4. Store Results (activity)         │
└────────┬─────────────────────────────┘
         │
         ▼
┌─────────────────────┐
│ Azure Storage       │
│ - Job state         │
│ - Execution history │
│ - Checkpoints       │
└─────────────────────┘
```

---

## What/Why/How

### What is Azure Durable Functions?

**Extension of Azure Functions** that enables:
1. **Stateful workflows** in serverless environment
2. **Orchestrator functions** that coordinate activities
3. **Activity functions** that perform work
4. **Durable entities** for stateful objects (job queue replacement)

**Key Concepts**:
- **Orchestrator**: Coordinates workflow, runs deterministically
- **Activity**: Does actual work (I/O, computations)
- **Entity**: Stateful object (like an actor)
- **Client**: Starts/queries orchestrations

### Why Durable Functions?

| Feature | In-Memory Queue | Durable Functions |
|---------|----------------|-------------------|
| Persistence | ❌ Lost on restart | ✅ Survives restarts |
| Long-running | ❌ Limited by timeout | ✅ Days/weeks supported |
| Retries | ❌ Manual | ✅ Automatic with policies |
| Parallelism | ❌ Manual threads | ✅ Built-in fan-out/fan-in |
| Monitoring | ❌ Custom logging | ✅ Built-in history API |
| Scalability | ❌ Single instance | ✅ Auto-scales |
| Cost | Free | ~$0.20/million executions |

**Decision Drivers**:
1. **Reliability**: Must handle multi-hour analysis jobs
2. **Observability**: Need to track workflow progress
3. **Azure Native**: Already using Azure OpenAI
4. **Developer Experience**: Well-documented, mature

### How to Implement?

#### Step 1: Install Packages

```bash
cd src/Api
dotnet add package Microsoft.Azure.Functions.Worker
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.DurableTask
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.Http
dotnet add package Microsoft.Azure.WebJobs.Extensions.DurableTask
```

#### Step 2: Create Orchestrator Function

```csharp
[Function(nameof(AnalyzeRepositoryOrchestrator))]
public async Task<AnalysisResult> AnalyzeRepositoryOrchestrator(
    [OrchestrationTrigger] TaskOrchestrationContext context)
{
    var input = context.GetInput<AnalyzeRepoRequest>();

    // Step 1: Clone repository
    var repoPath = await context.CallActivityAsync<string>(
        nameof(CloneRepositoryActivity),
        input.RepositoryUrl);

    // Step 2: Find C# files
    var files = await context.CallActivityAsync<List<string>>(
        nameof(FindCSharpFilesActivity),
        repoPath);

    // Step 3: Analyze files in parallel (fan-out)
    var analysisTasks = files.Select(file =>
        context.CallActivityAsync<FileAnalysisResult>(
            nameof(AnalyzeFileActivity),
            file));

    var analysisResults = await Task.WhenAll(analysisTasks);

    // Step 4: Generate AI explanations for violations (fan-out)
    var explanationTasks = analysisResults
        .SelectMany(r => r.Violations)
        .Select(v => context.CallActivityAsync<AiExplanation>(
            nameof(ExplainViolationActivity),
            v));

    var explanations = await Task.WhenAll(explanationTasks);

    // Step 5: Store results
    await context.CallActivityAsync(
        nameof(StoreResultsActivity),
        new { analysisResults, explanations });

    return new AnalysisResult
    {
        JobId = input.JobId,
        FileCount = files.Count,
        TotalViolations = analysisResults.Sum(r => r.Violations.Count)
    };
}
```

#### Step 3: Create Activity Functions

```csharp
[Function(nameof(CloneRepositoryActivity))]
public async Task<string> CloneRepositoryActivity(
    [ActivityTrigger] string repositoryUrl)
{
    _logger.LogInformation("Cloning repository: {Url}", repositoryUrl);

    var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    // Use LibGit2Sharp or Process to clone
    await CloneRepo(repositoryUrl, tempPath);

    return tempPath;
}

[Function(nameof(AnalyzeFileActivity))]
public async Task<FileAnalysisResult> AnalyzeFileActivity(
    [ActivityTrigger] string filePath)
{
    _logger.LogInformation("Analyzing file: {File}", filePath);

    var code = await File.ReadAllTextAsync(filePath);
    var result = await _codeAnalyzer.AnalyzeAsync(code, filePath);

    return new FileAnalysisResult
    {
        FilePath = filePath,
        Violations = result.Violations,
        Metrics = result.Metrics
    };
}

[Function(nameof(ExplainViolationActivity))]
public async Task<AiExplanation> ExplainViolationActivity(
    [ActivityTrigger] ViolationInput input)
{
    _logger.LogInformation("Generating AI explanation for {RuleId}", input.Violation.RuleId);

    var explanation = await _aiService.ExplainViolationAsync(
        input.Violation,
        input.CodeContext,
        input.FilePath);

    return new AiExplanation
    {
        ViolationId = input.Violation.RuleId,
        Explanation = explanation.Explanation,
        TokensUsed = explanation.TokenUsage?.TotalTokens ?? 0
    };
}
```

#### Step 4: Create HTTP Trigger to Start Orchestration

```csharp
[Function(nameof(StartAnalysis))]
public async Task<HttpResponseData> StartAnalysis(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "analysis/start")]
    HttpRequestData req,
    [DurableClient] DurableTaskClient client)
{
    var request = await req.ReadFromJsonAsync<AnalyzeRepoRequest>();

    var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
        nameof(AnalyzeRepositoryOrchestrator),
        request);

    _logger.LogInformation("Started orchestration with ID = {InstanceId}", instanceId);

    var response = req.CreateResponse(HttpStatusCode.Accepted);
    await response.WriteAsJsonAsync(new
    {
        InstanceId = instanceId,
        StatusQueryUrl = $"/api/analysis/status/{instanceId}"
    });

    return response;
}

[Function(nameof(GetAnalysisStatus))]
public async Task<HttpResponseData> GetAnalysisStatus(
    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "analysis/status/{instanceId}")]
    HttpRequestData req,
    [DurableClient] DurableTaskClient client,
    string instanceId)
{
    var metadata = await client.GetInstanceAsync(instanceId);

    var response = req.CreateResponse(HttpStatusCode.OK);
    await response.WriteAsJsonAsync(new
    {
        InstanceId = instanceId,
        RuntimeStatus = metadata?.RuntimeStatus.ToString(),
        CreatedTime = metadata?.CreatedTime,
        LastUpdatedTime = metadata?.LastUpdatedTime,
        Output = metadata?.ReadOutputAs<AnalysisResult>()
    });

    return response;
}
```

#### Step 5: Configure Storage

**local.settings.json**:
```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

**For Production** (appsettings.json):
```json
{
  "AzureWebJobsStorage": "DefaultEndpointsProtocol=https;AccountName=myaccount;AccountKey=..."
}
```

#### Step 6: Add Retry Policies

```csharp
var retryOptions = new TaskOptions
{
    RetryPolicy = new RetryPolicy(
        maxNumberOfAttempts: 3,
        firstRetryInterval: TimeSpan.FromSeconds(5))
    {
        BackoffCoefficient = 2.0,
        MaxRetryInterval = TimeSpan.FromMinutes(1)
    }
};

var result = await context.CallActivityAsync<string>(
    nameof(CloneRepositoryActivity),
    input.RepositoryUrl,
    retryOptions);
```

---

## File Structure (Sprint 4)

```
src/
├── Api/                          # Existing API project
│   ├── Controllers/
│   │   ├── JobsController.cs    # Update to use Durable Client
│   │   └── AnalysisController.cs
│   ├── Program.cs                # Add Durable Functions services
│   └── appsettings.json          # Add AzureWebJobsStorage
│
├── Functions/                    # NEW: Durable Functions project
│   ├── Orchestrators/
│   │   └── AnalyzeRepositoryOrchestrator.cs
│   ├── Activities/
│   │   ├── CloneRepositoryActivity.cs
│   │   ├── FindCSharpFilesActivity.cs
│   │   ├── AnalyzeFileActivity.cs
│   │   ├── ExplainViolationActivity.cs
│   │   └── StoreResultsActivity.cs
│   ├── HttpTriggers/
│   │   ├── StartAnalysisFunction.cs
│   │   └── GetStatusFunction.cs
│   ├── Models/
│   │   ├── AnalyzeRepoRequest.cs
│   │   ├── FileAnalysisResult.cs
│   │   └── AiExplanation.cs
│   ├── host.json
│   ├── local.settings.json
│   └── Program.cs
│
└── ... (other existing projects)
```

---

## Implementation Tasks

### Backend Tasks
1. ✅ Create Sprint 4 detailed plan
2. ⬜ Create Functions project structure
3. ⬜ Install Durable Functions packages
4. ⬜ Implement orchestrator function
5. ⬜ Implement activity functions:
   - Clone repository
   - Find C# files
   - Analyze file
   - Explain violation
   - Store results
6. ⬜ Add HTTP triggers for start/status
7. ⬜ Configure retry policies
8. ⬜ Add durable entity for job tracking
9. ⬜ Update API to use Durable Client
10. ⬜ Configure Azure Storage (local emulator)

### Testing Tasks
11. ⬜ Write orchestrator tests
12. ⬜ Write activity function tests
13. ⬜ Integration test for full workflow
14. ⬜ Test retry behavior
15. ⬜ Test parallel execution

### Documentation Tasks
16. ⬜ Create ADR #004: Durable Functions vs Alternatives
17. ⬜ Update sprint tracking
18. ⬜ Create SPRINT4-DEMO.md

---

## Success Metrics

| Metric | Target | How to Measure |
|--------|--------|----------------|
| Job persistence | 100% | Restart API mid-job, verify resume |
| Workflow completion | >95% | Run 100 jobs, measure success rate |
| Retry effectiveness | Recovers from transient failures | Inject failures, verify retries |
| Parallel speedup | 2-3x for 10+ files | Compare sequential vs parallel |
| Monitoring visibility | Full execution history | Query Durable Functions history API |

---

## Testing Strategy

### Unit Tests
- Orchestrator logic (using mocks)
- Activity function logic
- Retry policy configuration

### Integration Tests
- End-to-end workflow execution
- Parallel file analysis
- Failure and retry scenarios

### Manual Tests
1. Start analysis job → Stop API → Restart API → Verify continuation
2. Submit 100-file repo → Verify parallel execution
3. Inject network failure → Verify automatic retry
4. Query job status during execution → Verify progress updates

---

## Deployment Considerations

### Local Development
- Use Azure Storage Emulator (Azurite)
- Run Functions host locally
- API and Functions can run side-by-side

### Production (Future)
- Deploy Functions to Azure Functions App
- Use Azure Storage account for state
- Configure Application Insights for monitoring
- Set up auto-scaling rules

---

## Cost Estimates

**Azure Durable Functions Pricing** (Pay-as-you-go):
- Orchestrations: $1.50 per million
- Activities: $0.20 per million
- Storage: ~$0.05/GB/month

**Example**: 1000 analysis jobs/month
- Each job: 1 orchestration + 10 activities = 11 executions
- Total: 11,000 executions/month
- Cost: ~$0.02/month + storage

**Conclusion**: Extremely affordable for MVP scale

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Durable Functions learning curve | Delay | Comprehensive examples in this plan |
| Azure Storage dependency | Can't run without | Use local emulator for dev |
| Orchestrator determinism requirement | Bugs | Follow Durable Functions constraints |
| Cold start latency | Slow first request | Use consumption plan warmup |

---

## References

- [Azure Durable Functions Documentation](https://learn.microsoft.com/en-us/azure/azure-functions/durable/)
- [Durable Functions Patterns](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview?tabs=in-process%2Cnodejs-v3%2Cv1-model&pivots=csharp#application-patterns)
- [Orchestrator Code Constraints](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints)
- [Fan-out/Fan-in Pattern](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-cloud-backup)

---

**Next**: Implement Durable Functions project and orchestration logic
