using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;

namespace LoanApproval.Infrastructure.Repositories;

public static class SeedLoanApplications
{
    public static List<LoanApplication> Create() =>
    [
        Create("Priya Sharma", "priya.sharma@example.com", 180000, 35000, 780, 60, 5000000, 7500000, true, true, true, true, false),
        Create("Rahul Mehta", "rahul.mehta@example.com", 95000, 40000, 675, 18, 4500000, 5500000, true, true, true, false, false),
        Create("Sameer Khan", "sameer.khan@example.com", 70000, 50000, 610, 8, 6000000, 6200000, true, false, true, false, true)
    ];

    private static LoanApplication Create(string name, string email, decimal income, decimal emi, int creditScore, int employmentMonths,
        decimal loanAmount, decimal propertyValue, bool kyc, bool incomeProof, bool bankStatement, bool taxReturn, bool watchlist)
    {
        var applicant = new Applicant
        {
            FullName = name,
            Email = email,
            Phone = "+91 90000 00000",
            DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-35)),
            EmploymentType = EmploymentType.Salaried,
            EmployerName = "Contoso Financial Services",
            EmploymentDurationMonths = employmentMonths,
            MonthlyIncome = income,
            ExistingMonthlyEmi = emi,
            CreditScore = creditScore,
            HasKycDocument = kyc,
            HasIncomeProof = incomeProof,
            HasBankStatement = bankStatement,
            HasTaxReturn = taxReturn,
            WatchlistHit = watchlist
        };

        return new LoanApplication
        {
            Applicant = applicant,
            ApplicantId = applicant.ApplicantId,
            LoanType = LoanType.HomeLoan,
            RequestedLoanAmount = loanAmount,
            PropertyValue = propertyValue,
            DownPaymentAmount = propertyValue - loanAmount,
            LoanTermYears = 20,
            InterestRate = 8.5m,
            Purpose = "Residential property purchase",
            Status = ApplicationStatus.Submitted
        };
    }
}
