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
            var symbol = semanticModel.GetDeclaredSymbol(classDecl) as INamedTypeSymbol;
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
