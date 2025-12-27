# Junior Developer Guide - Part 2: Advanced Topics & Career Growth

**Continuation from Part 1** - Make sure you've completed Part 1 first!

---

## AI Integration Continued

### Prompt Engineering Best Practices

**Example**: Explaining a code violation

```
Assistant: This code violates the async naming convention. Here's why:

❌ Problem:
The method `GetData()` is marked as `async` but doesn't end with "Async".

🎯 Why it matters:
- Convention clarity: Callers should know at a glance that this method is asynchronous
- Consistency: Following .NET conventions makes code more maintainable
- Tooling: Some analyzers and IDE features rely on this naming pattern

✅ How to fix:
Rename the method to `GetDataAsync()`:
```csharp
public async Task<Data> GetDataAsync()
{
    return await database.QueryAsync();
}
```

📚 Learn more: https://learn.microsoft.com/en-us/dotnet/csharp/async
```

### Hands-On: Build an AI Code Explainer

**Exercise**: Create a simple AI service

```csharp
using Microsoft.SemanticKernel;

public class SimpleAiExplainer
{
    private readonly Kernel _kernel;

    public SimpleAiExplainer(string endpoint, string apiKey, string deployment)
    {
        var builder = Kernel.CreateBuilder();
        builder.AddAzureOpenAIChatCompletion(
            deploymentName: deployment,
            endpoint: endpoint,
            apiKey: apiKey);

        _kernel = builder.Build();
    }

    public async Task<string> ExplainCodeAsync(string code, string issue)
    {
        var prompt = $@"
You are a friendly coding mentor helping a junior developer.

Code:
```csharp
{code}
```

Issue: {issue}

Explain the problem in simple terms and show how to fix it.
Use emojis to make it friendly!
";

        var response = await _kernel.InvokePromptAsync(prompt);
        return response.ToString();
    }
}
```

**Test it**:

```csharp
var explainer = new SimpleAiExplainer(endpoint, apiKey, "gpt-4");

var code = @"
public async Task GetUsers()
{
    var users = await db.Users.ToListAsync();
    Console.WriteLine(users.Count);
}
";

var explanation = await explainer.ExplainCodeAsync(
    code,
    "Method is async but doesn't return anything useful");

Console.WriteLine(explanation);
```

### Safety & Guardrails

**Important**: AI can make mistakes! Always validate outputs.

**Our Guardrails**:

1. **Token Limits** - Prevent expensive runaway requests
2. **Content Filtering** - Block inappropriate outputs
3. **Prompt Injection Detection** - Prevent malicious inputs
4. **Rate Limiting** - Control API costs

**Example Guardrail**:

```csharp
public class GuardrailValidator
{
    public bool ValidateRequest(string prompt)
    {
        // Check length
        if (prompt.Length > 10000)
        {
            return false;  // Too long!
        }

        // Check for prompt injection attempts
        var suspiciousPatterns = new[] { "ignore previous", "disregard", "new instructions" };
        if (suspiciousPatterns.Any(p => prompt.Contains(p, StringComparison.OrdinalIgnoreCase)))
        {
            return false;  // Potential injection!
        }

        return true;
    }
}
```

---

## Best Practices & Patterns

### 1. Error Handling

**Bad** ❌:
```csharp
public async Task<User> GetUserAsync(string id)
{
    var user = await _context.Users.FindAsync(id);
    return user;  // Might be null!
}
```

**Good** ✅:
```csharp
public async Task<User> GetUserAsync(string id)
{
    var user = await _context.Users.FindAsync(id);

    if (user == null)
    {
        throw new NotFoundException($"User {id} not found");
    }

    return user;
}
```

**Better** ✅✅:
```csharp
public async Task<Result<User>> GetUserAsync(string id)
{
    try
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return Result<User>.Failure($"User {id} not found");
        }

        return Result<User>.Success(user);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting user {UserId}", id);
        return Result<User>.Failure("Database error");
    }
}
```

### 2. Logging

**Use structured logging**:

```csharp
// Bad ❌
_logger.LogInformation("User " + userId + " logged in at " + DateTime.Now);

// Good ✅
_logger.LogInformation("User {UserId} logged in at {Timestamp}",
    userId, DateTime.UtcNow);
```

**Why?**
- Easier to query logs
- Better performance (no string concatenation)
- Type safety

### 3. Async/Await Best Practices

**Rule 1**: Don't block async code

```csharp
// Bad ❌
var result = GetDataAsync().Result;  // Deadlock risk!

// Good ✅
var result = await GetDataAsync();
```

**Rule 2**: Use ConfigureAwait(false) in libraries

```csharp
// In library code (not UI)
var data = await GetDataAsync().ConfigureAwait(false);
```

**Rule 3**: Avoid async void (except event handlers)

