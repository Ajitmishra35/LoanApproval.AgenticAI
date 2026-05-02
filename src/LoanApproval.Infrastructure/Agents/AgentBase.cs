using System.Text.Json;
using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Infrastructure.AI;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Infrastructure.Agents;

public abstract class AgentBase : ILoanApprovalAgent
{
    protected readonly IEnterpriseAiClient AiClient;
    protected readonly ILogger Logger;

    protected AgentBase(IEnterpriseAiClient aiClient, ILogger logger)
    {
        AiClient = aiClient;
        Logger = logger;
    }

    public abstract string Name { get; }

    public virtual async Task<AgentResult<TOutput>> ExecuteAsync<TInput, TOutput>(TInput input, CancellationToken cancellationToken = default)
    {
        var prompt = JsonSerializer.Serialize(input, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var (output, usedAi, message) = await AiClient.TryGetJsonAsync<TOutput>(prompt, cancellationToken);
        if (output is null) throw new InvalidOperationException($"{Name} could not produce {typeof(TOutput).Name}.");
        return new AgentResult<TOutput>(output, usedAi, message, []);
    }
}
