using CodeReviewAnalyzer.Ai.Configuration;
using CodeReviewAnalyzer.Ai.Guardrails;
using CodeReviewAnalyzer.Ai.Services;
using CodeReviewAnalyzer.Api.Hubs;
using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Analysis.Engine;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

// Add CORS for Blazor
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:5002", "http://localhost:5003")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register application services
builder.Services.AddSingleton<IJobQueueService, InMemoryJobQueueService>();
builder.Services.AddSingleton<IJobProgressNotifier, SignalRJobProgressNotifier>();
builder.Services.AddSingleton<ICodeAnalyzer, CodeAnalyzer>();

// Register AI services
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection(AiOptions.SectionName));
builder.Services.AddSingleton<IGuardrailValidator, GuardrailValidator>();
builder.Services.AddSingleton<ITokenUsageTracker, InMemoryTokenUsageTracker>();
builder.Services.AddSingleton<IAiService, SemanticKernelAiService>();

// Add health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazor");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<JobProgressHub>("/hubs/job-progress");
app.MapHealthChecks("/health");

Log.Information("API starting on {Environment}", app.Environment.EnvironmentName);

app.Run();
