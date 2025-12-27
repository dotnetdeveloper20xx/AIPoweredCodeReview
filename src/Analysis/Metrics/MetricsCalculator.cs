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
            metrics.AverageCyclomaticComplexity = Math.Round(complexities.Average(), 2);
            metrics.MaxCyclomaticComplexity = complexities.Max();
        }

        // Calculate maintainability index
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
        // Full formula: MI = 171 - 5.2 * ln(V) - 0.23 * CC - 16.2 * ln(LOC)
        // We're using a simplified version without Halstead volume for Sprint 2

        if (linesOfCode == 0) return 100;

        var locFactor = Math.Log(Math.Max(1, linesOfCode));
        var complexityFactor = avgComplexity * 0.23;

        var index = 171 - (16.2 * locFactor) - complexityFactor;
        var normalized = Math.Max(0, Math.Min(100, (index / 171) * 100));

        return Math.Round(normalized, 2);
    }
}
