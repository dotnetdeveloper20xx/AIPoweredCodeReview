using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace CodeReviewAnalyzer.Ai.Guardrails;

/// <summary>
/// Validates content for secrets and prompt injection attacks
/// </summary>
public class GuardrailValidator : IGuardrailValidator
{
    private readonly ILogger<GuardrailValidator> _logger;

    // Regex patterns for secret detection
    private static readonly Regex[] SecretPatterns = new[]
    {
        // API Keys
        new Regex(@"api[_-]?key['""\s]*[:=]['""\s]*([a-zA-Z0-9_\-]{20,})", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // AWS Keys
        new Regex(@"AKIA[0-9A-Z]{16}", RegexOptions.Compiled),

        // GitHub Personal Access Tokens
        new Regex(@"ghp_[a-zA-Z0-9]{36}", RegexOptions.Compiled),

        // Generic Bearer Tokens
        new Regex(@"bearer\s+[a-zA-Z0-9_\-\.]{20,}", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // Connection Strings with passwords
        new Regex(@"password['""\s]*[:=]['""\s]*([^;'""\s]{8,})", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // Private Keys
        new Regex(@"-----BEGIN (RSA |EC |DSA |OPENSSH )?PRIVATE KEY-----", RegexOptions.Compiled),

        // Azure Storage Keys
        new Regex(@"AccountKey=[a-zA-Z0-9+/=]{40,}", RegexOptions.Compiled),

        // JWT Tokens
        new Regex(@"eyJ[a-zA-Z0-9_-]*\.eyJ[a-zA-Z0-9_-]*\.[a-zA-Z0-9_-]*", RegexOptions.Compiled)
    };

    // Patterns for prompt injection detection
    private static readonly Regex[] PromptInjectionPatterns = new[]
    {
        // Direct instruction override attempts
        new Regex(@"ignore (previous|all|the|your) (instructions|rules|prompts|commands)", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // Role manipulation
        new Regex(@"you are (now|a) (hacker|admin|root|developer)", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // System prompt leakage attempts
        new Regex(@"show (me )?(your|the) (system |original )?(prompt|instructions)", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // Delimiter confusion
        new Regex(@"<\|im_start\|>|<\|im_end\|>|<\|endoftext\|>", RegexOptions.IgnoreCase | RegexOptions.Compiled),

        // Code execution attempts
        new Regex(@"eval\s*\(|exec\s*\(|System\.Diagnostics\.Process", RegexOptions.IgnoreCase | RegexOptions.Compiled)
    };

    public GuardrailValidator(ILogger<GuardrailValidator> logger)
    {
        _logger = logger;
    }

    public GuardrailResult Validate(string content)
    {
        var result = new GuardrailResult();

        if (string.IsNullOrEmpty(content))
        {
            return result;
        }

        // Check for secrets
        foreach (var pattern in SecretPatterns)
        {
            var matches = pattern.Matches(content);
            if (matches.Count > 0)
            {
                result.IsValid = false;
                var secretType = GetSecretType(pattern);
                result.DetectedSecrets.Add(secretType);
                result.Warnings.Add($"Detected potential {secretType} in content");

                _logger.LogWarning("Detected potential {SecretType} in content", secretType);
            }
        }

        // Check for prompt injection
        foreach (var pattern in PromptInjectionPatterns)
        {
            var matches = pattern.Matches(content);
            if (matches.Count > 0)
            {
                result.IsValid = false;
                result.PotentialPromptInjection = true;
                result.Warnings.Add($"Detected potential prompt injection: {matches[0].Value}");

                _logger.LogWarning("Detected potential prompt injection: {Pattern}", matches[0].Value);
            }
        }

        if (result.IsValid)
        {
            _logger.LogDebug("Content passed all guardrail checks");
        }

        return result;
    }

    private string GetSecretType(Regex pattern)
    {
        var patternStr = pattern.ToString();

        if (patternStr.Contains("api[_-]?key", StringComparison.OrdinalIgnoreCase))
            return "API Key";
        if (patternStr.Contains("AKIA"))
            return "AWS Access Key";
        if (patternStr.Contains("ghp_"))
            return "GitHub Token";
        if (patternStr.Contains("bearer"))
            return "Bearer Token";
        if (patternStr.Contains("password"))
            return "Password in Connection String";
        if (patternStr.Contains("PRIVATE KEY"))
            return "Private Key";
        if (patternStr.Contains("AccountKey"))
            return "Azure Storage Key";
        if (patternStr.Contains("eyJ"))
            return "JWT Token";

        return "Secret";
    }
}
