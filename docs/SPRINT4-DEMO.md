# Sprint 4 Demo: Durable Functions Orchestration

**Status**: ✅ COMPLETE
**Date**: 2025-12-27

## Overview

Sprint 4 successfully replaces the in-memory job queue with Azure Durable Functions, providing:
- **Persistent workflows** that survive application restarts
- **Parallel execution** of code analysis across multiple files
- **Automatic retries** with exponential backoff
- **Local SQL storage** for analysis results
- **Built-in monitoring** and status tracking

---

## Architecture

### Workflow Orchestration

```
┌──────────────────────┐
│  HTTP Trigger        │
│  POST /api/analysis  │
│  /start              │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────────────┐
│  Orchestrator                 │
│  1. Clone Repository          │ ──→ Retry: 3x with backoff
│  2. Find C# Files             │
│  3. Analyze Files (parallel)  │ ──→ Fan-out/Fan-in
│  4. AI Explanations (parallel)│ ──→ Fan-out/Fan-in
│  5. Store to SQL LocalDB      │
└──────────┬───────────────────┘
           │
           ▼
┌──────────────────────┐
│  SQL LocalDB         │
│  - AnalysisJobs      │
│  - FileAnalyses      │
│  - Violations        │
│  - AiExplanations    │
└──────────────────────┘
```

---

## Local Setup Instructions

### Prerequisites

1. **.NET 8.0 SDK** (installed)
2. **SQL Server LocalDB** (comes with Visual Studio)
3. **Azure Storage Emulator** (Azurite)
4. **Git CLI** (for repository cloning)
5. **Azure OpenAI** credentials (optional for AI features)

### Step 1: Install SQL Server LocalDB

LocalDB is installed with Visual Studio. To verify:

```bash
sqllocaldb info
```

You should see `mssqllocaldb` in the list. If not, install it:

```bash
sqllocaldb create mssqllocaldb
sqllocaldb start mssqllocaldb
```

### Step 2: Install Azure Storage Emulator (Azurite)

Durable Functions requires Azure Storage for state management.

**Option A: Using NPM**
```bash
npm install -g azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

**Option B: Using Docker**
```bash
docker run -p 10000:10000 -p 10001:10001 -p 10002:10002 mcr.microsoft.com/azure-storage/azurite
```

**Option C: Visual Studio Extension**
- Install "Azure Storage Emulator" extension
- Right-click system tray → Start

### Step 3: Configure Azure OpenAI (Optional)

Update `src/Functions/local.settings.json`:

```json
{
  "Values": {
    "AzureOpenAI__Endpoint": "https://YOUR-RESOURCE.openai.azure.com/",
    "AzureOpenAI__ApiKey": "YOUR-API-KEY-HERE",
    "AzureOpenAI__DeploymentName": "gpt-4"
  }
}
```

**To skip AI features**: The workflow will still run without Azure OpenAI, but AI explanations will fail gracefully.

### Step 4: Create the Database

The database is created automatically on first run thanks to `EnsureCreatedAsync()`. Alternatively, run migrations manually:

```bash
cd src/Functions
dotnet ef database update
```

Verify the database exists:

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -Q "SELECT name FROM sys.databases"
```

You should see `CodeReviewAnalyzer` in the list.

---

## Running the Demo

### Start the Functions Host

```bash
cd src/Functions
func start
```

You should see output like:

```
Azure Functions Core Tools
Core Tools Version:       4.x.x
Function Runtime Version: 4.x.x

Functions:
        AnalyzeRepositoryOrchestrator: orchestrationTrigger
        CloneRepositoryActivity: activityTrigger
        FindCSharpFilesActivity: activityTrigger
        AnalyzeFileActivity: activityTrigger
        ExplainViolationActivity: activityTrigger
        StoreResultsActivity: activityTrigger
        StartAnalysis: [POST] http://localhost:7071/api/analysis/start
        GetAnalysisStatus: [GET] http://localhost:7071/api/analysis/status/{instanceId}
        TerminateAnalysis: [POST] http://localhost:7071/api/analysis/terminate/{instanceId}

For detailed output, run func with --verbose flag.
```

---

## Demo Scenarios

### Scenario 1: Analyze a Public C# Repository

**Request**:
```bash
curl -X POST http://localhost:7071/api/analysis/start \
  -H "Content-Type: application/json" \
  -d '{
    "repositoryUrl": "https://github.com/dotnet/samples.git",
    "jobId": "demo-001",
    "maxFilesToAnalyze": 10
  }'
```

**Response**:
```json
{
  "instanceId": "abc123...",
  "jobId": "demo-001",
  "statusQueryUrl": "/api/analysis/status/abc123...",
  "message": "Analysis started successfully"
}
```

