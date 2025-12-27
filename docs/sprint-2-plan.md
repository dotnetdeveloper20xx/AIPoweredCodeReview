# Sprint 2: Roslyn Analysis Engine

## Goal
Integrate Roslyn for deep C# code analysis with an extensible rule framework, enabling automatic detection of code quality issues, complexity metrics, and common anti-patterns.

---

## User Stories & Acceptance Criteria

### US-007: Parse C# Code with Roslyn
**As a system, I need to parse C# code with Roslyn so I can analyze it**

**Acceptance Criteria**:
- Can load and parse .cs files from string content
- Extract syntax trees and semantic models
- Handle syntax errors gracefully
- Return structured analysis results

### US-008: Calculate Complexity Metrics
**As a reviewer, I want complexity metrics (cyclomatic, LOC) calculated**

**Acceptance Criteria**:
- Calculate cyclomatic complexity per method
- Count lines of code (total, code-only, comment lines)
- Calculate maintainability index
- Identify methods above complexity threshold (>10)

### US-009: Implement Built-In Rules
**As a system, I need built-in rules (style, naming, async patterns)**

**Acceptance Criteria**:
- At least 5 rules implemented and testable
- Rules detect violations accurately
- Each violation includes: severity, message, location, rule ID
- Rules can be enabled/disabled

### US-010: Extensible Rule Engine
**As a developer, I want to add custom rules without modifying core engine**

**Acceptance Criteria**:
- Plugin architecture supports external rule assemblies
- Clear interface/base class for custom rules
- Rules discovered via reflection or registration
- Documentation includes "how to write a custom rule"

---

## Task Breakdown

### Backend Tasks
1. Create Analysis project (class library)
2. Install Roslyn NuGet packages
3. Create core analysis engine (`CodeAnalyzer`)
4. Implement syntax tree parsing
5. Implement semantic model extraction
6. Create rule framework interfaces (`IAnalysisRule`)
7. Implement 5 built-in rules:
   - **Rule 001**: High cyclomatic complexity (>10)
   - **Rule 002**: Long methods (>50 LOC)
   - **Rule 003**: Async method naming (must end with "Async")
   - **Rule 004**: Dispose pattern violations
   - **Rule 005**: Null reference warnings
8. Create rule violation model
9. Create metrics calculator
10. Integrate with API (update job processing)

