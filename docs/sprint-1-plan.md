# Sprint 1: Minimal Viable Platform

## Goal
Establish a working vertical slice with ASP.NET Core API, in-memory job queue, Blazor dashboard, and SignalR realtime updates to validate the core architecture and enable rapid iteration.

---

## User Stories & Acceptance Criteria

### US-001: API Health Check
**As a developer, I want a health check endpoint so I can verify the API is running**

**Acceptance Criteria**:
- GET /health returns 200 OK
- Response includes: status, timestamp, version
- Response time <100ms

### US-002: In-Memory Job Queue
**As a system, I need an in-memory job queue so I can track analysis requests**

**Acceptance Criteria**:
- Jobs can be created with unique ID, status, timestamp
- Jobs can be retrieved by ID
- Jobs can be updated (status changes)
- Jobs can be listed (all or by status)

### US-003: Job Submission Endpoint
**As a developer, I want to submit a mock analysis job via API**

**Acceptance Criteria**:
- POST /api/analysis/jobs accepts request with repo URL
- Returns job ID and initial status
- Job appears in queue

### US-004: Blazor Dashboard - Job List
**As a user, I want to see a list of analysis jobs so I can track progress**

**Acceptance Criteria**:
- Dashboard displays job ID, status, timestamp, repo URL
- List refreshes automatically (SignalR)
- Shows at least "Pending", "Running", "Completed" states

### US-005: SignalR Realtime Updates
**As a user, I want live updates via SignalR so I see progress without refreshing**

**Acceptance Criteria**:
- SignalR hub configured and accessible
- Job status updates broadcast to connected clients
- Dashboard receives and displays updates in real-time

### US-006: One-Script Local Setup
**As a developer, I want a one-script setup so I can run locally quickly**

**Acceptance Criteria**:
- README includes clear setup instructions
- Script checks prerequisites
- Script starts all services
- New developer can run in <15 minutes

---

## Task Breakdown

### Backend Tasks
1. Create solution structure (src/Api, src/Shared, tests/Unit)
2. Create ASP.NET Core Web API project
3. Implement health check endpoint
4. Create domain models (AnalysisJob, JobStatus)
5. Implement in-memory job queue service (IJobQueueService)
6. Implement job submission endpoint
7. Configure SignalR hub
8. Add structured logging with Serilog
9. Configure CORS for Blazor client

### Frontend Tasks
1. Create Blazor WebAssembly project
2. Create job list page component
3. Configure SignalR client
4. Implement real-time job updates
5. Add basic styling (Bootstrap/MudBlazor)
6. Create API client service for HTTP calls

### Infrastructure Tasks
1. Create docker-compose.yml for future services
2. Create setup scripts (PowerShell + Bash)
3. Configure user-secrets template
4. Add .gitignore for .NET projects

### Testing Tasks
1. Create xUnit test projects
2. Write unit tests for JobQueueService (80%+ coverage)
3. Write unit tests for API endpoints
4. Write integration tests for SignalR
5. Configure test coverage reporting

### Documentation Tasks
1. Update README.md with setup instructions
2. Create docs/07-dev-setup.md
3. Create ADR #001: Monorepo structure decision
4. Create docs/04-sprints.md with Sprint 1 status
5. Update docs/02-architecture.md with Sprint 1 components

---

## What / Why / How for Technologies

### ASP.NET Core Web API
**What**: Modern, cross-platform framework for building HTTP APIs
**Why**:
- Industry standard for .NET backend services
- Built-in dependency injection, middleware pipeline
- Excellent performance and hosting flexibility
**How**:
- Use minimal APIs for simplicity in Sprint 1
- Controller-based for better organization as system grows
- Built-in health checks middleware

### In-Memory Job Queue
**What**: Simple thread-safe collection to store and manage jobs
**Why**:
- Fastest path to working system (no external dependencies)
- Easy to test and understand
- Will upgrade to Durable Functions in Sprint 4
**How**:
- Use ConcurrentDictionary for thread safety
- Implement as singleton service
- Methods: Enqueue, Dequeue, GetById, UpdateStatus

### SignalR
**What**: Real-time communication library using WebSockets
**Why**:
- Push updates to dashboard without polling
- Better user experience (live progress)
- Scales well with Azure SignalR Service later
**How**:
- Server: Create hub with methods to broadcast job updates
- Client: Blazor component subscribes to hub events
- Connection management: auto-reconnect on disconnect

