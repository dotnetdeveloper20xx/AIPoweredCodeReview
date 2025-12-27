using CodeReviewAnalyzer.Analysis.Models;
using Microsoft.CodeAnalysis;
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
