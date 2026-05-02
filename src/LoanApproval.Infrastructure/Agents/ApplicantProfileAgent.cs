using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Application.Prompts;
using LoanApproval.Domain.Entities;
using LoanApproval.Infrastructure.AI;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Agents;

public sealed class ApplicantProfileAgent : AgentBase, IApplicantProfileAgent
{
    public ApplicantProfileAgent(IEnterpriseAiClient aiClient, ILogger<ApplicantProfileAgent> logger) : base(aiClient, logger) { }
    public override string Name => "ApplicantProfileAgent";

    public async Task<AgentResult<ApplicantProfileAnalysis>> AnalyzeAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        var (output, usedAi, message) = await AiClient.TryGetJsonAsync<ApplicantProfileAnalysis>(ApplicantProfilePromptBuilder.Build(application), cancellationToken);
        output ??= BuildDeterministic(application);
        return new AgentResult<ApplicantProfileAnalysis>(output, usedAi, message, usedAi ? [] : [message]);
    }

    private static ApplicantProfileAnalysis BuildDeterministic(LoanApplication app)
    {
        var a = app.Applicant;
        var strengths = new List<string>();
        var concerns = new List<string>();
        if (a.CreditScore >= 700) strengths.Add("Strong credit profile");
        else concerns.Add("Credit score requires closer review");
        if (a.EmploymentDurationMonths >= 24) strengths.Add("Stable employment history");
        else concerns.Add("Employment tenure is below preferred threshold");
        if (a.MonthlyIncome > a.ExistingMonthlyEmi * 2.5m) strengths.Add("Income supports existing EMI burden");
        else concerns.Add("Affordability risk based on income-to-EMI relationship");
        if (!a.HasKycDocument || !a.HasIncomeProof) concerns.Add("Critical documents are missing");
        if (a.WatchlistHit) concerns.Add("Watchlist hit requires escalation");

        return new ApplicantProfileAnalysis(
            $"{a.FullName} requests {app.LoanType} funding of {app.RequestedLoanAmount:N0}. Monthly income is {a.MonthlyIncome:N0}, existing EMI is {a.ExistingMonthlyEmi:N0}, and credit score is {a.CreditScore}.",
            strengths,
            concerns,
            a.MonthlyIncome > a.ExistingMonthlyEmi * 2.5m ? "Affordable under current EMI policy." : "Affordability risk flagged.");
    }
}
