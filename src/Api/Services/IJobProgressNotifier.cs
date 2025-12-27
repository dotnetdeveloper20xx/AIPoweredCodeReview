using CodeReviewAnalyzer.Shared.Models;

namespace CodeReviewAnalyzer.Api.Services;

public interface IJobProgressNotifier
{
    Task NotifyJobUpdated(AnalysisJob job);
}
