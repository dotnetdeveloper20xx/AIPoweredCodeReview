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
