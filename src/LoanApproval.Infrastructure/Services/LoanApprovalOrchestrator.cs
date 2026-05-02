using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Services;

public sealed class LoanApprovalOrchestrator : ILoanApprovalOrchestrator
{
    private readonly ILoanApplicationRepository _repository;
    private readonly IApplicantProfileAgent _profileAgent;
    private readonly IComplianceRuleAgent _complianceAgent;
    private readonly IRiskAssessmentAgent _riskAgent;
    private readonly IDecisionRecommendationAgent _decisionAgent;
    private readonly IAuditTrailService _auditTrail;
    private readonly ILogger<LoanApprovalOrchestrator> _logger;

    public LoanApprovalOrchestrator(ILoanApplicationRepository repository, IApplicantProfileAgent profileAgent, IComplianceRuleAgent complianceAgent,
        IRiskAssessmentAgent riskAgent, IDecisionRecommendationAgent decisionAgent, IAuditTrailService auditTrail, ILogger<LoanApprovalOrchestrator> logger)
    {
        _repository = repository;
        _profileAgent = profileAgent;
        _complianceAgent = complianceAgent;
        _riskAgent = riskAgent;
        _decisionAgent = decisionAgent;
        _auditTrail = auditTrail;
        _logger = logger;
    }

    public async Task<LoanReviewResultDto> RunFullReviewAsync(Guid loanApplicationId, CancellationToken cancellationToken = default)
    {
        var app = await _repository.GetByIdAsync(loanApplicationId, cancellationToken) ?? throw new InvalidOperationException("Loan application not found.");
        try
        {
            app.Status = ApplicationStatus.AIReviewInProgress;
            app.UpdatedOn = DateTimeOffset.UtcNow;
            await _repository.UpdateAsync(app, cancellationToken);

            var profile = await _profileAgent.AnalyzeAsync(app, cancellationToken);
            await _auditTrail.RecordAsync(app.LoanApplicationId, _profileAgent.Name, "Analyze applicant profile", app.Applicant.FullName, profile.Output.Summary, notes: profile.Message, cancellationToken: cancellationToken);

            var compliance = await _complianceAgent.AssessAsync(app, cancellationToken);
            await _auditTrail.RecordAsync(app.LoanApplicationId, _complianceAgent.Name, "Evaluate compliance rules", "Documents, watchlist, validation checks", compliance.Output.Explanation, notes: compliance.Message, cancellationToken: cancellationToken);

            var risk = await _riskAgent.AssessAsync(app, compliance.Output, cancellationToken);
            await _auditTrail.RecordAsync(app.LoanApplicationId, _riskAgent.Name, "Calculate risk", $"Loan {app.RequestedLoanAmount:N0}, Property {app.PropertyValue:N0}", risk.Output.Explanation, notes: risk.Message, cancellationToken: cancellationToken);

            var decision = await _decisionAgent.RecommendAsync(profile.Output, compliance.Output, risk.Output, cancellationToken);
            await _auditTrail.RecordAsync(app.LoanApplicationId, _decisionAgent.Name, "Recommend decision", $"Risk {risk.Output.RiskLevel}; Compliance {compliance.Output.ComplianceStatus}", decision.Output.ReasonSummary, notes: decision.Message, cancellationToken: cancellationToken);

            app.Status = decision.Output.RecommendationType switch
            {
                RecommendationType.Approve => ApplicationStatus.RecommendedApproval,
                RecommendationType.Reject => ApplicationStatus.RecommendedRejection,
                _ => ApplicationStatus.ManualReviewRequired
            };
            app.UpdatedOn = DateTimeOffset.UtcNow;
            await _repository.UpdateAsync(app, cancellationToken);

            var audit = await _auditTrail.GetAsync(app.LoanApplicationId, cancellationToken);
            var usedAi = profile.UsedAi || compliance.UsedAi || risk.UsedAi || decision.UsedAi;
            var message = usedAi ? "Azure OpenAI assisted one or more agent steps." : "AI service unavailable. Rule-based evaluation used.";
            return new LoanReviewResultDto(app.LoanApplicationId, profile.Output, compliance.Output, risk.Output, decision.Output, audit, usedAi, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Full loan review failed for {LoanApplicationId}", loanApplicationId);
            await _auditTrail.RecordAsync(app.LoanApplicationId, "LoanApprovalOrchestrator", "Review failed", "Full review", "A technical error occurred.", AuditSeverity.Error, ex.Message, cancellationToken);
            throw;
        }
    }
}
