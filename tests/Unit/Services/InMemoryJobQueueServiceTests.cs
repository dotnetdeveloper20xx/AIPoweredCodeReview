using CodeReviewAnalyzer.Api.Services;
using CodeReviewAnalyzer.Shared.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Services;

public class InMemoryJobQueueServiceTests
{
    private readonly Mock<ILogger<InMemoryJobQueueService>> _loggerMock;
    private readonly InMemoryJobQueueService _sut;

    public InMemoryJobQueueServiceTests()
    {
        _loggerMock = new Mock<ILogger<InMemoryJobQueueService>>();
        _sut = new InMemoryJobQueueService(_loggerMock.Object);
    }

    [Fact]
    public void EnqueueJob_ShouldCreateJobWithUniqueId()
    {
        // Arrange
        var repoUrl = "https://github.com/test/repo";

        // Act
        var jobId = _sut.EnqueueJob(repoUrl);

        // Assert
        jobId.Should().NotBeNullOrEmpty();
        var job = _sut.GetJob(jobId);
        job.Should().NotBeNull();
        job!.RepositoryUrl.Should().Be(repoUrl);
        job.Status.Should().Be(JobStatus.Pending);
    }

    [Fact]
    public void EnqueueJob_MultipleCalls_ShouldCreateUniqueJobs()
    {
        // Arrange & Act
        var jobId1 = _sut.EnqueueJob("repo1");
        var jobId2 = _sut.EnqueueJob("repo2");

        // Assert
        jobId1.Should().NotBe(jobId2);
    }

    [Fact]
    public void GetJob_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var job = _sut.GetJob("non-existent-id");

        // Assert
        job.Should().BeNull();
    }

    [Fact]
    public void GetAllJobs_WithNoJobs_ShouldReturnEmptyCollection()
    {
        // Act
        var jobs = _sut.GetAllJobs();

        // Assert
        jobs.Should().BeEmpty();
    }

    [Fact]
    public void GetAllJobs_ShouldReturnJobsInDescendingOrder()
    {
        // Arrange
        var jobId1 = _sut.EnqueueJob("repo1");
        Thread.Sleep(10); // Ensure different timestamps
        var jobId2 = _sut.EnqueueJob("repo2");

        // Act
        var jobs = _sut.GetAllJobs().ToList();

        // Assert
        jobs.Should().HaveCount(2);
        jobs[0].Id.Should().Be(jobId2); // Most recent first
        jobs[1].Id.Should().Be(jobId1);
    }

    [Fact]
    public void UpdateJobStatus_WithValidId_ShouldUpdateStatus()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        var result = _sut.UpdateJobStatus(jobId, JobStatus.Running, 50);

        // Assert
        result.Should().BeTrue();
        var job = _sut.GetJob(jobId);
        job!.Status.Should().Be(JobStatus.Running);
        job.ProgressPercentage.Should().Be(50);
        job.StartedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateJobStatus_ToRunning_ShouldSetStartedAt()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        _sut.UpdateJobStatus(jobId, JobStatus.Running, 25);

        // Assert
        var job = _sut.GetJob(jobId);
        job!.StartedAt.Should().NotBeNull();
        job.StartedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void UpdateJobStatus_ToCompleted_ShouldSetCompletedAtAnd100Percent()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        _sut.UpdateJobStatus(jobId, JobStatus.Completed, 50); // Even if we pass 50, it should be 100

        // Assert
        var job = _sut.GetJob(jobId);
        job!.CompletedAt.Should().NotBeNull();
        job.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        job.ProgressPercentage.Should().Be(100);
    }

    [Fact]
    public void UpdateJobStatus_ToFailed_ShouldSetCompletedAtAnd100Percent()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act
        _sut.UpdateJobStatus(jobId, JobStatus.Failed, 50);

        // Assert
        var job = _sut.GetJob(jobId);
        job!.CompletedAt.Should().NotBeNull();
        job.ProgressPercentage.Should().Be(100);
    }

    [Fact]
    public void UpdateJobStatus_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = _sut.UpdateJobStatus("invalid-id", JobStatus.Running);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void UpdateJobStatus_MultipleUpdates_ShouldTrackProgress()
    {
        // Arrange
        var jobId = _sut.EnqueueJob("test-repo");

        // Act & Assert
        _sut.UpdateJobStatus(jobId, JobStatus.Running, 25);
        _sut.GetJob(jobId)!.ProgressPercentage.Should().Be(25);

        _sut.UpdateJobStatus(jobId, JobStatus.Running, 50);
        _sut.GetJob(jobId)!.ProgressPercentage.Should().Be(50);

        _sut.UpdateJobStatus(jobId, JobStatus.Running, 75);
        _sut.GetJob(jobId)!.ProgressPercentage.Should().Be(75);

        _sut.UpdateJobStatus(jobId, JobStatus.Completed, 100);
        _sut.GetJob(jobId)!.ProgressPercentage.Should().Be(100);
    }
}