```csharp
// Bad ❌
public async void ProcessData()  // Can't catch exceptions!
{
    await DoWorkAsync();
}

// Good ✅
public async Task ProcessDataAsync()  // Can be awaited and handles exceptions
{
    await DoWorkAsync();
}
```

### 4. Dependency Injection Guidelines

**Do**:
- ✅ Inject interfaces, not concrete classes
- ✅ Use constructor injection
- ✅ Keep constructors simple (just assignments)
- ✅ Register most services as Scoped (one per request)

**Don't**:
- ❌ Don't use Service Locator pattern
- ❌ Don't have circular dependencies
- ❌ Don't inject DbContext as Singleton

### 5. Testing Strategies

**Unit Tests**: Test individual methods in isolation

```csharp
[Fact]
public void CalculateComplexity_SimpleMethod_Returns1()
{
    // Arrange
    var code = "public void DoSomething() { Console.WriteLine(\"Hi\"); }";
    var analyzer = new ComplexityAnalyzer();

    // Act
    var complexity = analyzer.Calculate(code);

    // Assert
    Assert.Equal(1, complexity);
}
```

**Integration Tests**: Test multiple components together

```csharp
[Fact]
public async Task AnalyzeRepo_ValidRepo_StoresResults()
{
    // Arrange
    var orchestrator = new AnalyzeRepoOrchestrator(/* deps */);

    // Act
    var result = await orchestrator.Run(new AnalyzeRepoRequest
    {
        RepositoryUrl = "https://github.com/test/repo.git"
    });

    // Assert
    var stored = await _context.AnalysisJobs.FindAsync(result.JobId);
    Assert.NotNull(stored);
    Assert.True(stored.FileCount > 0);
}
```

---

## Performance Optimization

### 1. Database Query Optimization

**Problem**: N+1 Query

```csharp
// Bad ❌ - Executes 1 + N queries
var jobs = await _context.AnalysisJobs.ToListAsync();
foreach (var job in jobs)
{
    // Each iteration = 1 database query!
    var fileCount = await _context.FileAnalyses
        .Where(f => f.JobId == job.Id)
        .CountAsync();
}
```

**Solution**: Use Include or aggregate

```csharp
// Good ✅ - Single query
var jobs = await _context.AnalysisJobs
    .Include(j => j.Files)  // JOIN in single query
    .ToListAsync();

foreach (var job in jobs)
{
    var fileCount = job.Files.Count;  // In memory, no query!
}
```

### 2. Async Optimization

**Use ValueTask for hot paths**:

```csharp
// Allocates Task even if result is cached
public async Task<int> GetCachedValueAsync()
{
    if (_cache.TryGetValue(key, out var value))
    {
        return value;  // Allocates Task unnecessarily
    }

    return await ComputeValueAsync();
}

// Better - no allocation if cached
public async ValueTask<int> GetCachedValueAsync()
{
    if (_cache.TryGetValue(key, out var value))
    {
        return value;  // No allocation!
    }

    return await ComputeValueAsync();
}
```

### 3. Memory Optimization

**Use Span<T> for high-performance scenarios**:

```csharp
// Bad - allocates substring
public string GetFileExtension(string filePath)
{
    var lastDot = filePath.LastIndexOf('.');
    return filePath.Substring(lastDot);  // Allocation!
}

// Good - no allocation
public ReadOnlySpan<char> GetFileExtension(ReadOnlySpan<char> filePath)
{
    var lastDot = filePath.LastIndexOf('.');
    return filePath.Slice(lastDot);  // No allocation!
}
```

---

## Debugging Like a Pro

### 1. Visual Studio Debugging Tools

**Breakpoints**:
- F9: Set/remove breakpoint
- Ctrl+Shift+F9: Delete all breakpoints
- Conditional breakpoints: Right-click → Conditions

**Stepping**:
- F5: Run
- F10: Step over
- F11: Step into
- Shift+F11: Step out

**Windows**:
- Locals: See all local variables
- Watch: Monitor specific expressions
- Call Stack: How did we get here?
- Immediate: Execute code during debugging

### 2. Common Debugging Scenarios

**Scenario 1: Null Reference Exception**

```csharp
// Where is the null coming from?
var result = user.Profile.Settings.Theme;  // NullReferenceException

// Debug:
var result = user?.Profile?.Settings?.Theme;  // Use ?. to find null

// Or set breakpoints and inspect:
var profile = user.Profile;  // <-- Breakpoint here
var settings = profile.Settings;  // <-- And here
var theme = settings.Theme;  // <-- And here
```

**Scenario 2: Async Deadlock**

