# ADR 002: Roslyn vs External Static Analysis Tools

**Date**: 2025-12-27
**Status**: Accepted
**Sprint**: 2

## Context

For Sprint 2, we need to integrate C# code analysis capabilities. We evaluated several options for static code analysis:

1. **Microsoft.CodeAnalysis (Roslyn)** - Official .NET compiler platform
2. **SonarQube** - Popular commercial analysis platform
3. **NDepend** - Commercial code quality tool
4. **Roslynator** - Roslyn-based analyzer collection
5. **Custom regex-based parsing** - Build our own parser

### Decision Drivers

1. **Depth of Analysis**: Need semantic analysis, not just syntactic patterns
2. **Extensibility**: Must support custom rules easily
3. **Cost**: Budget constraints for MVP
4. **Developer Experience**: Easy to integrate and test
5. **Accuracy**: Must understand C# semantics correctly
6. **Performance**: Analysis should complete in <5s for typical files

## Decision

We chose **Microsoft.CodeAnalysis (Roslyn)** as our code analysis engine.

## Rationale

### Why Roslyn?

**Advantages**:
1. **Official Microsoft Platform**: Same technology used by Visual Studio
2. **Semantic Understanding**: Full compilation model, not just syntax
   - Can resolve types, symbols, nullability flow
   - Understands inheritance, interfaces, generics
3. **Extensibility**: Clear API for custom analyzers
   - `IAnalysisRule` interface we can implement
   - Plugin architecture via reflection
4. **Free & Open Source**: No licensing costs
5. **Well-Documented**: Extensive Microsoft docs and community resources
6. **Type-Safe**: Strongly typed APIs reduce bugs
7. **Incremental Analysis**: Can optimize for large codebases
8. **Industry Standard**: Familiar to .NET developers

**Implementation**:
```csharp
// Parse code
var syntaxTree = CSharpSyntaxTree.ParseText(code);

// Get semantic model
var compilation = CSharpCompilation.Create("Analysis")
    .AddSyntaxTrees(syntaxTree);
var semanticModel = compilation.GetSemanticModel(syntaxTree);

// Analyze with full context
var typeInfo = semanticModel.GetTypeInfo(expression);
var symbolInfo = semanticModel.GetSymbolInfo(method);
```

### Why NOT SonarQube?

**Cons**:
- Requires server deployment (complex setup)
- Heavier weight (overkill for MVP)
- Less flexible for custom rules
- Commercial licensing for advanced features
- Slower iteration (need to deploy rules to server)

**Kept as Future Option**: Can integrate SonarQube reports later if needed

### Why NOT NDepend?

**Cons**:
- Commercial license required (~$500/year per developer)
- Not suitable for redistributable product
- Less control over analysis logic

### Why NOT Roslynator?

**Pros**: Pre-built Roslyn analyzers
**Cons**:
- Limited to their rule set
- We need custom AI integration
- Better to build on Roslyn directly for learning

**Kept as Reference**: We can learn from their rules implementation

### Why NOT Custom Parsing?

**Cons**:
- Would take months to build correctly
- Can't handle semantic analysis (types, symbols)
- Extremely fragile (C# syntax is complex)
- No access to compilation context

## Consequences

### Positive

✅ **Accurate Analysis**: Understands C# semantics correctly
✅ **Extensible**: Easy to add custom rules (demonstrated in Sprint 2)
✅ **Testable**: Can unit test rules with sample code
✅ **No External Dependencies**: Runs in-process, no server needed
✅ **Performance**: Fast enough for real-time analysis (<5s per file)
✅ **Cost**: $0 licensing cost

### Negative

⚠️ **Learning Curve**: Roslyn APIs are complex initially
⚠️ **Package Size**: Roslyn NuGet packages add ~15MB to deployment
⚠️ **Memory Usage**: Compilation model requires memory (acceptable tradeoff)

### Neutral

ℹ️ **C#-Only**: Roslyn is C#/VB.NET specific
→ Acceptable: Our focus is C# code review

ℹ️ **Version Compatibility**: Must keep Roslyn version updated
→ Mitigation: Lock to specific version, test upgrades

## Compliance

Sprint 2 implementation validates this decision:

- ✅ 5 built-in rules implemented using Roslyn
- ✅ Plugin architecture for custom rules
- ✅ Semantic analysis (e.g., IDisposable detection)
- ✅ Performance: <2s for typical files
- ✅ 11 unit tests validating accuracy

## Performance Data (Sprint 2)

| Metric | Result |
|--------|--------|
| Simple file (50 LOC) | ~100ms |
| Medium file (500 LOC) | ~800ms |
| Complex file (2000 LOC) | ~3s |
| Rule execution | <50ms per rule |

**Conclusion**: Meets performance requirements

## Future Enhancements

1. **Rule Marketplace**: Allow community-contributed rules
2. **Incremental Analysis**: Cache results between runs
3. **Multi-File Analysis**: Analyze project-wide patterns
4. **Code Fixes**: Auto-generate fixes for violations (Roslyn supports this)

## Related Decisions

- ADR #003: Semantic Kernel vs Direct OpenAI SDK (Sprint 3)
- ADR #001: Monorepo Structure

## References

- [Roslyn Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/)
- [Writing Custom Analyzers](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
- [Roslyn GitHub](https://github.com/dotnet/roslyn)

---

**Review Date**: Sprint 4 (reassess if performance becomes an issue)
