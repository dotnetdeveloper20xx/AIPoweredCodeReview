using CodeReviewAnalyzer.Analysis.Models;
using CodeReviewAnalyzer.Analysis.Rules;
using FluentAssertions;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeReviewAnalyzer.Tests.Unit.Analysis.Rules;

public class HighCyclomaticComplexityRuleTests
{
    private readonly HighCyclomaticComplexityRule _sut;

    public HighCyclomaticComplexityRuleTests()
    {
        _sut = new HighCyclomaticComplexityRule();
    }

    [Fact]
    public async Task AnalyzeAsync_WithSimpleMethod_ShouldNotDetectViolation()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void SimpleMethod()
    {
        var x = 1;
        var y = 2;
    }
}";
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var compilation = CSharpCompilation.Create("Test")
            .AddSyntaxTrees(syntaxTree);
        var semanticModel = compilation.GetSemanticModel(syntaxTree);

        // Act
        var violations = await _sut.AnalyzeAsync(syntaxTree, semanticModel);

        // Assert
        violations.Should().BeEmpty();
    }

    [Fact]
    public async Task AnalyzeAsync_WithHighComplexity_ShouldDetectViolation()
    {
        // Arrange - 12 decision points = complexity 13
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
        if (x > 11) { }
    }
}";
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var compilation = CSharpCompilation.Create("Test")
            .AddSyntaxTrees(syntaxTree);
        var semanticModel = compilation.GetSemanticModel(syntaxTree);

        // Act
        var violations = await _sut.AnalyzeAsync(syntaxTree, semanticModel);

        // Assert
        violations.Should().NotBeEmpty();
        violations.Should().Contain(v => v.RuleId == "CRA001");
        violations.Should().Contain(v => v.Message.Contains("ComplexMethod"));
    }

    [Fact]
    public async Task AnalyzeAsync_WithForLoops_ShouldCountInComplexity()
    {
        // Arrange
        var code = @"
public class TestClass
{
    public void MethodWithLoops()
    {
        for (int i = 0; i < 10; i++) { }
        for (int j = 0; j < 10; j++) { }
        for (int k = 0; k < 10; k++) { }
        for (int l = 0; l < 10; l++) { }
        for (int m = 0; m < 10; m++) { }
        for (int n = 0; n < 10; n++) { }
        for (int o = 0; o < 10; o++) { }
        for (int p = 0; p < 10; p++) { }
        for (int q = 0; q < 10; q++) { }
        for (int r = 0; r < 10; r++) { }
        for (int s = 0; s < 10; s++) { }
    }
}";
        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var compilation = CSharpCompilation.Create("Test")
            .AddSyntaxTrees(syntaxTree);
        var semanticModel = compilation.GetSemanticModel(syntaxTree);

        // Act
        var violations = await _sut.AnalyzeAsync(syntaxTree, semanticModel);

        // Assert
        violations.Should().NotBeEmpty();
    }

    [Fact]
    public void RuleProperties_ShouldBeCorrect()
    {
        // Assert
        _sut.RuleId.Should().Be("CRA001");
        _sut.RuleName.Should().Be("High Cyclomatic Complexity");
        _sut.DefaultSeverity.Should().Be(Severity.Warning);
        _sut.IsEnabled.Should().BeTrue();
    }
}
