using CodeReviewAnalyzer.Analysis.Engine;
using CodeReviewAnalyzer.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Activities;

public class AnalyzeFileActivity
{
    private readonly ILogger<AnalyzeFileActivity> _logger;
    private readonly ICodeAnalyzer _codeAnalyzer;

    public AnalyzeFileActivity(
        ILogger<AnalyzeFileActivity> logger,
        ICodeAnalyzer codeAnalyzer)
    {
        _logger = logger;
        _codeAnalyzer = codeAnalyzer;
    }

    [Function(nameof(AnalyzeFileActivity))]
    public async Task<FileAnalysisResult> Run([ActivityTrigger] string filePath)
    {
        _logger.LogInformation("Analyzing file: {File}", filePath);

        try
        {
            var code = await File.ReadAllTextAsync(filePath);
            var result = await _codeAnalyzer.AnalyzeAsync(code, filePath);

            return new FileAnalysisResult
            {
                FilePath = filePath,
                Violations = result.Violations,
                Metrics = result.Metrics
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing file: {File}", filePath);
            throw;
        }
    }
}