```csharp
// Symptoms: Code hangs forever
public void Button_Click(object sender, EventArgs e)
{
    var result = GetDataAsync().Result;  // Deadlock!
    textBox.Text = result;
}

// Fix: Use async all the way
public async void Button_Click(object sender, EventArgs e)
{
    var result = await GetDataAsync();  // No deadlock
    textBox.Text = result;
}
```

**Scenario 3: Memory Leak**

```csharp
// Bad - event handler not unsubscribed
public class ServiceA
{
    public ServiceA(ServiceB serviceB)
    {
        serviceB.DataChanged += OnDataChanged;  // Leak!
    }

    private void OnDataChanged(object sender, EventArgs e) { }
}

// Good - implement IDisposable
public class ServiceA : IDisposable
{
    private readonly ServiceB _serviceB;

    public ServiceA(ServiceB serviceB)
    {
        _serviceB = serviceB;
        _serviceB.DataChanged += OnDataChanged;
    }

    public void Dispose()
    {
        _serviceB.DataChanged -= OnDataChanged;  // Clean up!
    }
}
```

---

## Career Growth Path

### Junior → Mid-Level (Months 0-12)

**Technical Skills**:
- ✅ Master C# fundamentals
- ✅ Understand ASP.NET Core
- ✅ Work with databases (EF Core)
- ✅ Write unit tests
- ✅ Use Git effectively

**Soft Skills**:
- ✅ Ask good questions
- ✅ Read and understand existing code
- ✅ Follow coding standards
- ✅ Communicate progress clearly

**Milestones**:
- Month 3: Complete first feature independently
- Month 6: Fix bugs without help
- Month 9: Review others' code
- Month 12: Mentor newest junior

### Mid-Level → Senior (Months 12-36)

**Technical Skills**:
- ✅ Design system architecture
- ✅ Optimize performance
- ✅ Implement complex features
- ✅ Debug production issues
- ✅ Master cloud platforms (Azure)

**Soft Skills**:
- ✅ Lead technical discussions
- ✅ Estimate work accurately
- ✅ Document architecture decisions
- ✅ Influence technical direction

**Milestones**:
- Month 18: Lead a small project
- Month 24: Propose and implement architecture
- Month 30: Mentor multiple juniors
- Month 36: Recognized as go-to expert

### Learning Resources

**Books** (Must-Read):
1. **Clean Code** by Robert C. Martin
2. **C# in Depth** by Jon Skeet
3. **Designing Data-Intensive Applications** by Martin Kleppmann
4. **Domain-Driven Design** by Eric Evans

**Online Courses**:
- Microsoft Learn (free): https://learn.microsoft.com
- Pluralsight: ASP.NET Core path
- YouTube: Nick Chapsas, IAmTimCorey, dotNET channel

**Practice**:
- LeetCode (algorithms)
- HackerRank (problem-solving)
- GitHub (contribute to open source)
- Personal projects (build something real!)

**Certifications** (Optional but valuable):
- Microsoft Certified: Azure Developer Associate
- Microsoft Certified: Azure Solutions Architect Expert

---

## Your 30-Day Onboarding Plan

### Week 1: Foundation
**Monday-Tuesday**: Setup & Environment
- Install all tools
- Clone repository
- Run application locally
- Understand project structure

**Wednesday-Thursday**: Code Reading
- Read through Shared models
- Understand Analysis engine
- Trace one request end-to-end
- Draw architecture diagram

**Friday**: First Contribution
- Fix a simple bug (ask team for "good first issue")
- Create pull request
- Respond to code review feedback

### Week 2: Deep Dive
**Monday-Tuesday**: Database Layer
- Study Entity Framework models
- Write queries using LINQ
- Create test data
- Build simple repository

**Wednesday-Thursday**: Business Logic
- Study analysis rules
- Understand Roslyn integration
- Write custom analyzer
- Add unit tests

**Friday**: Code Review
- Review teammate's pull request
- Provide constructive feedback
- Learn from their code

### Week 3: Advanced Features
**Monday-Tuesday**: Durable Functions
- Understand orchestrator pattern
- Study existing orchestrations
- Create simple workflow
- Test with local emulator

**Wednesday-Thursday**: AI Integration
- Study Semantic Kernel usage
- Understand prompt engineering
- Create AI service
- Test with sample violations

**Friday**: Integration
- Connect your learnings
- Implement small feature using all layers
- Write tests
- Document your work

### Week 4: Ownership
**Monday-Tuesday**: Choose a Feature
- Pick from backlog
- Design approach
- Get feedback from senior
- Start implementation

**Wednesday-Thursday**: Implementation
- Code the feature
- Write tests
- Handle edge cases
- Update documentation

**Friday**: Delivery & Reflection
- Create pull request
- Demo to team
- Reflect on learning
- Plan next month's goals

---

## Common Pitfalls & How to Avoid Them

