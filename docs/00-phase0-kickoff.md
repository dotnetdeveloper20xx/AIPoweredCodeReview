# Phase 0: Kickoff Output

## AI-Powered Code Review & Technical Debt Analyzer

---

## 1. System Summary (Plain English)

This system is an intelligent code review assistant that analyzes pull requests and tracks technical debt over time. When a developer creates a PR in GitHub or Azure DevOps, a webhook triggers our analysis pipeline. The system fetches the code changes, runs Roslyn-based static analysis to detect code quality issues, complexity problems, and potential bugs. It then uses Azure OpenAI (via Semantic Kernel) to explain findings in human-readable language, answering questions like "What would a senior developer say about this code?" Results are stored in Cosmos DB for historical tracking, cached in Redis to avoid redundant AI calls, and streamed live to a Blazor dashboard via SignalR. The dashboard visualizes technical debt trends, identifies code hotspots, and provides AI-generated refactoring suggestions. The orchestration is handled by Azure Durable Functions, which coordinate the multi-step workflow with retries and error handling. This creates a complete feedback loop: developers get instant, intelligent code reviews, while teams gain visibility into code quality trends and technical debt accumulation.

---

## 2. Architecture Diagram

```mermaid
graph TB
    subgraph "External Systems"
        GH[GitHub/Azure DevOps]
        DEV[Developer]
    end

    subgraph "Ingestion Layer"
        WH[Webhook API<br/>ASP.NET Core]
        AUTH[Auth & Validation]
    end

    subgraph "Orchestration Layer"
        DF[Durable Functions<br/>Orchestrator]
        QUEUE[Job Queue]
    end

    subgraph "Processing Layer"
        FETCH[Diff Fetcher]
        ROSLYN[Roslyn Analysis<br/>Engine]
        AI[AI Explanation<br/>Semantic Kernel]
    end

    subgraph "Storage Layer"
        COSMOS[(Cosmos DB<br/>Results & Trends)]
        REDIS[(Redis Cache<br/>Analysis Cache)]
        BLOB[(Blob Storage<br/>Diffs & Patches)]
    end

    subgraph "Presentation Layer"
        HUB[SignalR Hub<br/>Realtime Updates]
        BLAZOR[Blazor Dashboard<br/>UI]
    end

    GH -->|Webhook Event| WH
    WH --> AUTH
    AUTH --> DF
    DF --> QUEUE
    QUEUE --> FETCH
    FETCH --> ROSLYN
    ROSLYN --> AI
    AI --> COSMOS
    AI --> REDIS
    FETCH --> BLOB
    DF --> HUB
    HUB --> BLAZOR
    DEV --> BLAZOR
    BLAZOR --> WH

    REDIS -.->|Cache Hit| AI
    COSMOS -.->|Historical Data| BLAZOR

    style WH fill:#e1f5ff
    style DF fill:#fff4e1
    style ROSLYN fill:#ffe1f5
    style AI fill:#e1ffe1
    style BLAZOR fill:#f5e1ff
```

### Component Interactions

1. **Webhook Event Flow**: GitHub/ADO → Webhook API → Durable Orchestrator → Job Queue
2. **Analysis Flow**: Diff Fetch → Roslyn Analysis → AI Explanation → Storage (Cosmos + Redis)
3. **Realtime Flow**: Orchestrator Progress → SignalR Hub → Blazor Dashboard
4. **Query Flow**: User Request → Blazor → API → Cache/DB → Response

---

## 3. Initial Backlog: Epics → Features → User Stories

### Epic 1: Foundation & Infrastructure
**Goal**: Establish the core platform with minimal working vertical slice

#### Feature 1.1: Core API & Job Queue
- **US-001**: As a developer, I want a health check endpoint so I can verify the API is running
  - **AC**: GET /health returns 200 OK with status details
- **US-002**: As a system, I need an in-memory job queue so I can track analysis requests
  - **AC**: Jobs can be queued, retrieved, and marked complete
- **US-003**: As a developer, I want to submit a mock analysis job via API
  - **AC**: POST /api/analysis creates a job and returns job ID

#### Feature 1.2: Blazor Dashboard Foundation
- **US-004**: As a user, I want to see a list of analysis jobs so I can track progress
  - **AC**: Dashboard displays job ID, status, timestamp
- **US-005**: As a user, I want live updates via SignalR so I see progress without refreshing
  - **AC**: Job status updates appear in real-time in the UI

#### Feature 1.3: Development Environment
- **US-006**: As a developer, I want a one-script setup so I can run locally quickly
  - **AC**: README includes setup script; new dev can run in <15 minutes

---

### Epic 2: Code Analysis Engine
**Goal**: Implement Roslyn-based static analysis with extensible rule system

