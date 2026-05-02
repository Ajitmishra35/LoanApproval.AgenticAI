using LoanApproval.Application.DTOs;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;

namespace LoanApproval.Application.Interfaces;

public interface ILoanApplicationRepository
{
    Task<IReadOnlyList<LoanApplication>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LoanApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(LoanApplication application, CancellationToken cancellationToken = default);
    Task UpdateAsync(LoanApplication application, CancellationToken cancellationToken = default);
}

public interface IAuditTrailRepository
{
    Task AddAsync(AuditTrailEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditTrailEntry>> GetByLoanApplicationIdAsync(Guid loanApplicationId, CancellationToken cancellationToken = default);
}

public interface ILoanApprovalAgent
{
    string Name { get; }
    Task<AgentResult<TOutput>> ExecuteAsync<TInput, TOutput>(TInput input, CancellationToken cancellationToken = default);
}

public interface IApplicantProfileAgent : ILoanApprovalAgent
{
    Task<AgentResult<ApplicantProfileAnalysis>> AnalyzeAsync(LoanApplication application, CancellationToken cancellationToken = default);
}

public interface IComplianceRuleAgent : ILoanApprovalAgent
{
    Task<AgentResult<ComplianceAssessment>> AssessAsync(LoanApplication application, CancellationToken cancellationToken = default);
}

public interface IRiskAssessmentAgent : ILoanApprovalAgent
{
    Task<AgentResult<RiskAssessmentResult>> AssessAsync(LoanApplication application, ComplianceAssessment compliance, CancellationToken cancellationToken = default);
}

public interface IDecisionRecommendationAgent : ILoanApprovalAgent
{
    Task<AgentResult<DecisionRecommendation>> RecommendAsync(ApplicantProfileAnalysis profile, ComplianceAssessment compliance, RiskAssessmentResult risk, CancellationToken cancellationToken = default);
}

public interface IAuditTrailService
{
    Task RecordAsync(Guid applicationId, string agentName, string stepName, string inputSummary, string outputSummary, AuditSeverity severity = AuditSeverity.Info, string notes = "", CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditTrailEntry>> GetAsync(Guid applicationId, CancellationToken cancellationToken = default);
}

public interface ILoanApprovalOrchestrator
{
    Task<LoanReviewResultDto> RunFullReviewAsync(Guid loanApplicationId, CancellationToken cancellationToken = default);
}

public interface ILoanApplicationService
{
    Task<Guid> CreateAsync(CreateLoanApplicationDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanApplicationListItemDto>> GetListAsync(CancellationToken cancellationToken = default);
    Task<LoanApplication?> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DashboardMetricsDto> GetDashboardMetricsAsync(CancellationToken cancellationToken = default);
    Task UpdateHumanDecisionAsync(Guid id, ApplicationStatus status, CancellationToken cancellationToken = default);
}
