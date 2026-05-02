using LoanApproval.Application.Interfaces;
using LoanApproval.Domain.Entities;

namespace LoanApproval.Infrastructure.Repositories;

public sealed class InMemoryLoanApplicationRepository : ILoanApplicationRepository
{
    private readonly List<LoanApplication> _applications = SeedLoanApplications.Create();
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<IReadOnlyList<LoanApplication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return _applications.OrderByDescending(x => x.CreatedOn).ToList(); }
        finally { _gate.Release(); }
    }

    public async Task<LoanApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return _applications.FirstOrDefault(x => x.LoanApplicationId == id); }
        finally { _gate.Release(); }
    }

    public async Task AddAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { _applications.Add(application); }
        finally { _gate.Release(); }
    }

    public async Task UpdateAsync(LoanApplication application, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var index = _applications.FindIndex(x => x.LoanApplicationId == application.LoanApplicationId);
            if (index >= 0) _applications[index] = application;
        }
        finally { _gate.Release(); }
    }
}

public sealed class InMemoryAuditTrailRepository : IAuditTrailRepository
{
    private readonly List<AuditTrailEntry> _entries = [];
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task AddAsync(AuditTrailEntry entry, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { _entries.Add(entry); }
        finally { _gate.Release(); }
    }

    public async Task<IReadOnlyList<AuditTrailEntry>> GetByLoanApplicationIdAsync(Guid loanApplicationId, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return _entries.Where(x => x.LoanApplicationId == loanApplicationId).OrderBy(x => x.Timestamp).ToList(); }
        finally { _gate.Release(); }
    }
}
