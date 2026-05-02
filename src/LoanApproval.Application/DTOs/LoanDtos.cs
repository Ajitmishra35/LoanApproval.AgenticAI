using System.ComponentModel.DataAnnotations;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;

namespace LoanApproval.Application.DTOs;

public sealed class CreateLoanApplicationDto
{
    [Required] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Phone { get; set; } = "";
    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-32));
    public EmploymentType EmploymentType { get; set; } = EmploymentType.Salaried;
    [Required] public string EmployerName { get; set; } = "";
    [Range(0, 600)] public int EmploymentDurationMonths { get; set; } = 24;
    [Range(1, double.MaxValue)] public decimal MonthlyIncome { get; set; }
    [Range(0, double.MaxValue)] public decimal ExistingMonthlyEmi { get; set; }
    [Range(300, 900)] public int CreditScore { get; set; } = 700;
    public bool HasKycDocument { get; set; } = true;
    public bool HasIncomeProof { get; set; } = true;
    public bool HasBankStatement { get; set; } = true;
    public bool HasTaxReturn { get; set; } = true;
    public bool WatchlistHit { get; set; }
    public LoanType LoanType { get; set; } = LoanType.HomeLoan;
    [Range(1, double.MaxValue)] public decimal RequestedLoanAmount { get; set; }
    [Range(1, double.MaxValue)] public decimal PropertyValue { get; set; }
    [Range(0, double.MaxValue)] public decimal DownPaymentAmount { get; set; }
    [Range(1, 40)] public int LoanTermYears { get; set; } = 20;
    [Range(0.1, 50)] public decimal InterestRate { get; set; } = 8.5m;
    [Required] public string Purpose { get; set; } = "Residential property purchase";
}

public sealed record LoanApplicationListItemDto(
    Guid LoanApplicationId,
    string ApplicantName,
    LoanType LoanType,
    decimal RequestedAmount,
    int CreditScore,
    decimal? DebtToIncomeRatio,
    decimal? LoanToValueRatio,
    RiskLevel? RiskLevel,
    ApplicationStatus Status);

public sealed record LoanReviewResultDto(
    Guid LoanApplicationId,
    ApplicantProfileAnalysis ApplicantProfileAnalysis,
    ComplianceAssessment ComplianceAssessment,
    RiskAssessmentResult RiskAssessmentResult,
    DecisionRecommendation DecisionRecommendation,
    IReadOnlyList<AuditTrailEntry> AuditTrail,
    bool UsedAi,
    string Message);

public sealed record DashboardMetricsDto(
    int TotalApplications,
    int PendingAiReview,
    int ManualReviewRequired,
    int RecommendedApprovals,
    int RecommendedRejections,
    int HighRiskApplications);

public sealed record AgentResult<TOutput>(TOutput Output, bool UsedAi, string Message, IReadOnlyList<string> Warnings);
