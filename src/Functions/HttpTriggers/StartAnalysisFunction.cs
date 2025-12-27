using System.Net;
using CodeReviewAnalyzer.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.HttpTriggers;

public class StartAnalysisFunction
{
    private readonly ILogger<StartAnalysisFunction> _logger;

    public StartAnalysisFunction(ILogger<StartAnalysisFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(StartAnalysis))]
    public async Task<HttpResponseData> StartAnalysis(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "analysis/start")]
        HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        _logger.LogInformation("Received request to start analysis");

        try
        {
            var request = await req.ReadFromJsonAsync<AnalyzeRepoRequest>();

            if (request == null || string.IsNullOrWhiteSpace(request.RepositoryUrl))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteAsJsonAsync(new
                {
                    error = "Invalid request. RepositoryUrl is required."
                });
                return badResponse;
            }

            // Generate job ID if not provided
            if (string.IsNullOrWhiteSpace(request.JobId))
            {
                request.JobId = Guid.NewGuid().ToString();
            }

            // Start the orchestration
            var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                nameof(Orchestrators.AnalyzeRepositoryOrchestrator),
                request);

            _logger.LogInformation("Started orchestration with ID = {InstanceId}, JobId = {JobId}",
                instanceId, request.JobId);

            var response = req.CreateResponse(HttpStatusCode.Accepted);
            await response.WriteAsJsonAsync(new
            {
                instanceId = instanceId,
                jobId = request.JobId,
                statusQueryUrl = $"/api/analysis/status/{instanceId}",
                message = "Analysis started successfully"
            });

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting analysis");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(new
            {
                error = "Failed to start analysis",
                details = ex.Message
            });
            return errorResponse;
        }
    }
}
