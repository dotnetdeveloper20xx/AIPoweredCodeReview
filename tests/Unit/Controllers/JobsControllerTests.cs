using CodeReviewAnalyzer.Api.Controllers;
using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Controllers;

public class JobsControllerTests
{
    private readonly Mock<IJobQueueService> _jobQueueMock;
    private readonly Mock<IJobProgressNotifier> _notifierMock;
    private readonly Mock<ILogger<JobsController>> _loggerMock;
    private readonly JobsController _sut;

    public JobsControllerTests()
    {
        _jobQueueMock = new Mock<IJobQueueService>();
        _notifierMock = new Mock<IJobProgressNotifier>();
        _loggerMock = new Mock<ILogger<JobsController>>();
        _sut = new JobsController(_jobQueueMock.Object, _notifierMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateJob_WithValidRequest_ShouldReturnCreatedResult()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "https://github.com/test/repo" };
        var jobId = Guid.NewGuid().ToString();
        var job = new AnalysisJob { Id = jobId, RepositoryUrl = request.RepositoryUrl };

        _jobQueueMock.Setup(x => x.EnqueueJob(request.RepositoryUrl)).Returns(jobId);
        _jobQueueMock.Setup(x => x.GetJob(jobId)).Returns(job);

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.Value.Should().BeOfType<CreateJobResponse>();

        var response = createdResult.Value as CreateJobResponse;
        response!.JobId.Should().Be(jobId);

        _notifierMock.Verify(x => x.NotifyJobUpdated(It.IsAny<AnalysisJob>()), Times.Once);
    }

    [Fact]
    public async Task CreateJob_WithEmptyUrl_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "" };

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _jobQueueMock.Verify(x => x.EnqueueJob(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateJob_WithNullUrl_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = null! };

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreateJob_WithWhitespaceUrl_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "   " };

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreateJob_WhenJobCreationFails_ShouldReturn500()
    {
        // Arrange
        var request = new CreateJobRequest { RepositoryUrl = "https://github.com/test/repo" };
        _jobQueueMock.Setup(x => x.EnqueueJob(It.IsAny<string>())).Returns("job-id");
        _jobQueueMock.Setup(x => x.GetJob("job-id")).Returns((AnalysisJob?)null);

        // Act
        var result = await _sut.CreateJob(request);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public void GetJob_WithValidId_ShouldReturnJob()
    {
        // Arrange
        var jobId = Guid.NewGuid().ToString();
        var job = new AnalysisJob { Id = jobId, RepositoryUrl = "https://github.com/test/repo" };
        _jobQueueMock.Setup(x => x.GetJob(jobId)).Returns(job);

        // Act
        var result = _sut.GetJob(jobId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().Be(job);
    }

    [Fact]
    public void GetJob_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        _jobQueueMock.Setup(x => x.GetJob(It.IsAny<string>())).Returns((AnalysisJob?)null);

        // Act
        var result = _sut.GetJob("invalid-id");

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void GetAllJobs_ShouldReturnAllJobs()
    {
        // Arrange
        var jobs = new List<AnalysisJob>
        {
            new AnalysisJob { Id = "1", RepositoryUrl = "repo1" },
            new AnalysisJob { Id = "2", RepositoryUrl = "repo2" }
        };
        _jobQueueMock.Setup(x => x.GetAllJobs()).Returns(jobs);

        // Act
        var result = _sut.GetAllJobs();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var returnedJobs = okResult!.Value as IEnumerable<AnalysisJob>;
        returnedJobs.Should().HaveCount(2);
        returnedJobs.Should().BeEquivalentTo(jobs);
    }

    [Fact]
    public void GetAllJobs_WithNoJobs_ShouldReturnEmptyList()
    {
        // Arrange
        _jobQueueMock.Setup(x => x.GetAllJobs()).Returns(Enumerable.Empty<AnalysisJob>());

        // Act
        var result = _sut.GetAllJobs();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var returnedJobs = okResult!.Value as IEnumerable<AnalysisJob>;
        returnedJobs.Should().BeEmpty();
    }
}