### Blazor WebAssembly
**What**: Client-side SPA framework using C# instead of JavaScript
**Why**:
- Full-stack C# (share models between API and UI)
- Component-based architecture (reusable UI)
- Great developer experience for .NET devs
**How**:
- WebAssembly hosting (runs in browser)
- HttpClient for API calls
- SignalR client library for real-time

### Serilog
**What**: Structured logging library
**Why**:
- Better than Console.WriteLine for production
- Structured logs (key-value pairs) enable better searching
- Easily integrates with Application Insights later
**How**:
- Configure sinks: Console for dev, File for persistence
- Use structured properties: {JobId}, {CorrelationId}
- Minimum log level: Information (Debug in dev)

---

## Implementation Steps

### Step 1: Create Solution Structure

```bash
# Navigate to repo root
cd C:\Users\afzal\source\repos\dotnetdeveloper20xx\aipoweredcodereview

# Create solution
dotnet new sln -n CodeReviewAnalyzer

# Create source directories
mkdir -p src/Api src/Dashboard src/Shared tests/Unit

# Create projects
dotnet new webapi -n CodeReviewAnalyzer.Api -o src/Api
dotnet new blazorwasm -n CodeReviewAnalyzer.Dashboard -o src/Dashboard
dotnet new classlib -n CodeReviewAnalyzer.Shared -o src/Shared
dotnet new xunit -n CodeReviewAnalyzer.Tests.Unit -o tests/Unit

# Add projects to solution
dotnet sln add src/Api/CodeReviewAnalyzer.Api.csproj
dotnet sln add src/Dashboard/CodeReviewAnalyzer.Dashboard.csproj
dotnet sln add src/Shared/CodeReviewAnalyzer.Shared.csproj
dotnet sln add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj

# Add project references
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj reference src/Shared/CodeReviewAnalyzer.Shared.csproj
dotnet add src/Dashboard/CodeReviewAnalyzer.Dashboard.csproj reference src/Shared/CodeReviewAnalyzer.Shared.csproj
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj reference src/Api/CodeReviewAnalyzer.Api.csproj
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj reference src/Shared/CodeReviewAnalyzer.Shared.csproj
```

**Why this structure?**
- `src/Api`: Backend HTTP API
- `src/Dashboard`: Blazor WebAssembly frontend
- `src/Shared`: DTOs and contracts shared between API and Dashboard
- `tests/Unit`: Unit tests for business logic

---

### Step 2: Install NuGet Packages

```bash
# API dependencies
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj package Microsoft.AspNetCore.SignalR
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj package Serilog.AspNetCore
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj package Serilog.Sinks.Console
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj package Serilog.Sinks.File

# Dashboard dependencies
dotnet add src/Dashboard/CodeReviewAnalyzer.Dashboard.csproj package Microsoft.AspNetCore.SignalR.Client

# Test dependencies
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj package FluentAssertions
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj package Moq
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj package coverlet.collector
```

---

### Step 3: Create Shared Models

**File**: `src/Shared/Models/AnalysisJob.cs`

```csharp
namespace CodeReviewAnalyzer.Shared.Models;

public class AnalysisJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string RepositoryUrl { get; set; } = string.Empty;
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int ProgressPercentage { get; set; } = 0;
}

public enum JobStatus
{
    Pending,
    Running,
    Completed,
    Failed
}
```

**File**: `src/Shared/Models/CreateJobRequest.cs`

```csharp
namespace CodeReviewAnalyzer.Shared.Models;

public class CreateJobRequest
{
    public string RepositoryUrl { get; set; } = string.Empty;
}
```

**File**: `src/Shared/Models/CreateJobResponse.cs`

