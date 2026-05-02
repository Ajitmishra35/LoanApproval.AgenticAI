using System.Text.Json;
using LoanApproval.Domain.Entities;

namespace LoanApproval.Application.Prompts;

public static class ApplicantProfilePromptBuilder
{
    public static string Build(LoanApplication application) => PromptFactory.Prompt("Applicant Profile Agent",
        "Analyze income, debt, credit score, employment stability, affordability, and document signals.",
        application);
}

public static class CompliancePromptBuilder
{
    public static string Build(LoanApplication application) => PromptFactory.Prompt("Compliance Rule Agent",
        "Evaluate KYC, income proof, bank statement, tax return, watchlist, suspicious mismatch, and manual-review rules.",
        application);
}

public static class RiskAssessmentPromptBuilder
{
    public static string Build(object input) => PromptFactory.Prompt("Risk Assessment Agent",
        "Calculate DTI, LTV, affordability, credit risk, overall risk score from 0 to 100, and explain risk.",
        input);
}

public static class DecisionRecommendationPromptBuilder
{
    public static string Build(object input) => PromptFactory.Prompt("Decision Recommendation Agent",
        "Combine profile, compliance, and risk into Approve, Reject, or ManualReview recommendation. AI must not make the final legal decision.",
        input);
}

file static class PromptFactory
{
    public static string Prompt(string role, string task, object input)
    {
        var json = JsonSerializer.Serialize(input, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
        return $$"""
            Role: {{role}}.
            Task: {{task}}
            The human underwriter is the final authority. Do not claim the loan is finally approved or rejected.
            Return structured JSON only that matches the requested .NET DTO shape. Use enum values as strings. Use business-friendly explanations.
            Input JSON:
            {{json}}
            """;
    }
}
