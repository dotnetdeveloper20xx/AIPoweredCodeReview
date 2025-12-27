using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.Activities;

public class CloneRepositoryActivity
{
    private readonly ILogger<CloneRepositoryActivity> _logger;

    public CloneRepositoryActivity(ILogger<CloneRepositoryActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(CloneRepositoryActivity))]
    public async Task<string> Run([ActivityTrigger] string repositoryUrl)
    {
        _logger.LogInformation("Cloning repository: {Url}", repositoryUrl);

        var tempPath = Path.Combine(Path.GetTempPath(), "code-review-" + Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempPath);

        try
        {
            // Clone repository using git command
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = $"clone --depth 1 {repositoryUrl} {tempPath}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                _logger.LogError("Git clone failed: {Error}", error);
                throw new InvalidOperationException($"Failed to clone repository: {error}");
            }

            _logger.LogInformation("Successfully cloned repository to: {Path}", tempPath);
            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cloning repository");
            if (Directory.Exists(tempPath))
            {
                Directory.Delete(tempPath, recursive: true);
            }
            throw;
        }
    }
}