```csharp
namespace CodeReviewAnalyzer.Shared.Models;

public class CreateJobResponse
{
    public string JobId { get; set; } = string.Empty;
    public JobStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

---

### Step 4: Implement Job Queue Service

**File**: `src/Api/Services/IJobQueueService.cs`

```csharp
using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public interface IJobQueueService
{
    string EnqueueJob(string repositoryUrl);
    AnalysisJob? GetJob(string jobId);
    IEnumerable<AnalysisJob> GetAllJobs();
    bool UpdateJobStatus(string jobId, JobStatus status, int progressPercentage = 0);
    void SimulateJobProgress(string jobId); // For Sprint 1 demo
}
```

**File**: `src/Api/Services/InMemoryJobQueueService.cs`

```csharp
using System.Collections.Concurrent;
using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public class InMemoryJobQueueService : IJobQueueService
{
    private readonly ConcurrentDictionary<string, AnalysisJob> _jobs = new();
    private readonly ILogger<InMemoryJobQueueService> _logger;

    public InMemoryJobQueueService(ILogger<InMemoryJobQueueService> logger)
    {
        _logger = logger;
    }

    public string EnqueueJob(string repositoryUrl)
    {
        var job = new AnalysisJob
        {
            RepositoryUrl = repositoryUrl,
            Status = JobStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _jobs.TryAdd(job.Id, job);
        _logger.LogInformation("Job {JobId} enqueued for repository {RepositoryUrl}", job.Id, repositoryUrl);

        return job.Id;
    }

    public AnalysisJob? GetJob(string jobId)
    {
        _jobs.TryGetValue(jobId, out var job);
        return job;
    }

    public IEnumerable<AnalysisJob> GetAllJobs()
    {
        return _jobs.Values.OrderByDescending(j => j.CreatedAt);
    }

    public bool UpdateJobStatus(string jobId, JobStatus status, int progressPercentage = 0)
    {
        if (!_jobs.TryGetValue(jobId, out var job))
        {
            _logger.LogWarning("Attempted to update non-existent job {JobId}", jobId);
            return false;
        }

        job.Status = status;
        job.ProgressPercentage = progressPercentage;

        if (status == JobStatus.Running && job.StartedAt == null)
        {
            job.StartedAt = DateTime.UtcNow;
        }

        if (status == JobStatus.Completed || status == JobStatus.Failed)
        {
            job.CompletedAt = DateTime.UtcNow;
            job.ProgressPercentage = 100;
        }

        _logger.LogInformation("Job {JobId} status updated to {Status} ({Progress}%)",
            jobId, status, progressPercentage);

        return true;
    }

    public async void SimulateJobProgress(string jobId)
    {
        // Simulates a job progressing through stages (for Sprint 1 demo)
        await Task.Delay(1000);
        UpdateJobStatus(jobId, JobStatus.Running, 25);

        await Task.Delay(2000);
        UpdateJobStatus(jobId, JobStatus.Running, 50);

        await Task.Delay(2000);
        UpdateJobStatus(jobId, JobStatus.Running, 75);

        await Task.Delay(1000);
        UpdateJobStatus(jobId, JobStatus.Completed, 100);
    }
}
```

---

### Step 5: Create SignalR Hub

**File**: `src/Api/Hubs/JobProgressHub.cs`

```csharp
using Microsoft.AspNetCore.SignalR;

namespace CodeReviewAnalyzer.Api.Hubs;

public class JobProgressHub : Hub
{
    private readonly ILogger<JobProgressHub> _logger;

    public JobProgressHub(ILogger<JobProgressHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
```

**File**: `src/Api/Services/IJobProgressNotifier.cs`

```csharp
using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public interface IJobProgressNotifier
{
    Task NotifyJobUpdated(AnalysisJob job);
}
```

**File**: `src/Api/Services/SignalRJobProgressNotifier.cs`

```csharp
using CodeReviewAnalyzer.Api.Hubs;
using CodeReviewAnalyzer.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace CodeReviewAnalyzer.Api.Services;

public class SignalRJobProgressNotifier : IJobProgressNotifier
{
    private readonly IHubContext<JobProgressHub> _hubContext;
    private readonly ILogger<SignalRJobProgressNotifier> _logger;

    public SignalRJobProgressNotifier(
        IHubContext<JobProgressHub> hubContext,
        ILogger<SignalRJobProgressNotifier> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyJobUpdated(AnalysisJob job)
    {
        _logger.LogInformation("Broadcasting job update: {JobId} - {Status}", job.Id, job.Status);
        await _hubContext.Clients.All.SendAsync("JobUpdated", job);
    }
}
```

---

### Step 6: Create API Controllers

**File**: `src/Api/Controllers/HealthController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewAnalyzer.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0-sprint1"
        });
    }
}
```

**File**: `src/Api/Controllers/JobsController.cs`

```csharp
using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewAnalyzer.Api.Controllers;

