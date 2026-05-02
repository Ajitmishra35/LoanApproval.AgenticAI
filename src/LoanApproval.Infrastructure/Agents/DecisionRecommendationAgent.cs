using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Application.Prompts;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Services;
using LoanApproval.Infrastructure.AI;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Agents;

public sealed class DecisionRecommendationAgent : AgentBase, IDecisionRecommendationAgent
{
    public DecisionRecommendationAgent(IEnterpriseAiClient aiClient, ILogger<DecisionRecommendationAgent> logger) : base(aiClient, logger) { }
    public override string Name => "DecisionRecommendationAgent";

    public async Task<AgentResult<DecisionRecommendation>> RecommendAsync(ApplicantProfileAnalysis profile, ComplianceAssessment compliance, RiskAssessmentResult risk, CancellationToken cancellationToken = default)
    {
        var input = new { profile, compliance, risk };
        var (output, usedAi, message) = await AiClient.TryGetJsonAsync<DecisionRecommendation>(DecisionRecommendationPromptBuilder.Build(input), cancellationToken);
        output ??= DecisionRulesEngine.Recommend(compliance, risk);
        return new AgentResult<DecisionRecommendation>(output, usedAi, message, usedAi ? [] : [message]);
    }
}
