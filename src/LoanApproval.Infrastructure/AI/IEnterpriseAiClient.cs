namespace LoanApproval.Infrastructure.AI;

public interface IEnterpriseAiClient
{
    Task<(T? Output, bool UsedAi, string Message)> TryGetJsonAsync<T>(string prompt, CancellationToken cancellationToken = default);
}
