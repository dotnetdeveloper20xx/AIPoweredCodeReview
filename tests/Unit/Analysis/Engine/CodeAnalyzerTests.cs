using CodeReviewAnalyzer.Analysis.Engine;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Analysis.Engine;

public class CodeAnalyzerTests
{
    private readonly Mock<ILogger<CodeAnalyzer>> _loggerMock;
    private readonly CodeAnalyzer _sut;

    public CodeAnalyzerTests()
    {
        _loggerMock = new Mock<ILogger<CodeAnalyzer>>();
        _sut = new CodeAnalyzer(_loggerMock.Object);
    }

    [Fact]
    public async Task AnalyzeAsync_WithValidCode_ShouldReturnSuccess()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void SimpleMethod()
    {
        var x = 1;
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task AnalyzeAsync_WithSyntaxError_ShouldReturnFailure()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void BrokenMethod(
    {
        // Missing closing parenthesis
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Syntax errors");
    }

    [Fact]
    public async Task AnalyzeAsync_ShouldCalculateMetrics()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void Method1()
    {
        var x = 1;
    }

    public void Method2()
    {
        var y = 2;
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Metrics.Should().NotBeNull();
        result.Metrics.TotalLines.Should().BeGreaterThan(0);
        result.Metrics.CodeLines.Should().BeGreaterThan(0);
        result.Metrics.MethodComplexities.Should().ContainKey("Method1");
        result.Metrics.MethodComplexities.Should().ContainKey("Method2");
    }

    [Fact]
    public async Task AnalyzeAsync_WithHighComplexity_ShouldDetectViolation()
    {
        // Arrange - method with high cyclomatic complexity (>10)
        var code = @"
public class TestClass
{
    public void ComplexMethod(int x)
    {
        if (x > 0) { }
        if (x > 1) { }
        if (x > 2) { }
        if (x > 3) { }
        if (x > 4) { }
        if (x > 5) { }
        if (x > 6) { }
        if (x > 7) { }
        if (x > 8) { }
        if (x > 9) { }
        if (x > 10) { }
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Violations.Should().Contain(v => v.RuleId == "CRA001" && v.RuleName == "High Cyclomatic Complexity");
    }

    [Fact]
    public async Task AnalyzeAsync_WithAsyncMethodWithoutSuffix_ShouldDetectViolation()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public async Task DoSomething()
    {
        await Task.Delay(100);
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Violations.Should().Contain(v => v.RuleId == "CRA003" && v.RuleName == "Async Method Naming");
    }

    [Fact]
    public async Task AnalyzeAsync_WithProperAsyncNaming_ShouldNotDetectViolation()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public async Task DoSomethingAsync()
    {
        await Task.Delay(100);
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        result.Violations.Should().NotContain(v => v.RuleId == "CRA003");
    }

    [Fact]
    public async Task AnalyzeAsync_ShouldOrderViolationsByLineNumber()
    {
        // Arrange - multiple violations
        var code = @"
public class TestClass
{
    public async Task Method1()
    {
        await Task.Delay(100);
    }

    public async Task Method2()
    {
        await Task.Delay(100);
    }
}";

        // Act
        var result = await _sut.AnalyzeAsync(code);

        // Assert
        if (result.Violations.Count > 1)
        {
            result.Violations.Should().BeInAscendingOrder(v => v.LineNumber);
        }
    }
}
