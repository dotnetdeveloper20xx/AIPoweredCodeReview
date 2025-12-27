using CodeReviewAnalyzer.Analysis.Models;

namespace CodeReviewAnalyzer.Analysis.Engine;

public interface ICodeAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(string code, string filePath = "source.cs");
}