#### Feature 2.1: Roslyn Integration
- **US-007**: As a system, I need to parse C# code with Roslyn so I can analyze it
  - **AC**: Can load and parse .cs files, extract syntax trees
- **US-008**: As a reviewer, I want complexity metrics (cyclomatic, LOC) calculated
  - **AC**: Analysis returns metrics for each method/class

#### Feature 2.2: Rule Engine
- **US-009**: As a system, I need built-in rules (style, naming, async patterns)
  - **AC**: At least 5 rules implemented and testable
- **US-010**: As a developer, I want to add custom rules without modifying core engine
  - **AC**: Plugin architecture supports external rule assemblies

---

### Epic 3: AI Explanation Layer
**Goal**: Integrate Azure OpenAI for intelligent, human-readable explanations

#### Feature 3.1: Semantic Kernel Setup
- **US-011**: As a system, I need to connect to Azure OpenAI via Semantic Kernel
  - **AC**: Can send prompts and receive responses; token usage tracked
- **US-012**: As a reviewer, I want AI to explain why code is problematic
  - **AC**: Each violation includes AI-generated plain-English explanation

#### Feature 3.2: Prompt Engineering & Versioning
- **US-013**: As a system, I need versioned prompts so I can A/B test improvements
  - **AC**: Prompts stored as templates; version tracked per request
- **US-014**: As a system, I need guardrails to prevent generating malicious code
  - **AC**: Prompt validation blocks secret leakage and unsafe refactors

---

### Epic 4: Webhook & PR Integration
**Goal**: Connect to GitHub/ADO webhooks for automated PR analysis

#### Feature 4.1: GitHub Webhook Handler
- **US-015**: As GitHub, I want to send PR events to the system
  - **AC**: Webhook endpoint validates signature, accepts PR payloads
- **US-016**: As a system, I need to fetch PR diffs from GitHub API
  - **AC**: Can retrieve file changes for a given PR number

#### Feature 4.2: Orchestration with Durable Functions
- **US-017**: As a system, I need to orchestrate analysis steps with retries
  - **AC**: Durable Function coordinates fetch → analyze → store → notify
- **US-018**: As a user, I want to see progress of each orchestration step
  - **AC**: SignalR sends updates for each stage completion

---

### Epic 5: Data Persistence & Caching
**Goal**: Store analysis results and trends; cache to reduce costs

#### Feature 5.1: Cosmos DB Integration
- **US-019**: As a system, I need to store PR analysis results for history
  - **AC**: Results persisted with partition by repo/PR; queryable
- **US-020**: As a user, I want to compare current PR against past PRs
  - **AC**: Dashboard shows trend graphs over time

#### Feature 5.2: Redis Caching
- **US-021**: As a system, I need to cache analysis by commit SHA to avoid re-analysis
  - **AC**: Cache hit rate >70%; TTL configurable
- **US-022**: As a system, I need to cache AI responses to reduce token costs
  - **AC**: Identical prompts return cached responses

---

### Epic 6: Advanced Dashboard & Insights
**Goal**: Build rich visualizations for technical debt and trends

#### Feature 6.1: Trend Visualizations
- **US-023**: As a tech lead, I want to see debt accumulation over time
  - **AC**: Line chart shows total violations per week/month
- **US-024**: As a tech lead, I want to identify code hotspots (most violations)
  - **AC**: Heatmap shows files/methods with highest violation density

#### Feature 6.2: Natural Language Queries
- **US-025**: As a user, I want to ask "What would a senior dev say about this PR?"
  - **AC**: Chat interface returns AI-generated review summary
- **US-026**: As a user, I want AI-suggested refactorings with code patches
  - **AC**: Specific refactor suggestions with before/after code diffs

---

### Epic 7: Security & Observability
**Goal**: Ensure secure operations and full observability

#### Feature 7.1: Security Hardening
- **US-027**: As a system, I need to validate all webhook signatures
  - **AC**: Invalid signatures rejected with 401
- **US-028**: As a system, I need to detect secrets in code during analysis
  - **AC**: Secret scanning blocks analysis and alerts user

#### Feature 7.2: Observability
- **US-029**: As an operator, I want structured logging with correlation IDs
  - **AC**: All requests traceable end-to-end via correlation ID
- **US-030**: As an operator, I want Application Insights dashboards
  - **AC**: Metrics for throughput, latency, error rate, AI token usage

---

## 4. Proposed Sprint Plan (Sprints 1-6)

### Sprint 1: Minimal Viable Platform (Week 1)
**Goal**: Establish working vertical slice with API, in-memory queue, Blazor UI, SignalR

**Deliverables**:
- ASP.NET Core API with health check
- In-memory job queue and job submission endpoint
- Minimal Blazor dashboard showing job list
- SignalR for simulated progress updates
- Unit tests (80%+ coverage)
- Initial docs: architecture, dev setup, ADR #001 (monorepo structure)

