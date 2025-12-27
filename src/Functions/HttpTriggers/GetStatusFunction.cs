using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace CodeReviewAnalyzer.Functions.HttpTriggers;

public class GetStatusFunction
{
    private readonly ILogger<GetStatusFunction> _logger;

    public GetStatusFunction(ILogger<GetStatusFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(GetAnalysisStatus))]
    public async Task<HttpResponseData> GetAnalysisStatus(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "analysis/status/{instanceId}")]
        HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        _logger.LogInformation("Querying status for instance: {InstanceId}", instanceId);

        try
        {
            var metadata = await client.GetInstanceAsync(instanceId);

            if (metadata == null)
            {
                var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                await notFoundResponse.WriteAsJsonAsync(new
                {
                    error = $"Instance '{instanceId}' not found"
                });
                return notFoundResponse;
            }

            var isCompleted = metadata.RuntimeStatus.ToString() == "Completed";
            var isFailed = metadata.RuntimeStatus.ToString() == "Failed";

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new
            {
                instanceId = instanceId,
                runtimeStatus = metadata.RuntimeStatus.ToString(),
                output = metadata.SerializedOutput,
                isCompleted = isCompleted,
                isFailed = isFailed
            });

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error querying status for instance: {InstanceId}", instanceId);

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(new
            {
                error = "Failed to query status",
                details = ex.Message
            });
            return errorResponse;
        }
    }

    [Function(nameof(TerminateAnalysis))]
    public async Task<HttpResponseData> TerminateAnalysis(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "analysis/terminate/{instanceId}")]
        HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        _logger.LogInformation("Terminating instance: {InstanceId}", instanceId);

        try
        {
            await client.TerminateInstanceAsync(instanceId, "Terminated by user request");

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new
            {
                message = $"Instance '{instanceId}' has been terminated"
            });

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error terminating instance: {InstanceId}", instanceId);

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(new
            {
                error = "Failed to terminate instance",
                details = ex.Message
            });
            return errorResponse;
        }
    }
}
