namespace CodeReviewAnalyzer.Ai.Prompts;

/// <summary>
/// Prompt templates for AI explanations
/// </summary>
public static class PromptTemplates
{
    /// <summary>
    /// Template for explaining code violations
    /// Version: 1.0
    /// </summary>
    public const string ExplainViolation = @"
You are a senior software engineer conducting a code review. A static analysis rule has detected a potential issue in the code.

**Rule Details:**
- Rule ID: {{$ruleId}}
- Rule Name: {{$ruleName}}
- Description: {{$ruleDescription}}
- Severity: {{$severity}}

**Code Location:**
- File: {{$filePath}}
- Line: {{$lineNumber}}

**Code Snippet:**
```csharp
{{$codeSnippet}}
```

**Context:**
{{$codeContext}}

**Your Task:**
Provide a clear, concise explanation of:
1. Why this is a problem (impact on code quality, performance, maintainability, or correctness)
2. A real-world example of when this could cause issues
3. How to fix it (specific actionable steps)

Keep your response under 200 words. Be technical but accessible. Focus on the 'why' more than the 'what'.
";

    /// <summary>
    /// Template for senior developer review comments
    /// Version: 1.0
    /// </summary>
    public const string SeniorDevReview = @"
You are a senior software engineer with 15+ years of experience reviewing C# code. You've seen thousands of pull requests and mentored dozens of developers.

**Analysis Results:**
- Total Violations: {{$totalViolations}}
- Critical: {{$criticalCount}}
- Warnings: {{$warningCount}}
- File: {{$filePath}}

**Top Issues:**
{{$topIssues}}

**Code Metrics:**
- Cyclomatic Complexity: {{$complexity}}
- Lines of Code: {{$loc}}
- Maintainability Index: {{$maintainabilityIndex}}

**Your Task:**
Write a brief code review comment (150-250 words) as if you were reviewing this in a pull request. Include:

1. **Overall Assessment**: Is this code ready to merge? (Approve, Request Changes, or Needs Discussion)
2. **Priority Feedback**: What are the 1-2 most important issues to address?
3. **Technical Debt**: Any patterns that will cause problems later?
4. **Positive Notes**: What's done well (if anything)?

Tone: Professional, constructive, mentoring. No harsh criticism, but be honest about issues.
";

    /// <summary>
    /// Template for suggesting safe refactoring
    /// Version: 1.0
    /// </summary>
    public const string SuggestRefactoring = @"
You are an expert in C# refactoring and clean code principles. A code violation has been detected that could be improved through refactoring.

**Violation:**
- Rule: {{$ruleName}} ({{$ruleId}})
- Issue: {{$message}}

**Current Code:**
```csharp
{{$currentCode}}
```

**Your Task:**
Suggest a safe, minimal refactoring to address this issue. Provide:

1. **Refactored Code**: Show the improved version (code block only)
2. **Explanation**: Brief explanation of what changed (1-2 sentences)
3. **Safety Note**: Any testing or validation needed after this change

**Requirements:**
- Keep changes minimal (only what's needed to fix the violation)
- Preserve existing behavior
- Follow C# conventions and best practices
- Don't introduce new dependencies or complexity
- If multiple approaches exist, choose the simplest

Output format:
```csharp
// Your refactored code here
```

**Explanation:** ...
**Testing:** ...
";

    /// <summary>
    /// Template for prioritizing technical debt
    /// Version: 1.0
    /// </summary>
    public const string PrioritizeTechDebt = @"
You are a technical lead helping prioritize technical debt items for sprint planning.

**Detected Issues:**
{{$allViolations}}

**Project Context:**
- File Count: {{$fileCount}}
- Total LOC: {{$totalLoc}}
- Average Complexity: {{$avgComplexity}}

**Your Task:**
Analyze all violations and provide a prioritized list of what to fix first. Consider:

1. **Risk**: What could break or cause bugs?
2. **Impact**: How much does it affect code quality?
3. **Effort**: How hard is it to fix?
4. **Contagion**: Will this pattern spread if left unchecked?

**Output Format:**
Return a JSON array of prioritized items:

```json
[
  {
    ""priority"": 1,
    ""ruleId"": ""CRA001"",
    ""reason"": ""High complexity in critical payment logic could cause bugs"",
    ""effort"": ""Medium"",
    ""impact"": ""High""
  },
  ...
]
```

Limit to top 5 items. Be specific about the business/technical impact.
";
}