### Testing Tasks
1. Create test fixtures (sample C# code)
2. Write unit tests for syntax parsing
3. Write unit tests for each rule (positive/negative cases)
4. Write unit tests for metrics calculator
5. Write integration tests (end-to-end analysis)
6. Achieve >80% code coverage

### Documentation Tasks
1. Create ADR #002: Roslyn vs External Tools
2. Update sprint tracking document
3. Create rule authoring guide
4. Update API documentation

---

## What / Why / How for Technologies

### Microsoft.CodeAnalysis (Roslyn)
**What**: Compiler-as-a-service platform for C# and VB.NET analysis
**Why**:
- Official Microsoft tooling (maintained, battle-tested)
- Full access to syntax trees and semantic models
- Same analysis capabilities as Visual Studio
- Enables custom analyzers and code fixes
- Industry standard for .NET code analysis

**How**:
- Parse code: `CSharpSyntaxTree.ParseText(code)`
- Compile to get semantic model: `CSharpCompilation.Create()`
- Walk syntax tree: `SyntaxWalker` or LINQ over nodes
- Query symbols: `SemanticModel.GetSymbolInfo()`

**Alternatives Considered**:
- **SonarQube**: Heavier, requires server, less extensible
- **NDepend**: Commercial license, complex setup
- **Custom regex parsing**: Fragile, can't understand semantics
- **Roslyn chosen** for flexibility, accuracy, and free open-source license

### Cyclomatic Complexity
**What**: Measure of code complexity based on decision points
**Why**:
- High complexity (>10) correlates with bugs
- Harder to test and maintain
- Industry-standard metric (McCabe, 1976)

**How**:
```csharp
int complexity = 1; // Start at 1
// +1 for each: if, while, for, foreach, case, catch, ?:, &&, ||
```

### Maintainability Index
**What**: 0-100 score combining complexity, LOC, and Halstead volume
**Why**: Single metric for "how maintainable is this code?"
**How**: `MI = max(0, (171 - 5.2*ln(HV) - 0.23*CC - 16.2*ln(LOC)) * 100/171)`
- HV = Halstead Volume
- CC = Cyclomatic Complexity
- LOC = Lines of Code

---

## Implementation Steps

### Step 1: Create Analysis Project

```bash
# Create Analysis project
dotnet new classlib -n CodeReviewAnalyzer.Analysis -o src/Analysis

# Add to solution
dotnet sln add src/Analysis/CodeReviewAnalyzer.Analysis.csproj

# Add project references
dotnet add src/Analysis/CodeReviewAnalyzer.Analysis.csproj reference src/Shared/CodeReviewAnalyzer.Shared.csproj
dotnet add src/Api/CodeReviewAnalyzer.Api.csproj reference src/Analysis/CodeReviewAnalyzer.Analysis.csproj
dotnet add tests/Unit/CodeReviewAnalyzer.Tests.Unit.csproj reference src/Analysis/CodeReviewAnalyzer.Analysis.csproj
```

---

### Step 2: Install Roslyn Packages

```bash
dotnet add src/Analysis/CodeReviewAnalyzer.Analysis.csproj package Microsoft.CodeAnalysis.CSharp
dotnet add src/Analysis/CodeReviewAnalyzer.Analysis.csproj package Microsoft.CodeAnalysis.CSharp.Workspaces
```

**Why these packages?**
- `Microsoft.CodeAnalysis.CSharp`: Core Roslyn APIs for C# parsing
- `Microsoft.CodeAnalysis.CSharp.Workspaces`: Higher-level APIs for projects/solutions

---

### Step 3: Create Analysis Models

**File**: `src/Analysis/Models/AnalysisResult.cs`

```csharp
namespace CodeReviewAnalyzer.Analysis.Models;

public class AnalysisResult
{
    public string FilePath { get; set; } = string.Empty;
    public List<RuleViolation> Violations { get; set; } = new();
    public CodeMetrics Metrics { get; set; } = new();
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}

public class RuleViolation
{
    public string RuleId { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public int LineNumber { get; set; }
    public int CharPosition { get; set; }
    public string CodeSnippet { get; set; } = string.Empty;
}

public enum Severity
{
    Info,
    Warning,
    Error,
    Critical
}

public class CodeMetrics
{
    public int TotalLines { get; set; }
    public int CodeLines { get; set; }
    public int CommentLines { get; set; }
    public int BlankLines { get; set; }
    public double AverageCyclomaticComplexity { get; set; }
    public int MaxCyclomaticComplexity { get; set; }
    public double MaintainabilityIndex { get; set; }
    public Dictionary<string, int> MethodComplexities { get; set; } = new();
}
```

---

### Step 4: Create Rule Framework

**File**: `src/Analysis/Rules/IAnalysisRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;

namespace CodeReviewAnalyzer.Analysis.Rules;

public interface IAnalysisRule
{
    string RuleId { get; }
    string RuleName { get; }
    string Description { get; }
    Severity DefaultSeverity { get; }
    bool IsEnabled { get; set; }

    Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel);
}

public abstract class AnalysisRuleBase : IAnalysisRule
{
    public abstract string RuleId { get; }
    public abstract string RuleName { get; }
    public abstract string Description { get; }
    public abstract Severity DefaultSeverity { get; }
    public bool IsEnabled { get; set; } = true;

    public abstract Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel);

    protected RuleViolation CreateViolation(string message, Location location, string? codeSnippet = null)
    {
        var lineSpan = location.GetLineSpan();
        return new RuleViolation
        {
            RuleId = RuleId,
            RuleName = RuleName,
            Message = message,
            Severity = DefaultSeverity,
            LineNumber = lineSpan.StartLinePosition.Line + 1,
            CharPosition = lineSpan.StartLinePosition.Character,
            CodeSnippet = codeSnippet ?? string.Empty
        };
    }
}
```

---

### Step 5: Implement Built-In Rules

**Rule 001: High Cyclomatic Complexity**

**File**: `src/Analysis/Rules/HighCyclomaticComplexityRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Rules;

public class HighCyclomaticComplexityRule : AnalysisRuleBase
{
    private const int ComplexityThreshold = 10;

    public override string RuleId => "CRA001";
    public override string RuleName => "High Cyclomatic Complexity";
    public override string Description => $"Method has cyclomatic complexity greater than {ComplexityThreshold}";
    public override Severity DefaultSeverity => Severity.Warning;

    public override Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel)
    {
        var violations = new List<RuleViolation>();
        var root = syntaxTree.GetRoot();

        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            var complexity = CalculateCyclomaticComplexity(method);
            if (complexity > ComplexityThreshold)
            {
                var methodName = method.Identifier.Text;
                var message = $"Method '{methodName}' has cyclomatic complexity of {complexity} (threshold: {ComplexityThreshold})";
                violations.Add(CreateViolation(message, method.Identifier.GetLocation(), method.Identifier.Text));
            }
        }

        return Task.FromResult(violations);
    }

    private int CalculateCyclomaticComplexity(MethodDeclarationSyntax method)
    {
        int complexity = 1; // Base complexity

        var body = method.Body ?? (SyntaxNode?)method.ExpressionBody;
        if (body == null) return complexity;

        var decisionPoints = body.DescendantNodes().Count(node =>
            node is IfStatementSyntax ||
            node is WhileStatementSyntax ||
            node is ForStatementSyntax ||
            node is ForEachStatementSyntax ||
            node is CaseSwitchLabelSyntax ||
            node is CatchClauseSyntax ||
            node is ConditionalExpressionSyntax ||
            (node is BinaryExpressionSyntax binary &&
             (binary.IsKind(SyntaxKind.LogicalAndExpression) ||
              binary.IsKind(SyntaxKind.LogicalOrExpression)))
        );

        return complexity + decisionPoints;
    }
}
```

**Rule 002: Long Methods**

**File**: `src/Analysis/Rules/LongMethodRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Rules;

public class LongMethodRule : AnalysisRuleBase
{
    private const int MaxLines = 50;

    public override string RuleId => "CRA002";
    public override string RuleName => "Long Method";
    public override string Description => $"Method exceeds {MaxLines} lines of code";
    public override Severity DefaultSeverity => Severity.Info;

    public override Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel)
    {
        var violations = new List<RuleViolation>();
        var root = syntaxTree.GetRoot();

        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            var lineSpan = method.GetLocation().GetLineSpan();
            var lineCount = lineSpan.EndLinePosition.Line - lineSpan.StartLinePosition.Line + 1;

            if (lineCount > MaxLines)
            {
                var methodName = method.Identifier.Text;
                var message = $"Method '{methodName}' has {lineCount} lines (threshold: {MaxLines})";
                violations.Add(CreateViolation(message, method.Identifier.GetLocation(), methodName));
            }
        }

        return Task.FromResult(violations);
    }
}
```

**Rule 003: Async Naming Convention**

**File**: `src/Analysis/Rules/AsyncNamingRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Rules;

public class AsyncNamingRule : AnalysisRuleBase
{
    public override string RuleId => "CRA003";
    public override string RuleName => "Async Method Naming";
    public override string Description => "Async methods should end with 'Async' suffix";
    public override Severity DefaultSeverity => Severity.Warning;

    public override Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel)
    {
        var violations = new List<RuleViolation>();
        var root = syntaxTree.GetRoot();

        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        foreach (var method in methods)
        {
            var hasAsyncModifier = method.Modifiers.Any(m => m.IsKind(SyntaxKind.AsyncKeyword));
            var methodName = method.Identifier.Text;

            if (hasAsyncModifier && !methodName.EndsWith("Async"))
            {
                var message = $"Async method '{methodName}' should end with 'Async' suffix";
                violations.Add(CreateViolation(message, method.Identifier.GetLocation(), methodName));
            }
        }

        return Task.FromResult(violations);
    }
}
```

**Rule 004: Dispose Pattern**

**File**: `src/Analysis/Rules/DisposePatternRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Rules;

public class DisposePatternRule : AnalysisRuleBase
{
    public override string RuleId => "CRA004";
    public override string RuleName => "Dispose Pattern Violation";
    public override string Description => "IDisposable types should implement Dispose pattern correctly";
    public override Severity DefaultSeverity => Severity.Error;

    public override Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel)
    {
        var violations = new List<RuleViolation>();
        var root = syntaxTree.GetRoot();

        var classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>();

        foreach (var classDecl in classes)
        {
            var symbol = semanticModel.GetDeclaredSymbol(classDecl);
            if (symbol == null) continue;

            var implementsIDisposable = symbol.AllInterfaces.Any(i => i.Name == "IDisposable");
            if (!implementsIDisposable) continue;

            var hasDisposeMethod = classDecl.Members
                .OfType<MethodDeclarationSyntax>()
                .Any(m => m.Identifier.Text == "Dispose");

            if (!hasDisposeMethod)
            {
                var message = $"Class '{classDecl.Identifier.Text}' implements IDisposable but missing Dispose method";
                violations.Add(CreateViolation(message, classDecl.Identifier.GetLocation(), classDecl.Identifier.Text));
            }
        }

        return Task.FromResult(violations);
    }
}
```

**Rule 005: Nullable Reference Warnings**

**File**: `src/Analysis/Rules/NullableReferenceRule.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Rules;

public class NullableReferenceRule : AnalysisRuleBase
{
    public override string RuleId => "CRA005";
    public override string RuleName => "Nullable Reference Check";
    public override string Description => "Potential null reference dereference detected";
    public override Severity DefaultSeverity => Severity.Warning;

    public override Task<List<RuleViolation>> AnalyzeAsync(SyntaxTree syntaxTree, SemanticModel semanticModel)
    {
        var violations = new List<RuleViolation>();
        var root = syntaxTree.GetRoot();

        var memberAccesses = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>();

        foreach (var access in memberAccesses)
        {
            var symbolInfo = semanticModel.GetSymbolInfo(access.Expression);
            var typeInfo = semanticModel.GetTypeInfo(access.Expression);

            if (typeInfo.Type != null && typeInfo.Nullability.FlowState == NullableFlowState.MaybeNull)
            {
                var message = $"Possible null reference dereference on '{access.Expression}'";
                violations.Add(CreateViolation(message, access.GetLocation()));
            }
        }

        return Task.FromResult(violations);
    }
}
```

---

### Step 6: Create Metrics Calculator

**File**: `src/Analysis/Metrics/MetricsCalculator.cs`

```csharp
using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeReviewAnalyzer.Analysis.Metrics;

public class MetricsCalculator
{
    public CodeMetrics Calculate(SyntaxTree syntaxTree)
    {
        var root = syntaxTree.GetRoot();
        var text = syntaxTree.GetText();

        var metrics = new CodeMetrics();

        // Calculate line counts
        var lines = text.Lines;
        metrics.TotalLines = lines.Count;

        foreach (var line in lines)
        {
            var lineText = line.ToString().Trim();
            if (string.IsNullOrWhiteSpace(lineText))
            {
                metrics.BlankLines++;
            }
            else if (lineText.StartsWith("//") || lineText.StartsWith("/*") || lineText.StartsWith("*"))
            {
                metrics.CommentLines++;
            }
            else
            {
                metrics.CodeLines++;
            }
        }

        // Calculate cyclomatic complexity per method
        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();
        var complexities = new List<int>();

        foreach (var method in methods)
        {
            var complexity = CalculateCyclomaticComplexity(method);
            var methodName = method.Identifier.Text;
            metrics.MethodComplexities[methodName] = complexity;
            complexities.Add(complexity);
        }

        if (complexities.Any())
        {
            metrics.AverageCyclomaticComplexity = complexities.Average();
            metrics.MaxCyclomaticComplexity = complexities.Max();
        }

        // Calculate maintainability index (simplified version)
        metrics.MaintainabilityIndex = CalculateMaintainabilityIndex(
            metrics.CodeLines,
            metrics.AverageCyclomaticComplexity
        );

        return metrics;
    }

    private int CalculateCyclomaticComplexity(MethodDeclarationSyntax method)
    {
        int complexity = 1;

        var body = method.Body ?? (SyntaxNode?)method.ExpressionBody;
        if (body == null) return complexity;

        var decisionPoints = body.DescendantNodes().Count(node =>
            node is IfStatementSyntax ||
            node is WhileStatementSyntax ||
            node is ForStatementSyntax ||
            node is ForEachStatementSyntax ||
            node is CaseSwitchLabelSyntax ||
            node is CatchClauseSyntax ||
            node is ConditionalExpressionSyntax ||
            (node is BinaryExpressionSyntax binary &&
             (binary.IsKind(SyntaxKind.LogicalAndExpression) ||
              binary.IsKind(SyntaxKind.LogicalOrExpression)))
        );

        return complexity + decisionPoints;
    }

    private double CalculateMaintainabilityIndex(int linesOfCode, double avgComplexity)
    {
        // Simplified maintainability index formula
        // Real formula includes Halstead volume, but that's complex to calculate
        // Using approximation: MI = 171 - 5.2 * ln(V) - 0.23 * CC - 16.2 * ln(LOC)
        // We'll use a simplified version for Sprint 2

        if (linesOfCode == 0) return 100;

        var locFactor = Math.Log(Math.Max(1, linesOfCode));
        var complexityFactor = avgComplexity * 0.23;

        var index = 171 - (16.2 * locFactor) - complexityFactor;
        var normalized = Math.Max(0, Math.Min(100, (index / 171) * 100));

        return Math.Round(normalized, 2);
    }
}
```

---

(Continued in next message...)
