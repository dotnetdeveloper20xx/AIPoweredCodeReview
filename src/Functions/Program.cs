using CodeReviewAnalyzer.Ai.Configuration;
using CodeReviewAnalyzer.Ai.Guardrails;
using CodeReviewAnalyzer.Ai.Services;
using CodeReviewAnalyzer.Analysis.Engine;
using CodeReviewAnalyzer.Functions.Data;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Configure Application Insights
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// Configure Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=CodeReviewAnalyzer;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<AnalysisDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configure Azure OpenAI settings
builder.Services.Configure<AzureOpenAIOptions>(
    builder.Configuration.GetSection("AzureOpenAI"));

// Register Code Analyzer
builder.Services.AddSingleton<ICodeAnalyzer, CodeAnalyzer>();

// Register Semantic Kernel for AI services
builder.Services.AddSingleton<Kernel>(sp =>
{
    var config = builder.Configuration.GetSection("AzureOpenAI");
    var endpoint = config["Endpoint"] ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is required");
    var apiKey = config["ApiKey"] ?? throw new InvalidOperationException("AzureOpenAI:ApiKey is required");
    var deploymentName = config["DeploymentName"] ?? "gpt-4";

    var kernelBuilder = Kernel.CreateBuilder();
    kernelBuilder.AddAzureOpenAIChatCompletion(
        deploymentName: deploymentName,
        endpoint: endpoint,
        apiKey: apiKey);

    return kernelBuilder.Build();
});

// Register AI services
builder.Services.AddSingleton<IGuardrailValidator, GuardrailValidator>();
builder.Services.AddSingleton<ITokenUsageTracker, InMemoryTokenUsageTracker>();
builder.Services.AddSingleton<IAiService, SemanticKernelAiService>();

// Add logging
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.SetMinimumLevel(LogLevel.Information);
});

builder.Build().Run();