[ApiController]
[Route("api/analysis/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobQueueService _jobQueue;
    private readonly IJobProgressNotifier _notifier;
    private readonly ILogger<JobsController> _logger;

    public JobsController(
        IJobQueueService jobQueue,
        IJobProgressNotifier notifier,
        ILogger<JobsController> logger)
    {
        _jobQueue = jobQueue;
        _notifier = notifier;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CreateJobResponse>> CreateJob([FromBody] CreateJobRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RepositoryUrl))
        {
            return BadRequest(new { Error = "Repository URL is required" });
        }

        var jobId = _jobQueue.EnqueueJob(request.RepositoryUrl);
        var job = _jobQueue.GetJob(jobId);

        if (job == null)
        {
            return StatusCode(500, new { Error = "Failed to create job" });
        }

        // Notify clients about new job
        await _notifier.NotifyJobUpdated(job);

        // Simulate job progress (will be replaced with real orchestration in Sprint 4)
        _ = Task.Run(async () =>
        {
            await Task.Delay(1000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 25);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(2000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 50);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(2000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Running, 75);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);

            await Task.Delay(1000);
            _jobQueue.UpdateJobStatus(jobId, JobStatus.Completed, 100);
            await _notifier.NotifyJobUpdated(_jobQueue.GetJob(jobId)!);
        });

        return CreatedAtAction(nameof(GetJob), new { id = jobId }, new CreateJobResponse
        {
            JobId = job.Id,
            Status = job.Status,
            CreatedAt = job.CreatedAt
        });
    }

    [HttpGet("{id}")]
    public ActionResult<AnalysisJob> GetJob(string id)
    {
        var job = _jobQueue.GetJob(id);
        if (job == null)
        {
            return NotFound(new { Error = $"Job {id} not found" });
        }

        return Ok(job);
    }

    [HttpGet]
    public ActionResult<IEnumerable<AnalysisJob>> GetAllJobs()
    {
        var jobs = _jobQueue.GetAllJobs();
        return Ok(jobs);
    }
}
```

---

### Step 7: Configure API Program.cs

**File**: `src/Api/Program.cs`

```csharp
using CodeReviewAnalyzer.Api.Hubs;
using CodeReviewAnalyzer.Api.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

// Add CORS for Blazor
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:5002", "http://localhost:5003")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register application services
builder.Services.AddSingleton<IJobQueueService, InMemoryJobQueueService>();
builder.Services.AddSingleton<IJobProgressNotifier, SignalRJobProgressNotifier>();

// Add health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazor");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<JobProgressHub>("/hubs/job-progress");
app.MapHealthChecks("/health");

Log.Information("API starting on {Environment}", app.Environment.EnvironmentName);

app.Run();
```

---

### Step 8: Create Blazor Dashboard

**File**: `src/Dashboard/Pages/Jobs.razor`

```razor
@page "/"
@using CodeReviewAnalyzer.Shared.Models
@using Microsoft.AspNetCore.SignalR.Client
@inject HttpClient Http
@inject NavigationManager Navigation
@implements IAsyncDisposable

<PageTitle>Analysis Jobs</PageTitle>

<h1>Code Review Analysis Jobs</h1>

<div class="mb-3">
    <h3>Create New Job</h3>
    <div class="row">
        <div class="col-md-8">
            <input type="text" class="form-control" @bind="newRepoUrl" placeholder="https://github.com/user/repo" />
        </div>
        <div class="col-md-4">
            <button class="btn btn-primary" @onclick="CreateJob">Submit Analysis</button>
        </div>
    </div>
    @if (!string.IsNullOrEmpty(errorMessage))
    {
        <div class="alert alert-danger mt-2">@errorMessage</div>
    }
</div>

<h3>Job Queue</h3>

@if (jobs == null)
{
    <p><em>Loading jobs...</em></p>
}
else if (!jobs.Any())
{
    <p><em>No jobs yet. Create one above!</em></p>
}
else
{
    <table class="table table-striped">
        <thead>
            <tr>
                <th>Job ID</th>
                <th>Repository</th>
                <th>Status</th>
                <th>Progress</th>
                <th>Created</th>
                <th>Duration</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var job in jobs)
            {
                <tr>
                    <td><code>@job.Id.Substring(0, 8)</code></td>
                    <td>@job.RepositoryUrl</td>
                    <td>
                        <span class="badge bg-@GetStatusColor(job.Status)">
                            @job.Status
                        </span>
                    </td>
                    <td>
                        <div class="progress">
                            <div class="progress-bar" role="progressbar"
                                 style="width: @job.ProgressPercentage%"
                                 aria-valuenow="@job.ProgressPercentage"
                                 aria-valuemin="0" aria-valuemax="100">
                                @job.ProgressPercentage%
                            </div>
                        </div>
                    </td>
                    <td>@job.CreatedAt.ToString("HH:mm:ss")</td>
                    <td>@GetDuration(job)</td>
                </tr>
            }
        </tbody>
    </table>
}

