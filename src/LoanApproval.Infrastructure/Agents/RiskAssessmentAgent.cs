using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Application.Prompts;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Services;
using LoanApproval.Infrastructure.AI;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Agents;

public sealed class RiskAssessmentAgent : AgentBase, IRiskAssessmentAgent
{
    public RiskAssessmentAgent(IEnterpriseAiClient aiClient, ILogger<RiskAssessmentAgent> logger) : base(aiClient, logger) { }
    public override string Name => "RiskAssessmentAgent";

    public async Task<AgentResult<RiskAssessmentResult>> AssessAsync(LoanApplication application, ComplianceAssessment compliance, CancellationToken cancellationToken = default)
    {
        var input = new { application, compliance };
        var (output, usedAi, message) = await AiClient.TryGetJsonAsync<RiskAssessmentResult>(RiskAssessmentPromptBuilder.Build(input), cancellationToken);
        output ??= LoanRiskCalculator.Calculate(application);
        return new AgentResult<RiskAssessmentResult>(output, usedAi, message, usedAi ? [] : [message]);
    }
}
