using LoanApproval.Application.Interfaces;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Services;

public sealed class AuditTrailService : IAuditTrailService
{
    private readonly IAuditTrailRepository _repository;
    private readonly ILogger<AuditTrailService> _logger;

    public AuditTrailService(IAuditTrailRepository repository, ILogger<AuditTrailService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task RecordAsync(Guid applicationId, string agentName, string stepName, string inputSummary, string outputSummary, AuditSeverity severity = AuditSeverity.Info, string notes = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Audit {AgentName} {StepName} for application {LoanApplicationId}", agentName, stepName, applicationId);
        await _repository.AddAsync(new AuditTrailEntry
        {
            LoanApplicationId = applicationId,
            AgentName = agentName,
            StepName = stepName,
            InputSummary = inputSummary,
            OutputSummary = outputSummary,
            Severity = severity,
            Notes = notes
        }, cancellationToken);
    }

    public Task<IReadOnlyList<AuditTrailEntry>> GetAsync(Guid applicationId, CancellationToken cancellationToken = default) =>
        _repository.GetByLoanApplicationIdAsync(applicationId, cancellationToken);
}