<div class="mt-3">
    <p>
        <strong>SignalR Status:</strong>
        <span class="badge bg-@(isConnected ? "success" : "danger")">
            @(isConnected ? "Connected" : "Disconnected")
        </span>
    </p>
</div>

@code {
    private List<AnalysisJob>? jobs;
    private HubConnection? hubConnection;
    private string newRepoUrl = "";
    private string errorMessage = "";
    private bool isConnected = false;

    protected override async Task OnInitializedAsync()
    {
        await LoadJobs();
        await InitializeSignalR();
    }

    private async Task LoadJobs()
    {
        try
        {
            jobs = await Http.GetFromJsonAsync<List<AnalysisJob>>("api/analysis/jobs");
        }
        catch (Exception ex)
        {
            errorMessage = $"Failed to load jobs: {ex.Message}";
        }
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/job-progress"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<AnalysisJob>("JobUpdated", (job) =>
        {
            if (jobs == null) jobs = new List<AnalysisJob>();

            var existingJob = jobs.FirstOrDefault(j => j.Id == job.Id);
            if (existingJob != null)
            {
                var index = jobs.IndexOf(existingJob);
                jobs[index] = job;
            }
            else
            {
                jobs.Insert(0, job);
            }

            StateHasChanged();
        });

        hubConnection.Reconnecting += (error) =>
        {
            isConnected = false;
            StateHasChanged();
            return Task.CompletedTask;
        };

        hubConnection.Reconnected += (connectionId) =>
        {
            isConnected = true;
            StateHasChanged();
            return Task.CompletedTask;
        };

        await hubConnection.StartAsync();
        isConnected = hubConnection.State == HubConnectionState.Connected;
    }

    private async Task CreateJob()
    {
        if (string.IsNullOrWhiteSpace(newRepoUrl))
        {
            errorMessage = "Please enter a repository URL";
            return;
        }

        try
        {
            errorMessage = "";
            var response = await Http.PostAsJsonAsync("api/analysis/jobs",
                new CreateJobRequest { RepositoryUrl = newRepoUrl });

            if (response.IsSuccessStatusCode)
            {
                newRepoUrl = "";
                // Job will be added via SignalR update
            }
            else
            {
                errorMessage = $"Failed to create job: {response.StatusCode}";
            }
        }
        catch (Exception ex)
        {
            errorMessage = $"Error: {ex.Message}";
        }
    }

    private string GetStatusColor(JobStatus status) => status switch
    {
        JobStatus.Pending => "secondary",
        JobStatus.Running => "primary",
        JobStatus.Completed => "success",
        JobStatus.Failed => "danger",
        _ => "secondary"
    };

    private string GetDuration(AnalysisJob job)
    {
        if (job.CompletedAt.HasValue)
        {
            var duration = job.CompletedAt.Value - job.CreatedAt;
            return $"{duration.TotalSeconds:F1}s";
        }
        else if (job.StartedAt.HasValue)
        {
            var duration = DateTime.UtcNow - job.StartedAt.Value;
            return $"{duration.TotalSeconds:F1}s (running)";
        }
        return "-";
    }

    public async ValueTask DisposeAsync()
    {
        if (hubConnection is not null)
        {
            await hubConnection.DisposeAsync();
        }
    }
}
```

**File**: `src/Dashboard/Program.cs`

```csharp
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CodeReviewAnalyzer.Dashboard;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient to point to API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:5001")
});

await builder.Build().RunAsync();
```

---

### Step 9: Create Unit Tests

**File**: `tests/Unit/Services/InMemoryJobQueueServiceTests.cs`

```csharp
using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Services;

public class InMemoryJobQueueServiceTests
{
    private readonly Mock<ILogger<InMemoryJobQueueService>> _loggerMock;
    private readonly InMemoryJobQueueService _sut;

    public InMemoryJobQueueServiceTests()
    {
        _loggerMock = new Mock<ILogger<InMemoryJobQueueService>>();
        _sut = new InMemoryJobQueueService(_loggerMock.Object);
    }

    [Fact]
    public void EnqueueJob_ShouldCreateJobWithUniqueId()
    {
        // Arrange
        var repoUrl = "https://github.com/test/repo";

        // Act
        var jobId = _sut.EnqueueJob(repoUrl);

        // Assert
        jobId.Should().NotBeNullOrEmpty();
        var job = _sut.GetJob(jobId);
        job.Should().NotBeNull();
        job!.RepositoryUrl.Should().Be(repoUrl);
        job.Status.Should().Be(JobStatus.Pending);
    }

