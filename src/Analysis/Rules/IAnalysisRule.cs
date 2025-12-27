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
