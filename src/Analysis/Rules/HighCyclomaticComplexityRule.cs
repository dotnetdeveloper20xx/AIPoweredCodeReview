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