    [Fact]
    public void GetJob_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var job = _sut.GetJob("non-existent-id");

        // Assert
        job.Should().BeNull();
    }

    [Fact]
    public void GetAllJobs_ShouldReturnJobsInDescendingOrder()
    {
        // Arrange
        var jobId1 = _sut.EnqueueJob("repo1");
        Thread.Sleep(10); // Ensure different timestamps
        var jobId2 = _sut.EnqueueJob("repo2");

        // Act
        var jobs = _sut.GetAllJobs().ToList();

        // Assert
        jobs.Should().HaveCount(2);
        jobs[0].Id.Should().Be(jobId2); // Most recent first
        jobs[1].Id.Should().Be(jobId1);
    }

    [Fact]
    public void UpdateJobStatus_WithValidId_ShouldUpdateStatus()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        var result = _sut.UpdateJobStatus(jobId, JobStatus.Running, 50);

        // Assert
        result.Should().BeTrue();
        var job = _sut.GetJob(jobId);
        job!.Status.Should().Be(JobStatus.Running);
        job.ProgressPercentage.Should().Be(50);
        job.StartedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateJobStatus_ToCompleted_ShouldSetCompletedAt()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        _sut.UpdateJobStatus(jobId, JobStatus.Completed, 100);

        // Assert
        var job = _sut.GetJob(jobId);
        job!.CompletedAt.Should().NotBeNull();
        job.ProgressPercentage.Should().Be(100);
    }

    [Fact]
    public void UpdateJobStatus_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = _sut.UpdateJobStatus("invalid-id", JobStatus.Running);

        // Assert
        result.Should().BeFalse();
    }
}
```

**File**: `tests/Unit/Controllers/JobsControllerTests.cs`

```csharp
using CodeReviewAnalyzer.Api.Controllers;
using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Controllers;

public class JobsControllerTests
{
    private readonly Mock<IJobQueueService> _jobQueueMock;
    private readonly Mock<IJobProgressNotifier> _notifierMock;
    private readonly Mock<ILogger<JobsController>> _loggerMock;
    private readonly JobsController _sut;

    public JobsControllerTests()
    {
        _jobQueueMock = new Mock<IJobQueueService>();
        _notifierMock = new Mock<IJobProgressNotifier>();
        _loggerMock = new Mock<ILogger<JobsController>>();
        _sut = new JobsController(_jobQueueMock.Object, _notifierMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateJob_WithValidRequest_ShouldReturnCreatedResult()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "https://github.com/test/repo" };
        var jobId = Guid.NewGuid().ToString();
        var job = new AnalysisJob { Id = jobId, RepositoryUrl = request.RepositoryUrl };

        _jobQueueMock.Setup(x => x.EnqueueJob(request.RepositoryUrl)).Returns(jobId);
        _jobQueueMock.Setup(x => x.GetJob(jobId)).Returns(job);

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.Value.Should().BeOfType<CreateJobResponse>();

        var response = createdResult.Value as CreateJobResponse;
        response!.JobId.Should().Be(jobId);
    }

    [Fact]
    public async Task CreateJob_WithEmptyUrl_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "" };

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void GetJob_WithValidId_ShouldReturnJob()
    {
        // Arrange
        var jobId = Guid.NewGuid().ToString();
        var job = new AnalysisJob { Id = jobId };
        _jobQueueMock.Setup(x => x.GetJob(jobId)).Returns(job);

        // Act
        var result = _sut.GetJob(jobId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().Be(job);
    }

    [Fact]
    public void GetJob_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        _jobQueueMock.Setup(x => x.GetJob(It.IsAny<string>())).Returns((AnalysisJob?)null);

        // Act
        var result = _sut.GetJob("invalid-id");

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void GetAllJobs_ShouldReturnAllJobs()
    {
        // Arrange
        var jobs = new List<AnalysisJob>
        {
            new AnalysisJob { Id = "1" },
            new AnalysisJob { Id = "2" }
        };
        _jobQueueMock.Setup(x => x.GetAllJobs()).Returns(jobs);

        // Act
        var result = _sut.GetAllJobs();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var returnedJobs = okResult!.Value as IEnumerable<AnalysisJob>;
        returnedJobs.Should().HaveCount(2);
    }
}
```

---

## (Continued in next message due to length...)
