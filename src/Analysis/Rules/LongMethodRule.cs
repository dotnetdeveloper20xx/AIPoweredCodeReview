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