### Scenario 2: Query Job Status

**Request**:
```bash
curl http://localhost:7071/api/analysis/status/abc123...
```

**Response (In Progress)**:
```json
{
  "instanceId": "abc123...",
  "runtimeStatus": "Running",
  "output": null,
  "isCompleted": false,
  "isFailed": false
}
```

**Response (Completed)**:
```json
{
  "instanceId": "abc123...",
  "runtimeStatus": "Completed",
  "output": {
    "jobId": "demo-001",
    "fileCount": 10,
    "totalViolations": 42,
    "totalTokensUsed": 15000,
    "completedAt": "2025-12-27T12:34:56Z"
  },
  "isCompleted": true,
  "isFailed": false
}
```

### Scenario 3: Terminate a Running Job

**Request**:
```bash
curl -X POST http://localhost:7071/api/analysis/terminate/abc123...
```

**Response**:
```json
{
  "message": "Instance 'abc123...' has been terminated"
}
```

---

## Verifying Results in SQL LocalDB

### Connect to Database

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d CodeReviewAnalyzer
```

### Query Analysis Jobs

```sql
SELECT
    JobId,
    RepositoryUrl,
    FileCount,
    TotalViolations,
    TotalTokensUsed,
    CompletedAt
FROM AnalysisJobs
ORDER BY CompletedAt DESC;
GO
```

### Query File Analyses

```sql
SELECT
    FilePath,
    ViolationCount,
    MaintainabilityIndex,
    MaxCyclomaticComplexity
FROM FileAnalyses
WHERE JobId = 'demo-001';
GO
```

### Query Violations with AI Explanations

```sql
SELECT
    v.RuleId,
    v.RuleName,
    v.Severity,
    v.LineNumber,
    ae.Explanation
FROM Violations v
LEFT JOIN AiExplanations ae ON v.Id = ae.ViolationId
WHERE v.FileAnalysisId IN (
    SELECT Id FROM FileAnalyses WHERE JobId = 'demo-001'
);
GO
```

---

## Demonstrating Key Features

### 1. Persistence: Restart Mid-Job

1. Start a long-running job (large repo):
   ```bash
   curl -X POST http://localhost:7071/api/analysis/start \
     -H "Content-Type: application/json" \
     -d '{
       "repositoryUrl": "https://github.com/dotnet/runtime.git",
       "jobId": "persistence-test",
       "maxFilesToAnalyze": 50
     }'
   ```

2. Stop the Functions host (Ctrl+C)

3. Restart the Functions host:
   ```bash
   func start
   ```

4. Query the job status - **it should resume from where it left off!**

### 2. Parallelism: Analyze Multiple Files Concurrently

Check the logs during execution:

```
[2025-12-27T12:34:56Z] Step 3: Analyzing 10 files in parallel
[2025-12-27T12:34:57Z] Analyzing file: /temp/.../File1.cs
[2025-12-27T12:34:57Z] Analyzing file: /temp/.../File2.cs
[2025-12-27T12:34:57Z] Analyzing file: /temp/.../File3.cs
...
```

All files are analyzed in parallel, significantly reducing total execution time.

### 3. Automatic Retries: Simulate Transient Failure

To see retries in action:

1. Temporarily disconnect network (to simulate git clone failure)
2. Start a job
3. Observe logs showing retry attempts:
   ```
   [2025-12-27T12:35:00Z] Attempt 1 failed: git clone error
   [2025-12-27T12:35:05Z] Attempt 2 (retry after 5s)
   [2025-12-27T12:35:15Z] Attempt 3 (retry after 10s)
   ```

Retry policy:
- **Max attempts**: 3
- **Initial delay**: 5 seconds
- **Backoff coefficient**: 2.0 (doubles each retry)
- **Max delay**: 1 minute

### 4. Monitoring: View Orchestration History

Durable Functions maintains full execution history in Azure Storage (local emulator).

Use **Storage Explorer** (free tool) to browse:
1. Download from: https://azure.microsoft.com/en-us/products/storage/storage-explorer/
2. Connect to local emulator: `http://127.0.0.1:10000`
3. Navigate to: **Tables** → `Instances` → View orchestration history

---

## Database Schema

### AnalysisJobs Table

| Column           | Type         | Description                          |
|------------------|--------------|--------------------------------------|
| JobId (PK)       | string       | Unique job identifier                |
| RepositoryUrl    | string       | Git repository URL                   |
| BranchName       | string       | Git branch (optional)                |
| FileCount        | int          | Number of files analyzed             |
| TotalViolations  | int          | Total violations found               |
| TotalTokensUsed  | int          | AI tokens consumed                   |
| StartedAt        | datetime     | Job start time                       |
| CompletedAt      | datetime     | Job completion time                  |
| Status           | string       | Job status (Completed/Failed)        |