**Success Metrics**:
- API health check responds <100ms
- Job submission and retrieval works
- SignalR sends at least one update
- Another dev can run locally in <15 minutes

**User Stories**: US-001, US-002, US-003, US-004, US-005, US-006

---

### Sprint 2: Roslyn Analysis Engine (Week 2)
**Goal**: Integrate Roslyn for basic C# code analysis

**Deliverables**:
- Roslyn-based syntax tree parsing
- 5 built-in rules (complexity, naming, async patterns, null checks, dispose)
- Rule engine with violation reporting
- Integration tests with sample C# files
- Docs: analysis engine architecture, rule authoring guide
- ADR #002 (Roslyn vs external tools)

**Success Metrics**:
- Can analyze a C# file and detect violations
- Rule engine extensible for new rules
- Analysis completes in <5s for 1000 LOC file

**User Stories**: US-007, US-008, US-009

---

### Sprint 3: AI Explanation Layer (Week 3)
**Goal**: Add Azure OpenAI integration with Semantic Kernel

**Deliverables**:
- Semantic Kernel integration
- Prompt templates for violation explanations
- AI-generated summaries for analysis results
- Guardrails (secret detection, safe refactor scope)
- Token usage tracking and cost monitoring
- Docs: AI integration guide, prompt versioning strategy
- ADR #003 (Semantic Kernel vs direct OpenAI SDK)

**Success Metrics**:
- AI explains violations in plain English
- Token usage logged per request
- Guardrails block unsafe prompts

**User Stories**: US-011, US-012, US-013, US-014

---

### Sprint 4: Durable Functions Orchestration (Week 4)
**Goal**: Replace in-memory queue with Durable Functions workflow

**Deliverables**:
- Durable orchestration: fetch → analyze → explain → store
- Retry policies and error handling
- SignalR integration for orchestration progress
- Cosmos DB integration for result storage
- Docs: orchestration flow, retry strategy
- ADR #004 (Durable Functions vs custom queue)

**Success Metrics**:
- Orchestration completes end-to-end successfully
- Retries work on transient failures
- Results persisted to Cosmos

**User Stories**: US-017, US-018, US-019

---

### Sprint 5: GitHub Webhook Integration (Week 5)
**Goal**: Connect to GitHub PR events via webhooks

**Deliverables**:
- Webhook endpoint with signature validation
- GitHub API client for fetching PR diffs
- Trigger analysis on PR open/update events
- Dashboard: PR-specific view with file-level violations
- Docs: webhook setup guide, GitHub App configuration
- ADR #005 (webhook validation strategy)

**Success Metrics**:
- GitHub webhook successfully triggers analysis
- PR diff fetched and analyzed
- Dashboard shows PR-specific results

**User Stories**: US-015, US-016

---

### Sprint 6: Caching & Trends Dashboard (Week 6)
**Goal**: Add Redis caching and trend visualizations

**Deliverables**:
- Redis caching for analysis results and AI responses
- Trend charts: violations over time, hotspot heatmap
- Cache invalidation strategy
- Dashboard: trend view with date range filters
- Docs: caching strategy, cache key design
- ADR #006 (Redis cache structure)

**Success Metrics**:
- Cache hit rate >70%
- Trend charts display historical data
- Dashboard loads in <2s

**User Stories**: US-020, US-021, US-022, US-023, US-024

---

## 5. Local Prerequisites & Development Setup

### Required Software

1. **.NET SDK 8.0+**
   - Download: https://dotnet.microsoft.com/download
   - Verify: `dotnet --version`

2. **Visual Studio 2022** or **VS Code**
   - VS 2022: Workloads: ASP.NET, Azure Development
   - VS Code: Extensions: C# Dev Kit, Azure Functions

3. **Azure Functions Core Tools v4**
   - Install: `npm install -g azure-functions-core-tools@4`
   - Verify: `func --version`

4. **Docker Desktop**
   - For Redis, Cosmos Emulator (alternative to Azure)
   - Download: https://www.docker.com/products/docker-desktop

5. **Node.js 18+ (for Blazor tooling)**
   - Download: https://nodejs.org

6. **Git**
   - For version control

### Azure Service Alternatives for Local Development

1. **Cosmos DB Emulator**
   - Windows: https://aka.ms/cosmosdb-emulator
   - Cross-platform: Docker container
     ```bash
     docker run -p 8081:8081 -p 10251-10254:10251-10254 mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator
     ```

