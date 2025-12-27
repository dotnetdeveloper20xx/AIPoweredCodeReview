# ADR 003: Semantic Kernel vs Direct OpenAI SDK

**Date**: 2025-12-27
**Status**: Accepted
**Sprint**: 3

## Context

For Sprint 3, we need to integrate AI-powered code explanations using Azure OpenAI or OpenAI APIs. We evaluated several approaches:

1. **Microsoft Semantic Kernel** - AI orchestration framework
2. **Direct Azure.AI.OpenAI SDK** - Azure's official SDK
3. **Direct OpenAI SDK** - OpenAI's official SDK
4. **LangChain** - Python-first AI framework with C# port

### Decision Drivers

1. **Developer Experience**: Easy to use and understand
2. **Flexibility**: Support both Azure OpenAI and OpenAI API
3. **Prompt Management**: Clean way to manage and version prompts
4. **Token Tracking**: Built-in usage monitoring
5. **Future-Proofing**: Support for advanced AI patterns (agents, RAG, etc.)
6. **Microsoft Ecosystem**: Integration with .NET and Azure
7. **Maintenance**: Active development and community support

## Decision

We chose **Microsoft Semantic Kernel** as our AI orchestration layer.

## Rationale

### Why Semantic Kernel?

**Advantages**:
1. **Unified Abstraction**: Single API works with both Azure OpenAI and OpenAI
   ```csharp
   // Switch providers with configuration only
   builder.AddAzureOpenAIChatCompletion(...);
   // OR
   builder.AddOpenAIChatCompletion(...);
   ```

2. **Prompt Template System**: Built-in support for variable substitution
   ```csharp
   var prompt = @"Rule: {{$ruleName}}
                  Code: {{$codeSnippet}}
                  Explain the issue.";
   await kernel.InvokePromptAsync(prompt, arguments);
   ```

3. **Function Calling**: Native support for AI function calling (future feature)
   - Can add tools the AI can invoke (e.g., "run this code", "fetch documentation")

4. **Plugin Architecture**: Extensible design matches our rule framework
   - Can add custom plugins for domain-specific AI operations

5. **Microsoft Support**: Official Microsoft product
   - Well-documented with active development
   - Tight integration with Azure services
   - Enterprise-grade support options

6. **Token Usage**: Built-in metadata for tracking
   ```csharp
   var result = await kernel.InvokePromptAsync(...);
   var usage = result.Metadata["Usage"];
   ```

7. **Prompt Engineering Best Practices**: Framework encourages good patterns
   - Separation of prompts from code
   - Version control for prompts
   - Easy A/B testing of prompt variations

8. **Future AI Capabilities**: Built for advanced scenarios
   - Retrieval-Augmented Generation (RAG)
   - AI agents and multi-step reasoning
   - Memory and context management

**Implementation Example**:
```csharp
public class SemanticKernelAiService : IAiService
{
    private readonly Kernel _kernel;

    public async Task<AiExplanationResponse> ExplainViolationAsync(...)
    {
        var arguments = new KernelArguments
        {
            ["ruleId"] = violation.RuleId,
            ["codeSnippet"] = violation.CodeSnippet
        };

        var result = await _kernel.InvokePromptAsync(
            PromptTemplates.ExplainViolation,
            arguments);

        return new AiExplanationResponse
        {
            Explanation = result.ToString(),
            TokenUsage = ExtractTokenUsage(result.Metadata)
        };
    }
}
```

### Why NOT Direct Azure.AI.OpenAI SDK?

**Cons**:
- **Vendor Lock-In**: Code tied to Azure OpenAI
- **Lower-Level API**: More boilerplate code required
- **No Prompt Management**: Must manually build prompts
- **No Multi-Provider**: Can't easily switch to OpenAI API

**Kept as Option**: Semantic Kernel uses this SDK under the hood, so we can drop down if needed

### Why NOT Direct OpenAI SDK?