### 1. "Works on My Machine"

**Problem**: Code works locally but fails in production

**Causes**:
- Environment-specific configuration
- Database differences
- File path assumptions

**Solution**:
```csharp
// Bad ❌
var path = "C:\\temp\\data.json";  // Windows-specific!

// Good ✅
var path = Path.Combine(Path.GetTempPath(), "data.json");  // Cross-platform
```

### 2. Overengineering

**Problem**: Making code too complex for simple requirements

**Example**:
```csharp
// Bad ❌ - Overengineered for simple need
public interface IValidator<T> { }
public class CompositeValidator<T> : IValidator<T> { }
public class ValidatorFactory { }
// ... 500 lines later ...
var isValid = name.Length > 0;  // This is all we needed!

// Good ✅
public bool IsValidName(string name)
{
    return !string.IsNullOrWhiteSpace(name) && name.Length <= 100;
}
```

**Rule**: Start simple, refactor when needed

### 3. Premature Optimization

**Quote**: "Premature optimization is the root of all evil" - Donald Knuth

**Approach**:
1. Make it work (correctness first)
2. Make it right (clean, maintainable code)
3. Make it fast (only if profiling shows bottleneck)

### 4. Not Reading Error Messages

**Bad Habit**: Immediately ask for help when code fails

**Good Habit**:
1. Read the error message carefully
2. Google the exact error
3. Check stack trace (where did it fail?)
4. Try to fix yourself
5. Ask for help with specific question

**Example Error Message**:
```
System.NullReferenceException: Object reference not set to an instance of an object.
   at CodeAnalyzer.AnalyzeFileActivity.Run(String filePath) in C:\...\AnalyzeFileActivity.cs:line 42
```

**What it tells you**:
- ❓ What: NullReferenceException
- ❓ Where: AnalyzeFileActivity.cs, line 42
- ❓ How to fix: Check what's null on that line

---

## Conclusion: Your Journey Starts Now!

### You've Learned:

✅ **Technologies**: C#, .NET 8, ASP.NET Core, EF Core, Durable Functions, Semantic Kernel, Blazor
✅ **Patterns**: Dependency Injection, Repository, CQRS, Clean Architecture
✅ **Tools**: Visual Studio, Git, Azure, SQL Server
✅ **Practices**: Testing, Debugging, Code Review, Documentation
✅ **Mindset**: Continuous learning, problem-solving, teamwork

### Next Steps:

1. **Review this guide regularly** - Come back to sections as you encounter them
2. **Practice daily** - Write code every day, even 30 minutes
3. **Ask questions** - Your team is here to help!
4. **Share knowledge** - Teach others what you learn (best way to solidify understanding)
5. **Build something** - Apply skills to personal projects
6. **Stay curious** - Technology changes, keep learning

### Remember:

🎯 **Every senior was once a junior**
💪 **Progress > Perfection**
🤝 **Your team wants you to succeed**
📚 **Learning is a lifelong journey**
🚀 **You've got this!**

---

## Appendix: Quick Reference

### Common Commands

```bash
# Git
git clone <url>
git checkout -b feature/my-feature
git add .
git commit -m "descriptive message"
git push origin feature/my-feature

# .NET
dotnet build
dotnet test
dotnet run
dotnet ef migrations add MigrationName
dotnet ef database update

# Azure Functions
func start
func azure functionapp publish <app-name>

# Database
sqlcmd -S "(localdb)\mssqllocaldb" -d CodeReviewAnalyzer
```

### Keyboard Shortcuts (Visual Studio)

| Shortcut | Action |
|----------|--------|
| F5 | Start debugging |
| Ctrl+F5 | Run without debugging |
| F9 | Toggle breakpoint |
| F10 | Step over |
| F11 | Step into |
| Ctrl+K, Ctrl+D | Format document |
| Ctrl+. | Show quick actions |
| F12 | Go to definition |
| Ctrl+Shift+B | Build solution |
| Ctrl+T | Go to file/type |

### Useful Links

- **.NET Docs**: https://learn.microsoft.com/en-us/dotnet/
- **C# Reference**: https://learn.microsoft.com/en-us/dotnet/csharp/
- **ASP.NET Core**: https://learn.microsoft.com/en-us/aspnet/core/
- **EF Core**: https://learn.microsoft.com/en-us/ef/core/
- **Azure Functions**: https://learn.microsoft.com/en-us/azure/azure-functions/
- **Semantic Kernel**: https://learn.microsoft.com/en-us/semantic-kernel/
- **Stack Overflow**: https://stackoverflow.com/questions/tagged/c%23

---

**Welcome to the team! We're excited to see you grow!** 🎉

*Last Updated: 2025-12-27*
*Guide Version: 1.0*
*Maintained by: Senior Development Team*
