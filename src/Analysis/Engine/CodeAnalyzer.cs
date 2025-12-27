using CodeReviewAnalyzer.Analysis.Metrics;
using CodeReviewAnalyzer.Analysis.Models;
using CodeReviewAnalyzer.Analysis.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Analysis.Engine;

public class CodeAnalyzer : ICodeAnalyzer
{
    private readonly List<IAnalysisRule> _rules;
    private readonly MetricsCalculator _metricsCalculator;
    private readonly ILogger<CodeAnalyzer> _logger;

    public CodeAnalyzer(ILogger<CodeAnalyzer> logger)
    {
        _logger = logger;
        _metricsCalculator = new MetricsCalculator();

        // Register built-in rules
        _rules = new List<IAnalysisRule>
        {
            new HighCyclomaticComplexityRule(),
            new LongMethodRule(),
            new AsyncNamingRule(),
            new DisposePatternRule(),
            new NullableReferenceRule()
        };

        _logger.LogInformation("CodeAnalyzer initialized with {RuleCount} rules", _rules.Count);
    }

    public async Task<AnalysisResult> AnalyzeAsync(string code, string filePath = "source.cs")
    {
        var result = new AnalysisResult
        {
            FilePath = filePath,
            Success = false
        };

        try
        {
            _logger.LogInformation("Starting analysis for {FilePath}", filePath);

            // Parse the code
            var syntaxTree = CSharpSyntaxTree.ParseText(code, path: filePath);

            // Check for syntax errors
            var diagnostics = syntaxTree.GetDiagnostics();
            var syntaxErrors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();

            if (syntaxErrors.Any())
            {
                _logger.LogWarning("Syntax errors found in {FilePath}: {ErrorCount}", filePath, syntaxErrors.Count);
                result.ErrorMessage = $"Syntax errors found: {string.Join(", ", syntaxErrors.Select(e => e.GetMessage()))}";
                return result;
            }

            // Create compilation for semantic analysis
            var compilation = CSharpCompilation.Create(
                "AnalysisAssembly",
                syntaxTrees: new[] { syntaxTree },
                references: new[]
                {
                    MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(IDisposable).Assembly.Location)
                });

            var semanticModel = compilation.GetSemanticModel(syntaxTree);

            // Calculate metrics
            _logger.LogDebug("Calculating metrics for {FilePath}", filePath);
            result.Metrics = _metricsCalculator.Calculate(syntaxTree);

            // Run all enabled rules
            var allViolations = new List<RuleViolation>();

            foreach (var rule in _rules.Where(r => r.IsEnabled))
            {
                _logger.LogDebug("Running rule {RuleId}: {RuleName}", rule.RuleId, rule.RuleName);
                var violations = await rule.AnalyzeAsync(syntaxTree, semanticModel);
                allViolations.AddRange(violations);
            }

            result.Violations = allViolations.OrderBy(v => v.LineNumber).ToList();
            result.Success = true;

            _logger.LogInformation("Analysis completed for {FilePath}: {ViolationCount} violations found",
                filePath, result.Violations.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing {FilePath}", filePath);
            result.ErrorMessage = $"Analysis error: {ex.Message}";
        }

        return result;
    }

    public void AddRule(IAnalysisRule rule)
    {
        _rules.Add(rule);
        _logger.LogInformation("Added custom rule: {RuleId} - {RuleName}", rule.RuleId, rule.RuleName);
    }

    public void DisableRule(string ruleId)
    {
        var rule = _rules.FirstOrDefault(r => r.RuleId == ruleId);
        if (rule != null)
        {
            rule.IsEnabled = false;
            _logger.LogInformation("Disabled rule: {RuleId}", ruleId);
        }
    }

    public void EnableRule(string ruleId)
    {
        var rule = _rules.FirstOrDefault(r => r.RuleId == ruleId);
        if (rule != null)
        {
            rule.IsEnabled = true;
            _logger.LogInformation("Enabled rule: {RuleId}", ruleId);
        }
    }
}
