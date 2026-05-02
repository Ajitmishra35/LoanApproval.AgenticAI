using LoanApproval.Domain.Enums;

namespace LoanApproval.Domain.Entities;

public sealed record RiskAssessmentResult(
    decimal DebtToIncomeRatio,
    decimal LoanToValueRatio,
    int AffordabilityScore,
    int CreditRiskScore,
    int OverallRiskScore,
    RiskLevel RiskLevel,
    IReadOnlyList<string> RiskFlags,
    string Explanation);

public sealed record ComplianceAssessment(
    IReadOnlyList<string> PassedRules,
    IReadOnlyList<string> FailedRules,
    IReadOnlyList<string> ManualReviewRules,
    ComplianceStatus ComplianceStatus,
    string Explanation);

public sealed record DecisionRecommendation(
    RecommendationType RecommendationType,
    int ConfidenceScore,
    string ReasonSummary,
    string DetailedExplanation,
    IReadOnlyList<string> NextBestActions,
    IReadOnlyList<string> RequiredHumanActions);

public sealed record ApplicantProfileAnalysis(
    string Summary,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Concerns,
    string AffordabilitySignal);

public sealed class AuditTrailEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LoanApplicationId { get; set; }
    public string AgentName { get; set; } = "";
    public string StepName { get; set; } = "";
    public string InputSummary { get; set; } = "";
    public string OutputSummary { get; set; } = "";
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public AuditSeverity Severity { get; set; } = AuditSeverity.Info;
    public string Notes { get; set; } = "";
}
