using LoanApproval.Domain.Enums;

namespace LoanApproval.Domain.Entities;

public sealed class LoanApplication
{
    public Guid LoanApplicationId { get; set; } = Guid.NewGuid();
    public Guid ApplicantId { get; set; }
    public Applicant Applicant { get; set; } = new();
    public LoanType LoanType { get; set; } = LoanType.HomeLoan;
    public decimal RequestedLoanAmount { get; set; }
    public decimal PropertyValue { get; set; }
    public decimal DownPaymentAmount { get; set; }
    public int LoanTermYears { get; set; } = 20;
    public decimal InterestRate { get; set; } = 8.5m;
    public string Purpose { get; set; } = "";
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedOn { get; set; } = DateTimeOffset.UtcNow;
}
