# AI Agent for Loan and Mortgage Approval

Production-ready enterprise prototype showing how AI agents can assist loan underwriters with applicant analysis, compliance checks, risk scoring, recommendation explainability, and audit evidence while humans keep final authority.

## Stack

- .NET 10
- Blazor Web App with interactive server components
- Clean Architecture style projects
- Domain-driven layering with repository, service, and agent orchestration patterns
- Microsoft.Extensions.AI abstraction
- Microsoft Agent Framework package reference for agent-oriented architecture
- Azure OpenAI / Azure AI Foundry configuration with Azure CLI credential fallback
- In-memory repositories designed for later Azure SQL or Cosmos DB replacement

## Solution Structure

```text
src/
  LoanApproval.Domain          Entities, enums, deterministic rules
  LoanApproval.Application     DTOs, interfaces, agent contracts, prompts
  LoanApproval.Infrastructure  In-memory repositories, Azure OpenAI client, agents, services
  LoanApproval.Blazor          Enterprise UI
tests/
  LoanApproval.Tests           Unit tests for risk, compliance, and decision rules
```

## Prerequisites

- .NET 10 SDK
- Azure CLI
- Azure subscription
- Azure AI Foundry or Azure OpenAI deployment

## Local Setup

1. Sign in to Azure:

   ```powershell
   az login
   az account set --subscription "<subscription-id>"
   ```

2. Update `src/LoanApproval.Blazor/appsettings.Development.json`:

   ```json
   {
     "AzureOpenAI": {
      "Endpoint": "https://YOUR-AZURE-OPENAI-RESOURCE.openai.azure.com/",
      "DeploymentName": "gpt-4o-mini",
      "ApiVersion": "2025-04-01-preview",
      "ApiKey": ""
     },
     "UseAzureCliCredential": true
   }
   ```

   If `ApiKey` is blank, the app uses `DefaultAzureCredential`, which works with Azure CLI after `az login`.

3. Restore, build, and run:

   ```powershell
   dotnet restore
   dotnet build
   dotnet run --project src/LoanApproval.Blazor
   ```

4. Open the displayed local URL and use the seeded applications or create a new one.

## Azure OpenAI Deployment

In Azure AI Foundry or the Azure portal, create an Azure OpenAI resource, deploy a chat model such as `gpt-4o-mini`, and copy the endpoint plus deployment name into `appsettings.Development.json`. Do not commit API keys.

## Demo Notes

Seeded applications:

- Priya Sharma: low risk, expected approval recommendation
- Rahul Mehta: medium risk, expected manual review
- Sameer Khan: high risk with watchlist hit, expected rejection or escalation recommendation

If Azure OpenAI is not configured or unavailable, the app displays:

```text
AI service unavailable. Rule-based evaluation used.
```

The deterministic rules keep the demo reliable and testable.

## Human-in-the-Loop

The AI workflow produces only recommendations. The details page provides explicit human actions: approve, reject, or send to manual review. Audit entries capture each agent step and any human decision state.