**Cons**:
- Same issues as Azure SDK
- Doesn't support Azure OpenAI endpoints natively
- More manual token tracking and error handling

### Why NOT LangChain?

**Cons**:
- **Python-First**: C# port less mature
- **Community Support**: Smaller .NET community
- **Microsoft Ecosystem**: Less integration with Azure
- **Documentation**: Limited C# examples

**Future Consideration**: Could integrate if we need Python-specific AI models

## Consequences

### Positive

✅ **Clean Abstraction**: Swappable AI providers (Azure OpenAI ↔ OpenAI)
✅ **Prompt Management**: Easy to version and test prompts
✅ **Future-Proof**: Support for RAG, agents, and advanced AI patterns
✅ **Developer Experience**: Intuitive API with strong TypeScript support
✅ **Token Tracking**: Built-in metadata for cost monitoring
✅ **Microsoft Backing**: Enterprise support and Azure integration

### Negative

⚠️ **Learning Curve**: Team needs to learn Semantic Kernel concepts
⚠️ **Abstraction Overhead**: Additional layer between us and OpenAI API
⚠️ **Package Size**: Semantic Kernel adds ~5MB to deployment
⚠️ **Version Churn**: Framework is evolving (currently v1.68)

### Neutral

ℹ️ **.NET Only**: Semantic Kernel is .NET/Python/Java specific
→ Acceptable: Our stack is C# / .NET

ℹ️ **Token Costs**: AI calls cost money regardless of framework
→ Mitigation: Implemented token usage tracking and guardrails

## Implementation (Sprint 3)

Sprint 3 validates this decision:

- ✅ Semantic Kernel integrated with both Azure OpenAI and OpenAI
- ✅ 4 prompt templates for different AI operations
- ✅ Guardrails system (secret detection, prompt injection prevention)
- ✅ Token usage tracking with cost estimation
- ✅ 18 unit tests for AI layer (49 total tests, 100% passing)

## Performance & Cost Data (Sprint 3)

| Operation | Avg Tokens | Est. Cost | Latency |
|-----------|-----------|-----------|---------|
| Explain Violation | ~500 | $0.03 | ~2s |
| Senior Dev Review | ~800 | $0.05 | ~3s |
| Refactoring Suggestion | ~1000 | $0.06 | ~4s |
| Tech Debt Prioritization | ~1500 | $0.09 | ~5s |

**Conclusion**: Acceptable performance and cost for MVP

## Guardrails Implemented

1. **Secret Detection**: Regex patterns for API keys, tokens, passwords
2. **Prompt Injection Prevention**: Detects manipulation attempts
3. **Token Limits**: Configurable max tokens per request
4. **Cost Tracking**: Real-time monitoring of token usage

**Example Guardrail**:
```csharp
var guardrailResult = _guardrailValidator.Validate(codeContext);
if (!guardrailResult.IsValid)
{
    response.PassedGuardrails = false;
    response.GuardrailWarnings = guardrailResult.Warnings;
    return response; // Reject request
}
```

## Future Enhancements

1. **RAG Integration**: Add vector database for code documentation search
2. **AI Agents**: Multi-step reasoning for complex refactoring tasks
3. **Prompt Optimization**: A/B test different prompt variations
4. **Fine-Tuning**: Train custom models on our codebase patterns
5. **Streaming Responses**: Real-time token-by-token output for UX

## Related Decisions

- ADR #001: Monorepo Structure
- ADR #002: Roslyn vs External Tools
- ADR #004: Durable Functions vs Background Services (Sprint 4)

## References

- [Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Semantic Kernel GitHub](https://github.com/microsoft/semantic-kernel)
- [Azure OpenAI Service](https://learn.microsoft.com/en-us/azure/ai-services/openai/)
- [Prompt Engineering Guide](https://learn.microsoft.com/en-us/azure/ai-services/openai/concepts/prompt-engineering)

---

**Review Date**: Sprint 5 (reassess if costs become prohibitive or better frameworks emerge)