2. **Redis**
   - Docker: `docker run -p 6379:6379 redis:latest`
   - Or: `docker-compose up redis` (we'll provide docker-compose.yml)

3. **Azure Storage Emulator** (Azurite)
   - Docker: `docker run -p 10000:10000 -p 10001:10001 mcr.microsoft.com/azure-storage/azurite`

4. **Azure OpenAI**
   - Requires Azure subscription (no local emulator)
   - Alternative: Use OpenAI API directly for development (requires API key)

### Development Setup Script

We'll create a `scripts/setup-local.sh` (and `.ps1` for Windows) that:
1. Checks for prerequisites
2. Starts Docker containers (Redis, Cosmos, Storage)
3. Initializes user-secrets for API keys
4. Restores NuGet packages
5. Runs initial migrations (if needed)
6. Starts all services

**Target**: New developer runs one command and is productive in <15 minutes.

---

## 6. Success Metrics & Quality Gates

### Project-Level Success Metrics

1. **Code Quality**
   - Test coverage: >80% for business logic, >60% overall
   - Zero critical security vulnerabilities (SonarQube/Snyk)
   - Code review approval required for all PRs

2. **Performance**
   - API health check: <100ms p95
   - Analysis completion: <2 minutes for typical PR (500 LOC changed)
   - Dashboard load time: <2s p95
   - SignalR latency: <500ms

3. **Reliability**
   - Uptime: >99% (when deployed)
   - Webhook processing success rate: >95%
   - Durable Function retry success: >90%

4. **Cost Efficiency**
   - Azure OpenAI token usage: <10K tokens per PR analysis
   - Redis cache hit rate: >70%
   - Cosmos RU consumption: <1000 RU/s average

5. **Developer Experience**
   - Local setup time: <15 minutes
   - New feature development: <1 sprint for medium complexity
   - Documentation completeness: All features documented

### Sprint Quality Gates (Applied to Every Sprint)

Before marking a sprint complete:
- All user stories meet acceptance criteria
- Tests pass (>80% coverage for new code)
- No unresolved critical bugs
- Documentation updated
- Demo completed successfully
- Code reviewed and approved
- Security checklist validated

---

## 7. Technical Risks & Mitigation Strategies

### Risk 1: Azure OpenAI Rate Limits & Costs
**Impact**: High token usage could hit rate limits or incur unexpected costs
**Probability**: Medium
**Mitigation**:
- Aggressive caching (Redis) by commit SHA and diff hash
- Prompt optimization to reduce token count
- Rate limiting on API endpoints
- Cost alerts in Azure
- Fallback to basic analysis if AI unavailable

### Risk 2: Cosmos DB Partition Hotspots
**Impact**: Poor query performance if partition key design is wrong
**Probability**: Medium
**Mitigation**:
- Careful partition key selection (ADR #006: use `{repoId}-{date}` for analysis results)
- Load testing to validate design early
- Monitor partition metrics in Azure Portal

### Risk 3: Durable Function Timeout on Large PRs
**Impact**: Large PRs (>5000 LOC) might exceed function timeout
**Probability**: Low
**Mitigation**:
- Implement batching for large diffs
- Use eternal orchestrations with continue-as-new pattern
- Set realistic timeout thresholds and alert on violations

### Risk 4: Roslyn Analysis Memory Usage
**Impact**: Analyzing large codebases could cause OOM
**Probability**: Low
**Mitigation**:
- Analyze only changed files (PR diff), not entire repo
- Stream processing for large files
- Memory profiling during Sprint 2
- Set max file size limits

### Risk 5: Webhook Signature Validation Bypass
**Impact**: Security vulnerability allowing unauthorized requests
**Probability**: Low
**Mitigation**:
- Validate signatures on Day 1 (Sprint 1)
- Security review before production deployment
- Penetration testing
- Rate limiting and IP whitelisting as defense-in-depth

### Risk 6: SignalR Connection Scaling
**Impact**: Many concurrent users could overwhelm SignalR connections
**Probability**: Low (for MVP)
**Mitigation**:
- Use Azure SignalR Service (managed scaling)
- Connection pooling and backpressure handling
- Load testing with realistic user counts

### Risk 7: Local Development Environment Complexity
**Impact**: Developers struggle to set up and run locally
**Probability**: Medium
**Mitigation**:
- Docker Compose for all dependencies
- One-script setup with validation checks
- Detailed troubleshooting guide in docs
- Pair programming sessions for onboarding

---

## Next Steps

With Phase 0 complete, we're ready to begin **Sprint 1: Minimal Viable Platform**.

Sprint 1 will deliver:
- A working ASP.NET Core API with job submission
- A Blazor dashboard showing jobs
- SignalR for realtime updates
- Full local dev environment
- Initial documentation and tests

**Before we proceed, please confirm:**
- Do you have any questions about the system architecture or approach?
- Are there any technical choices you'd like to discuss?
- Any concerns about the sprint plan or timeline?

Once you approve, I'll provide the detailed Sprint 1 plan with step-by-step implementation instructions.
