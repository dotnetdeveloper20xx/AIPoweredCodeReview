# Welcome to the Code Review Analyzer Team! 🎉

**Your Complete Guide to Becoming a Senior Developer**

**Target Audience**: Junior Developers fresh from university
**Estimated Learning Time**: 3-4 weeks (full-time)
**Outcome**: Deep understanding of modern .NET architecture, cloud development, and AI integration

---

## Table of Contents

1. [Welcome to the Team!](#welcome-to-the-team)
2. [What We're Building](#what-were-building)
3. [Your Learning Journey](#your-learning-journey)
4. [Development Environment Setup](#development-environment-setup)
5. [Technology Stack Deep Dive](#technology-stack-deep-dive)
6. [Architecture Fundamentals](#architecture-fundamentals)
7. [Hands-On Learning Modules](#hands-on-learning-modules)
8. [Best Practices & Patterns](#best-practices--patterns)
9. [Advanced Topics](#advanced-topics)
10. [Career Growth Path](#career-growth-path)
11. [Resources & Further Learning](#resources--further-learning)

---

## Welcome to the Team!

### Your Mission

Welcome! You're about to embark on an exciting journey to become a **senior-level .NET developer** specializing in:
- **Cloud-native applications** (Azure)
- **Microservices architecture**
- **AI integration** (OpenAI, Semantic Kernel)
- **Distributed systems** (Durable Functions)
- **Modern web development** (Blazor, ASP.NET Core)

### What Makes a Senior Developer?

A senior developer isn't just someone who writes code. They:

✅ **Understand the "Why"** - Not just "how to do it" but "why we do it this way"
✅ **Think Architecturally** - See the big picture, design systems, not just features
✅ **Write Maintainable Code** - Code that others can understand and modify
✅ **Solve Problems Independently** - Debug issues, research solutions, make decisions
✅ **Communicate Effectively** - Explain technical concepts clearly
✅ **Mentor Others** - Help teammates grow (yes, even as you're learning!)
✅ **Stay Current** - Learn new technologies and patterns continuously

**This guide will help you develop all these skills!**

### How to Use This Guide

📚 **Read sequentially** - Each section builds on previous knowledge
💻 **Do the exercises** - Hands-on practice is essential
❓ **Ask questions** - If something is unclear, ask your team!
📝 **Take notes** - Write down key concepts in your own words
🔄 **Review regularly** - Revisit sections as you gain experience
🎯 **Set goals** - Complete one module per week

**Remember**: Everyone was a junior once. It's okay to not understand everything immediately!

---

## What We're Building

### The Problem We're Solving

**Imagine this scenario**:

A software team writes thousands of lines of C# code every week. Code reviews take hours because:
- Senior developers are busy
- Manual reviews miss subtle bugs
- Code quality inconsistencies
- No automated standards enforcement

**Our Solution**: An **AI-Powered Code Review Analyzer** that:

1. **Automatically analyzes** C# code for quality issues
2. **Uses AI (GPT-4)** to explain violations in plain English
3. **Stores results** in a database for tracking trends
4. **Provides a dashboard** for visualizing code quality
5. **Runs as a cloud service** that scales automatically

### Real-World Impact

This tool helps companies:
- ✅ Catch bugs before production
- ✅ Enforce coding standards automatically
- ✅ Train junior developers (AI explanations teach best practices)
- ✅ Save senior developer time
- ✅ Improve overall code quality

### System Overview (High-Level)

```
┌─────────────────────────────────────────────────────────────┐
│                     User Interaction                         │
│                                                               │
│  1. User uploads code or provides Git repository URL        │
│  2. System analyzes code using Roslyn (C# compiler)         │
│  3. AI generates explanations for violations                 │
│  4. Results stored in SQL database                           │
│  5. User views results in web dashboard                      │
└─────────────────────────────────────────────────────────────┘

         ┌─────────────────────────────────────────┐
         │         3-Tier Architecture             │
         │                                         │
         │  [Dashboard Layer]  ← User Interface    │
         │         ↕                               │
         │  [API Layer]        ← Business Logic    │
         │         ↕                               │
         │  [Data Layer]       ← Persistence       │
         └─────────────────────────────────────────┘
```

**You'll learn how each piece works!**

---

## Your Learning Journey

### Week 1: Foundations
- ✅ Development environment setup
- ✅ C# and .NET fundamentals review
- ✅ Understanding the codebase structure
- ✅ Running the application locally
- ✅ Making your first code change

### Week 2: Core Technologies
- ✅ ASP.NET Core Web API
- ✅ Entity Framework Core (database)
- ✅ Roslyn (code analysis)
- ✅ Dependency Injection
- ✅ Testing basics

### Week 3: Advanced Concepts
- ✅ Azure Durable Functions
- ✅ AI integration with Semantic Kernel
- ✅ Blazor (web UI framework)
- ✅ Cloud deployment (Azure)
- ✅ Monitoring and logging

### Week 4: Mastery
- ✅ Architecture deep dive
- ✅ Performance optimization
- ✅ Advanced debugging
- ✅ Contributing to the codebase
- ✅ Code review skills

---

## Development Environment Setup

### Required Software (Install in this order)

#### 1. Visual Studio 2022 (or Visual Studio Code)

**What is it?**
An IDE (Integrated Development Environment) - think of it as a super-powered text editor for writing code.

**Why Visual Studio?**
- Built-in debugger (pause code and inspect values)
- IntelliSense (auto-completion for code)
- Integrated Git support
- Azure integration
- NuGet package manager

**Download**: https://visualstudio.microsoft.com/downloads/

**Edition**: Community (free) is perfect

**Workloads to Install**:
- ✅ ASP.NET and web development
- ✅ Azure development
- ✅ .NET desktop development

**Alternative: VS Code**
- Lightweight, fast, cross-platform
- Requires extensions: C#, Azure Functions, Blazor
- Better for non-Windows developers

#### 2. .NET 8.0 SDK

**What is it?**
The toolkit for building .NET applications.

**Download**: https://dotnet.microsoft.com/download/dotnet/8.0

**Verify Installation**:
```bash
dotnet --version
# Should show: 8.0.x
```

**Understanding .NET Versions**:
- **.NET Framework** (old, Windows-only) - legacy
- **.NET Core** (modern, cross-platform) - replaced by .NET 5+
- **.NET 5, 6, 7, 8...** (modern, unified) - **we use .NET 8**

#### 3. SQL Server LocalDB

**What is it?**
A lightweight SQL Server database engine for local development.

**Why not full SQL Server?**
LocalDB is:
- ✅ Zero configuration
- ✅ Lightweight (doesn't run as a service)
- ✅ Perfect for development
- ✅ Comes with Visual Studio

**Verify Installation**:
```bash
sqllocaldb info
# Should show: mssqllocaldb
```

**Start LocalDB** (if not running):
```bash
sqllocaldb start mssqllocaldb
```

#### 4. Git

**What is it?**
Version control system - tracks changes to code over time.

**Why Git?**
- ✅ Collaborate with team (multiple people editing same code)
- ✅ History of all changes (who changed what, when, why)
- ✅ Branches (work on features without breaking main code)
- ✅ Rollback (undo mistakes easily)

**Download**: https://git-scm.com/downloads

**Configure Git** (after install):
```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

#### 5. Azure Storage Emulator (Azurite)

**What is it?**
Simulates Azure Storage (queues, tables, blobs) on your local machine.

**Why needed?**
Durable Functions requires Azure Storage for state management.

**Install via NPM** (requires Node.js):
```bash
npm install -g azurite
```

**Or use Docker**:
```bash
docker run -p 10000:10000 -p 10001:10001 -p 10002:10002 mcr.microsoft.com/azure-storage/azurite
```

#### 6. Azure Functions Core Tools

**What is it?**
Command-line tools for running Azure Functions locally.

**Install via NPM**:
```bash
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

**Verify**:
```bash
func --version
# Should show: 4.x.x
```

### Clone the Repository

```bash
# Navigate to your projects folder
cd C:\Projects  # Windows
cd ~/Projects   # Mac/Linux

# Clone the repository
git clone https://github.com/YOUR_ORG/aipoweredcodereview.git

# Navigate into the project
cd aipoweredcodereview
```

### Verify Setup

Run this checklist:

```bash
# 1. .NET SDK
dotnet --version

# 2. Git
git --version

# 3. SQL LocalDB
sqllocaldb info

# 4. Azure Functions Core Tools
func --version

# 5. Azurite (run this, then Ctrl+C to stop)
azurite --version
```

**All green? Great! You're ready to code!** ✅

---

## Technology Stack Deep Dive

### What is a "Tech Stack"?

A **technology stack** is the collection of tools, frameworks, and languages we use to build our application.

Think of it like building a house:
- **Foundation** = Operating System, .NET Runtime
- **Frame** = ASP.NET Core, Entity Framework
- **Walls** = Our business logic (code we write)
- **Roof** = Blazor UI
- **Plumbing** = Azure Services, databases
- **Electricity** = Durable Functions (orchestration)

### Our Tech Stack (Layer by Layer)

#### 1. **C# Language** (The Foundation)

**What is C#?**
A modern, type-safe, object-oriented programming language created by Microsoft.

**Why C#?**
- ✅ **Type Safety** - Compiler catches errors before runtime
- ✅ **Productivity** - LINQ, async/await, pattern matching
- ✅ **Performance** - Compiled to native code, very fast
- ✅ **Rich Ecosystem** - NuGet has 300,000+ packages
- ✅ **Cross-Platform** - Runs on Windows, Mac, Linux

**Key Features We Use**:
```csharp
// 1. LINQ (Language Integrated Query) - Query collections like SQL
var adults = people.Where(p => p.Age >= 18).OrderBy(p => p.Name);

// 2. Async/Await - Non-blocking operations
var result = await database.GetDataAsync();

// 3. Nullable Reference Types - Prevent null reference bugs
string? optionalName = null;  // OK
string requiredName = null;   // Compiler warning!

// 4. Records - Immutable data classes
public record Person(string Name, int Age);

// 5. Pattern Matching - Elegant conditionals
var message = person switch
{
    { Age: < 18 } => "Minor",
    { Age: >= 65 } => "Senior",
    _ => "Adult"
};
```

**Learn More**:
- C# 11 Features: https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-11
- Tour of C#: https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/

#### 2. **.NET 8** (The Runtime)

**What is .NET?**
The runtime and libraries that execute C# code.

**Think of it as**: The engine that runs your code (like how Chrome runs JavaScript).

**Components**:
- **CLR (Common Language Runtime)** - Executes code, manages memory
- **BCL (Base Class Library)** - Built-in classes (List, String, DateTime, etc.)
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - Database ORM
- **NuGet** - Package manager

**Why .NET 8?**
- ✅ **Latest LTS** (Long-Term Support) - Supported until 2026
- ✅ **Performance** - 30% faster than .NET 6
- ✅ **Native AOT** - Compile to standalone executables
- ✅ **Cloud-Optimized** - Works great with Azure, AWS, Docker

#### 3. **ASP.NET Core** (The Web Framework)

**What is ASP.NET Core?**
A framework for building web APIs, web apps, and real-time services.

**What Problem Does It Solve?**
Building a web server from scratch is complex:
- Routing (which URL maps to which code?)
- Request parsing (reading JSON, forms, headers)
- Response formatting (sending JSON, HTML)
- Authentication (who is the user?)
- Middleware (logging, CORS, compression)

ASP.NET Core handles all this!

**Our Use**:
```csharp
// Simple API endpoint
[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Analyze([FromBody] AnalyzeCodeRequest request)
    {
        // 1. ASP.NET Core automatically deserializes JSON → object
        // 2. Validates the model
        // 3. Calls our code
        // 4. Serializes result → JSON

        var result = await _analyzer.AnalyzeAsync(request.Code);
        return Ok(result);  // Returns 200 OK with JSON
    }
}
```

**Key Concepts**:
- **Controllers** - Classes that handle HTTP requests
- **Middleware** - Pipeline of request/response processing
- **Dependency Injection** - Automatic object creation and lifetime management
- **Model Binding** - Automatic conversion of HTTP data to C# objects
- **Routing** - Maps URLs to controller actions

**Learn More**:
- ASP.NET Core Fundamentals: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/

#### 4. **Entity Framework Core** (The Database ORM)

**What is Entity Framework Core?**
An ORM (Object-Relational Mapper) - translates between C# objects and database tables.

**The Problem It Solves**:

**Without EF Core** (raw SQL):
```csharp
var connection = new SqlConnection(connectionString);
connection.Open();
var command = new SqlCommand("SELECT * FROM Users WHERE Age > @age", connection);
command.Parameters.AddWithValue("@age", 18);
var reader = command.ExecuteReader();
var users = new List<User>();
while (reader.Read())
{
    users.Add(new User
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Age = reader.GetInt32(2)
    });
}
// Error-prone, verbose, SQL injection risks!
```

**With EF Core**:
```csharp
var users = await _context.Users.Where(u => u.Age > 18).ToListAsync();
// Clean, type-safe, no SQL injection!
```

**How It Works**:
1. You define C# classes (entities)
2. EF Core creates database tables
3. You query using LINQ
4. EF Core generates and executes SQL

**Example**:
```csharp
// Define entity (C# class)
public class AnalysisJob
{
    public string Id { get; set; }
    public string RepositoryUrl { get; set; }
    public DateTime CompletedAt { get; set; }
}

// Query database (LINQ)
var recentJobs = await _context.AnalysisJobs
    .Where(j => j.CompletedAt > DateTime.UtcNow.AddDays(-7))
    .OrderByDescending(j => j.CompletedAt)
    .ToListAsync();

// EF Core generates SQL:
// SELECT * FROM AnalysisJobs
// WHERE CompletedAt > '2025-12-20'
// ORDER BY CompletedAt DESC
```

**Key Concepts**:
- **DbContext** - Represents a database session
- **DbSet** - Represents a table
- **Migrations** - Version control for database schema
- **Change Tracking** - Automatically detects modifications
- **Lazy Loading** - Loads related data on demand

**Learn More**:
- EF Core Documentation: https://learn.microsoft.com/en-us/ef/core/

#### 5. **Roslyn (C# Compiler Platform)**

**What is Roslyn?**
The C# and VB.NET compiler exposed as a set of APIs.

**Why is this amazing?**
Normally, compilers are black boxes (code goes in, executable comes out). Roslyn lets you:
- Parse C# code
- Analyze syntax trees
- Inspect semantics (types, symbols)
- Generate code
- Create custom analyzers

**Our Use**:
```csharp
// Parse C# code
var syntaxTree = CSharpSyntaxTree.ParseText(code);

// Analyze for complexity
var root = await syntaxTree.GetRootAsync();
var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

foreach (var method in methods)
{
    var complexity = CalculateCyclomaticComplexity(method);
    if (complexity > 10)
    {
        // High complexity warning!
    }
}
```

**What We Analyze**:
- Cyclomatic complexity (code complexity score)
- Method length (long methods are hard to maintain)
- Async naming conventions (async methods should end with "Async")
- Nullable reference usage (prevent null reference bugs)
- IDisposable patterns (proper resource cleanup)

**Learn More**:
- Roslyn Overview: https://github.com/dotnet/roslyn

#### 6. **Azure Durable Functions** (Orchestration)

**What are Durable Functions?**
An extension of Azure Functions that lets you write **stateful workflows** in serverless environments.

**The Problem They Solve**:

Imagine analyzing a large repository:
1. Clone repository (5 minutes)
2. Find C# files (1 minute)
3. Analyze each file (10 minutes)
4. Generate AI explanations (20 minutes)
5. Store results (1 minute)

**Total: 37 minutes**

**Challenges**:
- ❌ HTTP timeout (usually 30 seconds)
- ❌ Server restarts lose progress
- ❌ No built-in retry logic
- ❌ Hard to parallelize

**Durable Functions Solution**:
```csharp
[Function(nameof(AnalyzeRepoOrchestrator))]
public async Task<AnalysisResult> AnalyzeRepoOrchestrator(
    [OrchestrationTrigger] TaskOrchestrationContext context)
{
    // Step 1: Clone (retriable, restartable)
    var repoPath = await context.CallActivityAsync<string>("CloneRepo", repoUrl);

    // Step 2: Find files
    var files = await context.CallActivityAsync<List<string>>("FindFiles", repoPath);

    // Step 3: Analyze in parallel (fan-out/fan-in)
    var tasks = files.Select(f => context.CallActivityAsync("Analyze", f));
    var results = await Task.WhenAll(tasks);

    // Step 4: Store
    await context.CallActivityAsync("Store", results);

    return new AnalysisResult { /* ... */ };
}
```

**Benefits**:
- ✅ **Survives Restarts** - State persisted in Azure Storage
- ✅ **Long-Running** - Can run for days
- ✅ **Automatic Retries** - Configurable retry policies
- ✅ **Parallelism** - Fan-out/fan-in pattern
- ✅ **Monitoring** - Built-in execution history

**Key Concepts**:
- **Orchestrator** - Coordinates workflow (brain)
- **Activity** - Performs work (hands)
- **Entity** - Stateful object (memory)
- **Durable Task** - Unit of work
- **Replay** - Orchestrators replay from history (must be deterministic!)

**Learn More**:
- Durable Functions Docs: https://learn.microsoft.com/en-us/azure/azure-functions/durable/

#### 7. **Semantic Kernel** (AI Integration)

**What is Semantic Kernel?**
An SDK that integrates AI models (like GPT-4) into .NET applications.

**Think of it as**: A bridge between your code and AI.

**Our Use**:
```csharp
// Create kernel
var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(
        deploymentName: "gpt-4",
        endpoint: "https://your-resource.openai.azure.com/",
        apiKey: "your-key")
    .Build();

// Create prompt
var prompt = $@"
You are a senior C# developer performing code review.

Violation: {violation.Message}
Code: {violation.CodeSnippet}

Explain why this is a problem and how to fix it.
Use simple language suitable for junior developers.
";

// Get AI response
var response = await kernel.InvokePromptAsync(prompt);
var explanation = response.ToString();
```

**Why Semantic Kernel vs. Direct API?**
- ✅ **Abstraction** - Works with OpenAI, Azure OpenAI, local models
- ✅ **Plugins** - Reusable AI capabilities
- ✅ **Memory** - Context management
- ✅ **Planners** - AI creates multi-step plans
- ✅ **Token Management** - Automatic chunking

**Learn More**:
- Semantic Kernel Docs: https://learn.microsoft.com/en-us/semantic-kernel/

#### 8. **Blazor** (Web UI Framework)

**What is Blazor?**
A framework for building interactive web UIs using C# instead of JavaScript.

**Mind-Blowing Fact**: You write C#, it runs in the browser!

**How?**
- **Blazor Server** - C# runs on server, UI updates via SignalR
- **Blazor WebAssembly** - C# compiled to WebAssembly, runs in browser

**Our Dashboard**:
```razor
@page "/dashboard"
@inject AnalysisService AnalysisService

<h1>Code Review Dashboard</h1>

@if (jobs == null)
{
    <p>Loading...</p>
}
else
{
    <table>
        <thead>
            <tr>
                <th>Job ID</th>
                <th>Files</th>
                <th>Violations</th>
                <th>Completed</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var job in jobs)
            {
                <tr>
                    <td>@job.Id</td>
                    <td>@job.FileCount</td>
                    <td>@job.TotalViolations</td>
                    <td>@job.CompletedAt</td>
                </tr>
            }
        </tbody>
    </table>
}

@code {
    private List<AnalysisJob>? jobs;

    protected override async Task OnInitializedAsync()
    {
        jobs = await AnalysisService.GetRecentJobsAsync();
    }
}
```

**Benefits**:
- ✅ **No JavaScript** (mostly) - Use C# skills
- ✅ **Code Sharing** - Share models between API and UI
- ✅ **Type Safety** - Compiler catches UI bugs
- ✅ **Rich Ecosystem** - Use NuGet packages in UI

**Learn More**:
- Blazor Tutorial: https://dotnet.microsoft.com/en-us/learn/aspnet/blazor-tutorial/intro

---

## Architecture Fundamentals

### What is Software Architecture?

**Architecture** is how we organize code to be:
- ✅ **Maintainable** - Easy to modify
- ✅ **Testable** - Easy to verify correctness
- ✅ **Scalable** - Handles increased load
- ✅ **Understandable** - New developers can learn it

**Bad Architecture**:
```
Everything in one giant file
├── Program.cs (10,000 lines)
    ├── Database code
    ├── API endpoints
    ├── Business logic
    ├── UI code
    └── Configuration
```
❌ Hard to test (everything is coupled)
❌ Hard to understand (too much in one place)
❌ Hard to scale (can't separate concerns)

**Good Architecture**:
```
Organized by responsibility
├── API Layer (HTTP handling)
├── Business Layer (logic)
├── Data Layer (database)
├── Domain Layer (models)
└── Infrastructure (cross-cutting concerns)
```
✅ Each layer has a single responsibility
✅ Easy to test (mock dependencies)
✅ Easy to scale (can deploy layers separately)

### Our Architecture: Clean Architecture + Vertical Slices

We use a **hybrid approach**:
- **Clean Architecture** (horizontal layers)
- **Vertical Slices** (feature-based organization)

#### Layered Architecture (Horizontal)

```
┌─────────────────────────────────────────────────────────────┐
│                    Presentation Layer                        │
│  (Blazor Dashboard, API Controllers)                         │
│  - User interaction                                          │
│  - HTTP requests/responses                                   │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                         │
│  (Durable Functions, Use Cases)                              │
│  - Orchestration logic                                       │
│  - Business workflows                                        │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                            │
│  (Analysis Engine, AI Services)                              │
│  - Core business logic                                       │
│  - Domain models                                             │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                   Infrastructure Layer                       │
│  (Entity Framework, Azure Storage)                           │
│  - Database access                                           │
│  - External services                                         │
└─────────────────────────────────────────────────────────────┘
```

**Dependency Rule**: Arrows point inward. Outer layers depend on inner layers, never the reverse!

#### Our Project Structure

```
aipoweredcodereview/
│
├── src/
│   ├── Shared/                    # Domain models (center)
│   │   └── Models/
│   │       ├── AnalysisJob.cs
│   │       ├── CodeViolation.cs
│   │       └── ...
│   │
│   ├── Analysis/                  # Core business logic
│   │   ├── Engine/
│   │   │   └── CodeAnalyzer.cs   # Main analysis engine
│   │   ├── Rules/                 # Analysis rules
│   │   │   ├── ComplexityRule.cs
│   │   │   ├── NamingRule.cs
│   │   │   └── ...
│   │   └── Metrics/
│   │       └── MetricsCalculator.cs
│   │
│   ├── Ai/                        # AI integration
│   │   ├── Services/
│   │   │   └── SemanticKernelAiService.cs
│   │   ├── Prompts/
│   │   │   └── PromptTemplates.cs
│   │   └── Guardrails/
│   │       └── GuardrailValidator.cs
│   │
│   ├── Functions/                 # Orchestration (application layer)
│   │   ├── Orchestrators/
│   │   │   └── AnalyzeRepoOrchestrator.cs
│   │   ├── Activities/
│   │   │   ├── CloneRepoActivity.cs
│   │   │   ├── AnalyzeFileActivity.cs
│   │   │   └── ...
│   │   └── Data/
│   │       ├── AnalysisDbContext.cs
│   │       └── Entities/
│   │
│   ├── Api/                       # REST API (presentation layer)
│   │   ├── Controllers/
│   │   │   ├── AnalysisController.cs
│   │   │   └── JobsController.cs
│   │   └── Program.cs
│   │
│   └── Dashboard/                 # Blazor UI (presentation layer)
│       ├── Pages/
│       │   ├── Index.razor
│       │   └── JobDetails.razor
│       └── Components/
│
├── tests/
│   └── Unit/
│       ├── AnalysisTests/
│       └── AiTests/
│
└── docs/
    ├── architecture/
    └── guides/
```

**Why This Structure?**

✅ **Separation of Concerns** - Each project has one responsibility
✅ **Testability** - Can test layers independently
✅ **Reusability** - Shared project used by all
✅ **Scalability** - Can deploy layers separately
✅ **Maintainability** - Clear where to add new features

### Key Architectural Patterns

#### 1. **Dependency Injection (DI)**

**What is DI?**
A pattern where objects receive their dependencies from an external source rather than creating them.

**Without DI** (tight coupling):
```csharp
public class OrderService
{
    private readonly Database _database = new Database();  // ❌ Hard-coded!

    public void CreateOrder(Order order)
    {
        _database.Save(order);  // Can't test without real database!
    }
}
```

**With DI** (loose coupling):
```csharp
public class OrderService
{
    private readonly IDatabase _database;

    public OrderService(IDatabase database)  // ✅ Injected!
    {
        _database = database;
    }

    public void CreateOrder(Order order)
    {
        _database.Save(order);  // Can inject mock database for testing!
    }
}

// Registration (in Program.cs)
builder.Services.AddScoped<IDatabase, SqlDatabase>();
builder.Services.AddScoped<OrderService>();
```

**Benefits**:
- ✅ **Testable** - Inject mocks
- ✅ **Flexible** - Swap implementations
- ✅ **Maintainable** - Single Responsibility Principle

**DI Lifetimes**:
```csharp
// Singleton - One instance for entire app
services.AddSingleton<ICache, MemoryCache>();

// Scoped - One instance per HTTP request
services.AddScoped<IDatabase, SqlDatabase>();

// Transient - New instance every time
services.AddTransient<IEmailSender, EmailSender>();
```

#### 2. **Repository Pattern**

**What is it?**
Abstracts data access logic behind an interface.

**Example**:
```csharp
// Interface (what we need)
public interface IAnalysisRepository
{
    Task<AnalysisJob?> GetByIdAsync(string id);
    Task<List<AnalysisJob>> GetRecentAsync(int count);
    Task SaveAsync(AnalysisJob job);
}

// Implementation (how we do it)
public class SqlAnalysisRepository : IAnalysisRepository
{
    private readonly AnalysisDbContext _context;

    public SqlAnalysisRepository(AnalysisDbContext context)
    {
        _context = context;
    }

    public async Task<AnalysisJob?> GetByIdAsync(string id)
    {
        return await _context.AnalysisJobs.FindAsync(id);
    }

    // ... other methods
}
```

**Why?**
- ✅ Hides database details from business logic
- ✅ Easy to switch databases (SQL → Cosmos DB)
- ✅ Testable (mock repository)

#### 3. **CQRS (Command Query Responsibility Segregation)**

**Simple Version**: Separate read and write operations.

```csharp
// Commands (write) - modify state
public class CreateJobCommand
{
    public string RepositoryUrl { get; set; }
}

public class CreateJobHandler
{
    public async Task<string> Handle(CreateJobCommand command)
    {
        var job = new AnalysisJob { RepositoryUrl = command.RepositoryUrl };
        await _repository.SaveAsync(job);
        return job.Id;
    }
}

// Queries (read) - return data
public class GetJobQuery
{
    public string JobId { get; set; }
}

public class GetJobHandler
{
    public async Task<AnalysisJob> Handle(GetJobQuery query)
    {
        return await _repository.GetByIdAsync(query.JobId);
    }
}
```

**Why?**
- ✅ Clearer intent (command = action, query = question)
- ✅ Can optimize reads and writes separately
- ✅ Easier testing

#### 4. **Unit of Work Pattern**

**What is it?**
Treats a series of operations as a single transaction.

```csharp
using (var transaction = await _context.Database.BeginTransactionAsync())
{
    try
    {
        // Multiple operations
        await _context.AnalysisJobs.AddAsync(job);
        await _context.FileAnalyses.AddRangeAsync(fileResults);
        await _context.Violations.AddRangeAsync(violations);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();  // All or nothing!
    }
    catch
    {
        await transaction.RollbackAsync();  // Undo everything
        throw;
    }
}
```

**Why?**
- ✅ Data consistency (all succeed or all fail)
- ✅ Performance (single database round-trip)

---

## Hands-On Learning Modules

### Module 1: Running the Application (Week 1, Day 1)

#### Objective
Get the application running on your local machine and understand the basic flow.

#### Steps

**1. Clone and Build**

```bash
# Clone repository
git clone https://github.com/YOUR_ORG/aipoweredcodereview.git
cd aipoweredcodereview

# Restore dependencies
dotnet restore

# Build entire solution
dotnet build

# Expected output: Build succeeded
```

**2. Start Dependencies**

```bash
# Terminal 1: Azurite (Azure Storage Emulator)
azurite --silent --location c:\azurite

# Terminal 2: Verify SQL LocalDB
sqllocaldb start mssqllocaldb
```

**3. Run Database Migrations**

```bash
cd src/Functions
dotnet ef database update

# This creates the database and tables
```

**4. Configure Settings**

Edit `src/Functions/local.settings.json`:
```json
{
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "AzureOpenAI__Endpoint": "SKIP_FOR_NOW",
    "AzureOpenAI__ApiKey": "SKIP_FOR_NOW"
  }
}
```

**5. Start Functions**

```bash
# Terminal 3
cd src/Functions
func start

# You should see:
# Functions:
#   AnalyzeRepositoryOrchestrator: orchestrationTrigger
#   StartAnalysis: [POST] http://localhost:7071/api/analysis/start
#   GetAnalysisStatus: [GET] http://localhost:7071/api/analysis/status/{instanceId}
```

**6. Test the API**

```bash
# Terminal 4: Start an analysis job
curl -X POST http://localhost:7071/api/analysis/start \
  -H "Content-Type: application/json" \
  -d '{
    "repositoryUrl": "https://github.com/dotnet/samples.git",
    "jobId": "test-001",
    "maxFilesToAnalyze": 3
  }'

# Copy the instanceId from the response

# Query status
curl http://localhost:7071/api/analysis/status/{instanceId}
```

**7. Verify Results**

```bash
# Connect to database
sqlcmd -S "(localdb)\mssqllocaldb" -d CodeReviewAnalyzer

# Query results
SELECT * FROM AnalysisJobs;
GO
```

#### Exercise: Understand the Flow

**Task**: Trace a single request through the system.

1. **Set breakpoints** in Visual Studio:
   - `StartAnalysisFunction.cs` line where orchestrator starts
   - `AnalyzeRepositoryOrchestrator.cs` first line
   - `AnalyzeFileActivity.cs` first line

2. **Run in Debug Mode**:
   - Press F5 in Visual Studio
   - Send a request via curl
   - Step through code (F10 = step over, F11 = step into)

3. **Observe**:
   - Watch Variables window (what are the values?)
   - Call Stack window (how did we get here?)
   - Output window (what's being logged?)

**Questions to Answer**:
- ❓ What happens first when a request arrives?
- ❓ How does the orchestrator call activities?
- ❓ Where is the repository cloned to?
- ❓ What data is saved to the database?

**Write down your observations!**

---

### Module 2: Understanding Roslyn Analysis (Week 1, Day 2-3)

#### Objective
Learn how we analyze C# code using the Roslyn compiler.

#### Theory: How Roslyn Works

**Step 1: Parse Code → Syntax Tree**

```csharp
var code = @"
public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}";

var syntaxTree = CSharpSyntaxTree.ParseText(code);
```

**Syntax Tree** (simplified):
```
CompilationUnit
└── ClassDeclaration ("Calculator")
    └── MethodDeclaration ("Add")
        ├── ParameterList
        │   ├── Parameter ("a", type: int)
        │   └── Parameter ("b", type: int)
        └── Block
            └── ReturnStatement
                └── BinaryExpression (a + b)
```

**Step 2: Create Compilation → Semantic Model**

```csharp
var compilation = CSharpCompilation.Create("MyCompilation")
    .AddReferences(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
    .AddSyntaxTrees(syntaxTree);

var semanticModel = compilation.GetSemanticModel(syntaxTree);
```

**Semantic Model** gives us:
- Type information (what is the type of `a + b`?)
- Symbol information (where is `Add` defined?)
- Flow analysis (is this variable used?)

#### Hands-On: Write Your First Analyzer

**Exercise 1: Find Long Methods**

Create `exercises/LongMethodAnalyzer.cs`:

```csharp
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public class LongMethodAnalyzer
{
    public List<string> FindLongMethods(string code, int threshold = 20)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var root = syntaxTree.GetRoot();

        var longMethods = new List<string>();

        // Find all method declarations
        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            // Count lines (naive approach)
            var lineCount = method.Body?.Statements.Count ?? 0;

            if (lineCount > threshold)
            {
                longMethods.Add($"{method.Identifier.Text} has {lineCount} statements");
            }
        }

        return longMethods;
    }
}
```

**Test it**:

```csharp
var analyzer = new LongMethodAnalyzer();
var code = @"
public class Example
{
    public void LongMethod()
    {
        var x = 1;
        var y = 2;
        // ... 20 more lines
        Console.WriteLine(x + y);
    }

    public void ShortMethod()
    {
        Console.WriteLine(""Hello"");
    }
}";

var results = analyzer.FindLongMethods(code, threshold: 5);
// Results: ["LongMethod has 22 statements"]
```

**Exercise 2: Calculate Cyclomatic Complexity**

**What is Cyclomatic Complexity?**
A metric that counts decision points in code. Higher = more complex.

**Formula**: Complexity = (# of decision points) + 1

**Decision points**:
- `if` statement
- `while` loop
- `for` loop
- `switch` case
- `&&` or `||` operators
- `catch` blocks

**Example**:

```csharp
public void SimpleMethod()  // Complexity = 1 (no decisions)
{
    Console.WriteLine("Hello");
}

public void ComplexMethod(int x)  // Complexity = ?
{
    if (x > 0)          // +1
    {
        if (x < 10)     // +1
        {
            Console.WriteLine("Small positive");
        }
    }
    else if (x < 0)     // +1
    {
        Console.WriteLine("Negative");
    }

    for (int i = 0; i < x; i++)  // +1
    {
        Console.WriteLine(i);
    }
}
// Complexity = 4 + 1 = 5
```

**Your Task**: Implement `CalculateComplexity(MethodDeclarationSyntax method)` method.

**Hint**:
```csharp
public int CalculateComplexity(MethodDeclarationSyntax method)
{
    int complexity = 1;  // Base complexity

    // Find all if statements
    var ifStatements = method.DescendantNodes().OfType<IfStatementSyntax>();
    complexity += ifStatements.Count();

    // TODO: Add loops, switch statements, etc.

    return complexity;
}
```

**Exercise 3: Detect Async Naming Violations**

**Rule**: Async methods should end with "Async"

```csharp
// ❌ Bad (async but no "Async" suffix)
public async Task<int> GetData()
{
    return await database.QueryAsync();
}

// ✅ Good
public async Task<int> GetDataAsync()
{
    return await database.QueryAsync();
}
```

**Your Task**: Write a method that finds these violations.

```csharp
public List<string> FindAsyncNamingViolations(string code)
{
    var violations = new List<string>();
    var syntaxTree = CSharpSyntaxTree.ParseText(code);
    var root = syntaxTree.GetRoot();

    var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

    foreach (var method in methods)
    {
        // Check if method has 'async' modifier
        bool isAsync = method.Modifiers.Any(m => m.IsKind(SyntaxKind.AsyncKeyword));

        // Check if name ends with "Async"
        bool endsWithAsync = method.Identifier.Text.EndsWith("Async");

        if (isAsync && !endsWithAsync)
        {
            violations.Add($"Method '{method.Identifier.Text}' is async but doesn't end with 'Async'");
        }
    }

    return violations;
}
```

#### Connecting to Our Codebase

Now look at `src/Analysis/Rules/AsyncNamingRule.cs` - this is the production version!

**Compare**:
- What did you do the same?
- What's different?
- What additional features does the production code have?

---

### Module 3: Database with Entity Framework Core (Week 1, Day 4-5)

#### Objective
Master database operations with EF Core.

#### Theory: EF Core Concepts

**1. DbContext**

Think of `DbContext` as your connection to the database.

```csharp
public class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options)
        : base(options)
    {
    }

    // Each DbSet<T> represents a table
    public DbSet<AnalysisJob> AnalysisJobs { get; set; }
    public DbSet<FileAnalysis> FileAnalyses { get; set; }
    public DbSet<Violation> Violations { get; set; }
}
```

**2. Entities**

C# classes that map to database tables.

```csharp
[Table("AnalysisJobs")]
public class AnalysisJob
{
    [Key]  // Primary key
    public string Id { get; set; }

    [Required]  // NOT NULL column
    public string RepositoryUrl { get; set; }

    public DateTime CompletedAt { get; set; }

    // Navigation property (one-to-many relationship)
    public virtual ICollection<FileAnalysis> Files { get; set; }
}
```

**3. Migrations**

Version control for your database schema.

```bash
# Create migration
dotnet ef migrations add AddNewColumn

# This creates a migration file with Up() and Down() methods
# Up() = apply change
# Down() = revert change

# Apply migration to database
dotnet ef database update
```

#### Hands-On: CRUD Operations

**Exercise 1: Create (INSERT)**

```csharp
using var context = new AnalysisDbContext(options);

var job = new AnalysisJob
{
    Id = Guid.NewGuid().ToString(),
    RepositoryUrl = "https://github.com/example/repo.git",
    CompletedAt = DateTime.UtcNow
};

context.AnalysisJobs.Add(job);
await context.SaveChangesAsync();  // Executes INSERT

Console.WriteLine($"Created job: {job.Id}");
```

**Exercise 2: Read (SELECT)**

```csharp
// Get by ID
var job = await context.AnalysisJobs.FindAsync("job-123");

// Query with LINQ
var recentJobs = await context.AnalysisJobs
    .Where(j => j.CompletedAt > DateTime.UtcNow.AddDays(-7))
    .OrderByDescending(j => j.CompletedAt)
    .Take(10)
    .ToListAsync();

// Include related data (JOIN)
var jobWithFiles = await context.AnalysisJobs
    .Include(j => j.Files)  // Loads FileAnalyses too
    .FirstOrDefaultAsync(j => j.Id == "job-123");
```

**Exercise 3: Update (UPDATE)**

```csharp
var job = await context.AnalysisJobs.FindAsync("job-123");
if (job != null)
{
    job.Status = "Completed";
    job.CompletedAt = DateTime.UtcNow;

    await context.SaveChangesAsync();  // Executes UPDATE
}
```

**Exercise 4: Delete (DELETE)**

```csharp
var job = await context.AnalysisJobs.FindAsync("job-123");
if (job != null)
{
    context.AnalysisJobs.Remove(job);
    await context.SaveChangesAsync();  // Executes DELETE
}
```

#### Exercise: Build a Simple Repository

**Task**: Create a repository for AnalysisJobs.

```csharp
public interface IAnalysisJobRepository
{
    Task<AnalysisJob?> GetByIdAsync(string id);
    Task<List<AnalysisJob>> GetRecentAsync(int count);
    Task<AnalysisJob> CreateAsync(AnalysisJob job);
    Task UpdateAsync(AnalysisJob job);
    Task DeleteAsync(string id);
}

public class AnalysisJobRepository : IAnalysisJobRepository
{
    private readonly AnalysisDbContext _context;

    public AnalysisJobRepository(AnalysisDbContext context)
    {
        _context = context;
    }

    public async Task<AnalysisJob?> GetByIdAsync(string id)
    {
        return await _context.AnalysisJobs
            .Include(j => j.Files)  // Include related data
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task<List<AnalysisJob>> GetRecentAsync(int count)
    {
        return await _context.AnalysisJobs
            .OrderByDescending(j => j.CompletedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<AnalysisJob> CreateAsync(AnalysisJob job)
    {
        _context.AnalysisJobs.Add(job);
        await _context.SaveChangesAsync();
        return job;
    }

    // TODO: Implement UpdateAsync and DeleteAsync
}
```

**Test your repository**:

```csharp
var repo = new AnalysisJobRepository(context);

// Create
var job = await repo.CreateAsync(new AnalysisJob
{
    Id = Guid.NewGuid().ToString(),
    RepositoryUrl = "https://github.com/test/repo.git"
});

// Read
var retrieved = await repo.GetByIdAsync(job.Id);
Console.WriteLine($"Retrieved: {retrieved?.RepositoryUrl}");

// Get recent
var recent = await repo.GetRecentAsync(5);
Console.WriteLine($"Recent jobs: {recent.Count}");
```

#### Advanced: Transactions

**Scenario**: Save job AND files atomically (all or nothing).

```csharp
using var transaction = await context.Database.BeginTransactionAsync();
try
{
    // Step 1: Save job
    context.AnalysisJobs.Add(job);
    await context.SaveChangesAsync();

    // Step 2: Save files
    foreach (var file in fileAnalyses)
    {
        file.JobId = job.Id;  // Foreign key
        context.FileAnalyses.Add(file);
    }
    await context.SaveChangesAsync();

    // Step 3: Commit (make permanent)
    await transaction.CommitAsync();

    Console.WriteLine("Success!");
}
catch (Exception ex)
{
    // Rollback (undo everything)
    await transaction.RollbackAsync();
    Console.WriteLine($"Failed: {ex.Message}");
    throw;
}
```

---

### Module 4: Durable Functions Deep Dive (Week 2, Day 1-3)

#### Objective
Master orchestration patterns with Durable Functions.

#### Theory: Orchestration Patterns

**Pattern 1: Function Chaining**

Sequential execution of activities.

```csharp
[Function("ChainingExample")]
public async Task<string> Chain([OrchestrationTrigger] TaskOrchestrationContext context)
{
    var x = await context.CallActivityAsync<string>("Activity1", "input");
    var y = await context.CallActivityAsync<string>("Activity2", x);
    var z = await context.CallActivityAsync<string>("Activity3", y);
    return z;
}
```

**When to use**: Steps must happen in order (step 2 depends on step 1).

**Pattern 2: Fan-Out/Fan-In**

Parallel execution, then combine results.

```csharp
[Function("FanOutFanInExample")]
public async Task<int> FanOutFanIn([OrchestrationTrigger] TaskOrchestrationContext context)
{
    var files = new[] { "file1.cs", "file2.cs", "file3.cs" };

    // Fan-out: Start all in parallel
    var tasks = files.Select(f => context.CallActivityAsync<int>("AnalyzeFile", f));

    // Fan-in: Wait for all to complete
    var results = await Task.WhenAll(tasks);

    // Combine results
    return results.Sum();
}
```

**When to use**: Independent tasks that can run concurrently.

**Pattern 3: Async HTTP APIs**

Long-running operation with status polling.

```csharp
// 1. Client starts orchestration
POST /api/start
Response: { "instanceId": "abc123", "statusUrl": "/api/status/abc123" }

// 2. Client polls status
GET /api/status/abc123
Response: { "status": "Running" }

// 3. Eventually completes
GET /api/status/abc123
Response: { "status": "Completed", "result": { ... } }
```

**Pattern 4: Monitor**

Polls an external system until condition met.

```csharp
[Function("MonitorExample")]
public async Task Monitor([OrchestrationTrigger] TaskOrchestrationContext context)
{
    var expiryTime = context.CurrentUtcDateTime.AddHours(6);

    while (context.CurrentUtcDateTime < expiryTime)
    {
        var status = await context.CallActivityAsync<string>("CheckStatus", null);

        if (status == "Completed")
        {
            break;  // Done!
        }

        // Wait 30 seconds before checking again
        await context.CreateTimer(context.CurrentUtcDateTime.AddSeconds(30), CancellationToken.None);
    }
}
```

#### Hands-On: Build a Simple Orchestration

**Exercise 1: Pizza Order Workflow**

Let's model ordering a pizza with Durable Functions!

**Steps**:
1. Validate order (check address, payment)
2. Charge payment
3. Send order to kitchen
4. Wait for pizza to be ready
5. Dispatch driver
6. Notify customer

**Create the orchestrator**:

```csharp
[Function("OrderPizzaOrchestrator")]
public async Task<string> OrderPizza(
    [OrchestrationTrigger] TaskOrchestrationContext context)
{
    var order = context.GetInput<PizzaOrder>();

    // Step 1: Validate
    var isValid = await context.CallActivityAsync<bool>("ValidateOrder", order);
    if (!isValid)
    {
        return "Order validation failed";
    }

    // Step 2: Charge payment
    var charged = await context.CallActivityAsync<bool>("ChargePayment", order.Total);
    if (!charged)
    {
        return "Payment failed";
    }

    // Step 3: Send to kitchen (parallel with dispatch prep)
    var kitchenTask = context.CallActivityAsync("SendToKitchen", order);
    var driverTask = context.CallActivityAsync("FindDriver", order.Address);

    await Task.WhenAll(kitchenTask, driverTask);

    // Step 4: Wait for pizza (simulate 20 minutes)
    await context.CreateTimer(context.CurrentUtcDateTime.AddMinutes(20), CancellationToken.None);

    // Step 5: Dispatch
    await context.CallActivityAsync("DispatchDriver", order.Id);

    // Step 6: Notify customer
    await context.CallActivityAsync("NotifyCustomer", order.CustomerId);

    return $"Order {order.Id} completed!";
}
```

**Create activities**:

```csharp
[Function("ValidateOrder")]
public bool ValidateOrder([ActivityTrigger] PizzaOrder order)
{
    // Check address exists
    if (string.IsNullOrEmpty(order.Address))
        return false;

    // Check payment info
    if (order.Total <= 0)
        return false;

    return true;
}

[Function("ChargePayment")]
public async Task<bool> ChargePayment([ActivityTrigger] decimal amount)
{
    // Simulate payment processing
    await Task.Delay(1000);

    // 90% success rate
    return new Random().Next(100) < 90;
}

// TODO: Implement other activities
```

**Test it**:

```csharp
// Start orchestration
var client = // ... get DurableTaskClient
var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
    "OrderPizzaOrchestrator",
    new PizzaOrder
    {
        Id = Guid.NewGuid().ToString(),
        CustomerId = "customer-123",
        Address = "123 Main St",
        Total = 19.99m
    });

// Check status
var status = await client.GetInstanceAsync(instanceId);
Console.WriteLine($"Status: {status.RuntimeStatus}");
```

#### Exercise 2: Understanding Determinism

**Critical Rule**: Orchestrators must be **deterministic** (same inputs → same outputs).

**Why?**
Orchestrators replay from history on every activity completion!

**❌ NEVER do this in orchestrators**:

```csharp
[Function("BadOrchestrator")]
public async Task BadExample([OrchestrationTrigger] TaskOrchestrationContext context)
{
    // ❌ Non-deterministic!
    var random = new Random().Next(100);
    var timestamp = DateTime.Now;
    var guid = Guid.NewGuid();

    // Every replay gets different values!
}
```

**✅ DO this instead**:

```csharp
[Function("GoodOrchestrator")]
public async Task GoodExample([OrchestrationTrigger] TaskOrchestrationContext context)
{
    // ✅ Deterministic!
    var timestamp = context.CurrentUtcDateTime;  // Same on replay
    var guid = context.NewGuid();                // Same on replay

    // Put random logic in activities (not replayed)
    var random = await context.CallActivityAsync<int>("GetRandom", null);
}
```

**Your Task**: Find the bug in this orchestrator:

```csharp
[Function("BuggyOrchestrator")]
public async Task BuggyExample([OrchestrationTrigger] TaskOrchestrationContext context)
{
    var jobId = context.GetInput<string>();

    // Step 1: Start job
    await context.CallActivityAsync("StartJob", jobId);

    // Step 2: Wait 5 minutes
    await Task.Delay(TimeSpan.FromMinutes(5));  // 🐛 BUG! What's wrong?

    // Step 3: Check status
    var status = await context.CallActivityAsync<string>("CheckJobStatus", jobId);

    return status;
}
```

**Hint**: The bug is related to determinism. How should you wait in an orchestrator?

<details>
<summary>Answer</summary>

**Bug**: `Task.Delay` is non-deterministic! Each replay waits 5 minutes again!

**Fix**: Use `context.CreateTimer`:

```csharp
await context.CreateTimer(context.CurrentUtcDateTime.AddMinutes(5), CancellationToken.None);
```

This uses the orchestration's deterministic clock.
</details>

---

### Module 5: AI Integration with Semantic Kernel (Week 2, Day 4-5)

#### Objective
Learn to integrate GPT-4 into applications safely and effectively.

#### Theory: Prompt Engineering

**What is Prompt Engineering?**
The art of crafting inputs (prompts) to get desired outputs from AI models.

**Basic Structure**:
1. **System Message** - Sets AI's role/behavior
2. **User Message** - Your question/request
3. **Assistant Message** - AI's response

**Example**:

```
System: You are a senior C# developer doing code review.

User: Explain this violation:
Code: public async Task GetData() { ... }
Rule: Async methods should end with "Async"