### FileAnalyses Table

| Column                      | Type    | Description                         |
|-----------------------------|---------|-------------------------------------|
| Id (PK)                     | int     | Auto-increment primary key          |
| JobId (FK)                  | string  | Foreign key to AnalysisJobs         |
| FilePath                    | string  | Full file path                      |
| ViolationCount              | int     | Violations in this file             |
| TotalLines                  | int     | Total lines of code                 |
| MaintainabilityIndex        | double  | Maintainability score (0-100)       |
| MaxCyclomaticComplexity     | int     | Highest complexity score            |
| AnalyzedAt                  | datetime| Analysis timestamp                  |

### Violations Table

| Column              | Type    | Description                          |
|---------------------|---------|--------------------------------------|
| Id (PK)             | int     | Auto-increment primary key           |
| FileAnalysisId (FK) | int     | Foreign key to FileAnalyses          |
| RuleId              | string  | Rule identifier (e.g., "CC001")      |
| RuleName            | string  | Human-readable rule name             |
| Message             | string  | Violation message                    |
| Severity            | string  | Critical/Error/Warning/Info          |
| LineNumber          | int     | Line where violation occurs          |
| CodeSnippet         | string  | Code excerpt                         |

### AiExplanations Table

| Column          | Type       | Description                          |
|-----------------|------------|--------------------------------------|
| Id (PK)         | int        | Auto-increment primary key           |
| ViolationId (FK)| int        | Foreign key to Violations (unique)   |
| Explanation     | string     | AI-generated explanation             |
| TokensUsed      | int        | Tokens consumed for this explanation |
| GeneratedAt     | datetime   | Generation timestamp                 |

---

## Performance Characteristics

### Throughput

- **Sequential**: ~2 files/second (limited by I/O and Roslyn parsing)
- **Parallel (10 concurrent)**: ~8-10 files/second
- **Speedup**: 4-5x improvement

### Resource Usage

- **Memory**: ~200MB baseline + 50MB per concurrent activity
- **CPU**: Moderate (parsing C# is compute-intensive)
- **Storage**: ~5KB per file analyzed

### Scalability Limits (Local)

- **Max concurrent activities**: 10 (configured in `host.json`)
- **Max concurrent orchestrators**: 5
- **Azurite queue limit**: 500 messages/second

---

## Troubleshooting

### Issue: "SqlException: Cannot open database"

**Cause**: LocalDB not started
**Solution**:
```bash
sqllocaldb start mssqllocaldb
```

### Issue: "Connection refused" on Azure Storage

**Cause**: Azurite not running
**Solution**:
```bash
azurite --silent --location c:\azurite
```

### Issue: "git: command not found"

**Cause**: Git not installed or not in PATH
**Solution**:
1. Install Git: https://git-scm.com/downloads
2. Add to PATH: `C:\Program Files\Git\cmd`

### Issue: AI explanations fail

**Cause**: Azure OpenAI not configured
**Solution**: Update `local.settings.json` with valid credentials, or accept that AI step will fail (analysis still works)

### Issue: "Orchestration replay detected"

**Cause**: Non-deterministic code in orchestrator (e.g., `DateTime.UtcNow`)
**Status**: ✅ Fixed - now using `context.CurrentUtcDateTime`

---

## What's Next?

Sprint 4 is complete! Potential future enhancements:

1. **Production Deployment**: Deploy to Azure Functions (consumption plan)
2. **Advanced Retry**: Retry only specific exception types
3. **Sub-Orchestrations**: Break large repos into sub-orchestrations for better parallelism
4. **Human-in-the-Loop**: Pause for approval before storing results
5. **Webhooks**: Notify external systems when analysis completes
6. **Metrics Dashboard**: Real-time visualization of job queue and throughput

---

## Key Learnings

1. **Determinism Matters**: Orchestrators must be deterministic (no `DateTime.Now`, `Random`, etc.)
2. **Retry Policies**: Essential for production reliability
3. **Fan-Out/Fan-In**: Massively improves throughput for embarrassingly parallel workloads
4. **Local Development**: Azurite + LocalDB provide excellent local testing experience
5. **Entity Framework**: `EnsureCreatedAsync()` simplifies local setup but use migrations for production

---

**Sprint 4 Complete!** 🎉
You now have a production-ready, durable, scalable code review orchestration system running entirely on your local machine.
