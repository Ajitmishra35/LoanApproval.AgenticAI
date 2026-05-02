using LoanApproval.Application.DTOs;
using LoanApproval.Application.Interfaces;
using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;
using LoanApproval.Domain.Services;

namespace LoanApproval.Infrastructure.Services;

public sealed class LoanApplicationService : ILoanApplicationService
{
    private readonly ILoanApplicationRepository _repository;

    public LoanApplicationService(ILoanApplicationRepository repository) => _repository = repository;

    public async Task<Guid> CreateAsync(CreateLoanApplicationDto dto, CancellationToken cancellationToken = default)
    {
        var applicant = new Applicant
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            EmploymentType = dto.EmploymentType,
            EmployerName = dto.EmployerName,
            EmploymentDurationMonths = dto.EmploymentDurationMonths,
            MonthlyIncome = dto.MonthlyIncome,
            ExistingMonthlyEmi = dto.ExistingMonthlyEmi,
            CreditScore = dto.CreditScore,
            HasKycDocument = dto.HasKycDocument,
            HasIncomeProof = dto.HasIncomeProof,
            HasBankStatement = dto.HasBankStatement,
            HasTaxReturn = dto.HasTaxReturn,
            WatchlistHit = dto.WatchlistHit
        };
        var app = new LoanApplication
        {
            Applicant = applicant,
            ApplicantId = applicant.ApplicantId,
            LoanType = dto.LoanType,
            RequestedLoanAmount = dto.RequestedLoanAmount,
            PropertyValue = dto.PropertyValue,
            DownPaymentAmount = dto.DownPaymentAmount,
            LoanTermYears = dto.LoanTermYears,
            InterestRate = dto.InterestRate,
            Purpose = dto.Purpose,
            Status = ApplicationStatus.Submitted
        };
        await _repository.AddAsync(app, cancellationToken);
        return app.LoanApplicationId;
    }

    public async Task<IReadOnlyList<LoanApplicationListItemDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        var apps = await _repository.GetAllAsync(cancellationToken);
        return apps.Select(app =>
        {
            var risk = LoanRiskCalculator.Calculate(app);
            return new LoanApplicationListItemDto(app.LoanApplicationId, app.Applicant.FullName, app.LoanType, app.RequestedLoanAmount,
                app.Applicant.CreditScore, risk.DebtToIncomeRatio, risk.LoanToValueRatio, risk.RiskLevel, app.Status);
        }).ToList();
    }

    public Task<LoanApplication?> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default) => _repository.GetByIdAsync(id, cancellationToken);

    public async Task<DashboardMetricsDto> GetDashboardMetricsAsync(CancellationToken cancellationToken = default)
    {
        var apps = await _repository.GetAllAsync(cancellationToken);
        var risks = apps.Select(LoanRiskCalculator.Calculate).ToList();
        return new DashboardMetricsDto(
            apps.Count,
            apps.Count(x => x.Status is ApplicationStatus.Submitted or ApplicationStatus.AIReviewInProgress),
            apps.Count(x => x.Status == ApplicationStatus.ManualReviewRequired),
            apps.Count(x => x.Status == ApplicationStatus.RecommendedApproval),
            apps.Count(x => x.Status == ApplicationStatus.RecommendedRejection),
            risks.Count(x => x.RiskLevel == RiskLevel.High));
    }

    public async Task UpdateHumanDecisionAsync(Guid id, ApplicationStatus status, CancellationToken cancellationToken = default)
    {
        var app = await _repository.GetByIdAsync(id, cancellationToken) ?? throw new InvalidOperationException("Loan application not found.");
        app.Status = status;
        app.UpdatedOn = DateTimeOffset.UtcNow;
        await _repository.UpdateAsync(app, cancellationToken);
    }
}
