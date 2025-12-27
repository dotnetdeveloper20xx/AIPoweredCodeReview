using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Activities;

public class FindCSharpFilesActivity
{
    private readonly ILogger<FindCSharpFilesActivity> _logger;

    public FindCSharpFilesActivity(ILogger<FindCSharpFilesActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(FindCSharpFilesActivity))]
    public Task<List<string>> Run(
        [ActivityTrigger] (string repoPath, int maxFiles) input)
    {
        _logger.LogInformation("Finding C# files in: {Path}", input.repoPath);

        var csFiles = Directory.GetFiles(input.repoPath, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains("\\obj\\") && !f.Contains("\\bin\\")) // Exclude build folders
            .Take(input.maxFiles)
            .ToList();

        _logger.LogInformation("Found {Count} C# files", csFiles.Count);
        return Task.FromResult(csFiles);
    }
}
