using LoanApproval.Application.Interfaces;
using LoanApproval.Infrastructure.AI;
using LoanApproval.Infrastructure.Agents;
using LoanApproval.Infrastructure.Repositories;
using LoanApproval.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LoanApproval.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLoanApprovalInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AzureOpenAiOptions>(configuration.GetSection("AzureOpenAI"));
        services.AddHttpClient(nameof(EnterpriseAiClient));
        services.AddSingleton<IEnterpriseAiClient, EnterpriseAiClient>();
        services.AddSingleton<ILoanApplicationRepository, InMemoryLoanApplicationRepository>();
        services.AddSingleton<IAuditTrailRepository, InMemoryAuditTrailRepository>();
        services.AddScoped<IApplicantProfileAgent, ApplicantProfileAgent>();
        services.AddScoped<IComplianceRuleAgent, ComplianceRuleAgent>();
        services.AddScoped<IRiskAssessmentAgent, RiskAssessmentAgent>();
        services.AddScoped<IDecisionRecommendationAgent, DecisionRecommendationAgent>();
        services.AddScoped<IAuditTrailService, AuditTrailService>();
        services.AddScoped<ILoanApplicationService, LoanApplicationService>();
        services.AddScoped<ILoanApprovalOrchestrator, LoanApprovalOrchestrator>();
        return services;
    }
}
