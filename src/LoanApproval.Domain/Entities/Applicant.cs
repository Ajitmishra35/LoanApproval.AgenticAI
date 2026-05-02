using LoanApproval.Domain.Enums;

namespace LoanApproval.Domain.Entities;

public sealed class Applicant
{
    public Guid ApplicantId { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-30));
    public EmploymentType EmploymentType { get; set; } = EmploymentType.Salaried;
    public string EmployerName { get; set; } = "";
    public int EmploymentDurationMonths { get; set; }
    public decimal MonthlyIncome { get; set; }
    public decimal ExistingMonthlyEmi { get; set; }
    public int CreditScore { get; set; }
    public bool HasKycDocument { get; set; }
    public bool HasIncomeProof { get; set; }
    public bool HasBankStatement { get; set; }
    public bool HasTaxReturn { get; set; }
    public bool WatchlistHit { get; set; }
}
