using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;

namespace CodeReviewAnalyzer.Analysis.Rules;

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
