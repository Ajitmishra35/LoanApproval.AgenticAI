namespace LoanApproval.Infrastructure.AI;

public sealed class AzureOpenAiOptions
{
    public string Endpoint { get; set; } = "";
    public string DeploymentName { get; set; } = "gpt-4o-mini";
    public string ApiVersion { get; set; } = "2025-04-01-preview";
    public string ApiKey { get; set; } = "";
}
