using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Application.Prompts;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Services;
using LoanApproval.Infrastructure.AI;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Agents;

public sealed class ComplianceRuleAgent : AgentBase, IComplianceRuleAgent
{
    public ComplianceRuleAgent(IEnterpriseAiClient aiClient, ILogger<ComplianceRuleAgent> logger) : base(aiClient, logger) { }
    public override string Name => "ComplianceRuleAgent";

    public async Task<AgentResult<ComplianceAssessment>> AssessAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        var (output, usedAi, message) = await AiClient.TryGetJsonAsync<ComplianceAssessment>(CompliancePromptBuilder.Build(application), cancellationToken);
        output ??= ComplianceRuleEvaluator.Evaluate(application);
        return new AgentResult<ComplianceAssessment>(output, usedAi, message, usedAi ? [] : [message]);
    }
}
