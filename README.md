# AI-Powered Code Review & Technical Debt Analyzer

## Sprint 1: Minimal Viable Platform ✅

A developer tool that integrates with PR workflows, performs deep C# inspection, adds AI reasoning, and tracks technical debt over time.

## Quick Start (Local Development)

### Prerequisites
- .NET SDK 10.0+
- Visual Studio 2022 or VS Code

### Setup and Run

**Option 1: Automated Setup (Recommended)**
```bash
# Windows PowerShell
.\scripts\setup-and-run.ps1

# Linux/Mac
./scripts/setup-and-run.sh
```

**Option 2: Manual Setup**
```bash
# 1. Restore dependencies
dotnet restore

# 2. Build the solution
dotnet build

# 3. Run the API (Terminal 1)
cd src/Api
dotnet run

# 4. Run the Dashboard (Terminal 2)
cd src/Dashboard
dotnet run
```

### Access the Application

- **API**: https://localhost:5001
- **API Health Check**: https://localhost:5001/health
- **Swagger UI**: https://localhost:5001/swagger
- **Dashboard**: https://localhost:5002

## Sprint 1 Features

###  Delivered
- ✅ ASP.NET Core Web API with health check endpoint
- ✅ In-memory job queue service (thread-safe)
- ✅ Job submission and retrieval endpoints
- ✅ SignalR Hub for real-time updates
- ✅ Blazor WebAssembly dashboard
- ✅ Live job progress updates (WebSocket)
- ✅ Unit tests with 80%+ coverage (20 tests passing)
- ✅ Structured logging with Serilog
- ✅ CORS configuration for local development

### How to Test

1. **Start both API and Dashboard** (using setup script or manually)
2. **Open Dashboard** at https://localhost:5002
3. **Create a job** by entering a repository URL (e.g., `https://github.com/user/repo`)
4. **Watch real-time progress** as the job moves through: Pending → Running (25% → 50% → 75%) → Completed
5. **Verify SignalR connection** status indicator shows "Connected"

## Project Structure

```
/src
  /Api                 # ASP.NET Core Web API
    /Controllers       # API endpoints
    /Services          # Business logic
    /Hubs              # SignalR hubs
  /Dashboard           # Blazor WebAssembly UI
    /Pages             # Razor components
  /Shared              # DTOs and contracts
    /Models            # Shared models

/tests
  /Unit                # xUnit tests

/docs                  # Documentation
/adr                   # Architecture Decision Records
/scripts               # Setup and utility scripts
```

## API Endpoints

### Health Check
```
GET /health
Response: { "status": "Healthy", "timestamp": "...", "version": "1.0.0-sprint1" }
```

### Create Analysis Job
```
POST /api/analysis/jobs
Body: { "repositoryUrl": "https://github.com/user/repo" }
Response: { "jobId": "...", "status": "Pending", "createdAt": "..." }
```

### Get Job by ID
```
GET /api/analysis/jobs/{id}
Response: { "id": "...", "repositoryUrl": "...", "status": "...", "progressPercentage": 50, ... }
```

### Get All Jobs
```
GET /api/analysis/jobs
Response: [{ ... }, { ... }]
```

### SignalR Hub
```
WebSocket: /hubs/job-progress
Event: JobUpdated -> receives AnalysisJob object
```

## Testing

```bash
# Run all tests
dotnet test

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

**Current Test Coverage**: 20 tests, 100% passing
- 10 tests for InMemoryJobQueueService
- 10 tests for JobsController

## Next Steps (Sprint 2)

- Integrate Roslyn for C# code analysis
- Implement 5 built-in analysis rules
- Create extensible rule engine
- Add integration tests

## Documentation

- [Phase 0 Kickoff](docs/00-phase0-kickoff.md) - System overview and sprint plan
- [Sprint 1 Plan](docs/sprint-1-plan.md) - Detailed implementation plan
- [ADR #001](adr/001-monorepo-structure.md) - Monorepo structure decision

## Tech Stack

- **Backend**: ASP.NET Core 10, SignalR
- **Frontend**: Blazor WebAssembly
- **Logging**: Serilog
- **Testing**: xUnit, FluentAssertions, Moq
- **API Documentation**: Swagger/OpenAPI

---

**Version**: 1.0.0-sprint1
**Status**: ✅ Sprint 1 Complete
**Last Updated**: 2025-12-27
