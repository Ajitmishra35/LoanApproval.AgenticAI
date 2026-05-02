using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;
using LoanApproval.Domain.Services;

namespace LoanApproval.Tests;

public sealed class RuleEngineTests
{
    [Fact]
    public void CalculatesDebtToIncomeRatio()
    {
        var app = BuildApplication(income: 100000, emi: 40000, loan: 5000000, property: 7000000);
        var result = LoanRiskCalculator.Calculate(app);
        Assert.Equal(40, result.DebtToIncomeRatio);
    }

    [Fact]
    public void CalculatesLoanToValueRatio()
    {
        var app = BuildApplication(income: 100000, emi: 30000, loan: 8000000, property: 10000000);
        var result = LoanRiskCalculator.Calculate(app);
        Assert.Equal(80, result.LoanToValueRatio);
    }

    [Fact]
    public void ScoresHighRiskApplication()
    {
        var app = BuildApplication(income: 70000, emi: 50000, credit: 610, months: 8, loan: 6000000, property: 6200000, incomeProof: false, watchlist: true);
        var result = LoanRiskCalculator.Calculate(app);
        Assert.Equal(RiskLevel.High, result.RiskLevel);
        Assert.True(result.OverallRiskScore >= 61);
    }

    [Fact]
    public void FlagsComplianceManualReviewForMissingDocument()
    {
        var app = BuildApplication(taxReturn: false);
        var result = ComplianceRuleEvaluator.Evaluate(app);
        Assert.Equal(ComplianceStatus.ManualReviewRequired, result.ComplianceStatus);
        Assert.Contains(result.ManualReviewRules, rule => rule.Contains("tax", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void RecommendsApprovalForLowRiskCompliantApplication()
    {
        var app = BuildApplication(income: 180000, emi: 35000, credit: 780, months: 60, loan: 5000000, property: 7500000);
        var compliance = ComplianceRuleEvaluator.Evaluate(app);
        var risk = LoanRiskCalculator.Calculate(app);
        var decision = DecisionRulesEngine.Recommend(compliance, risk);
        Assert.Equal(RecommendationType.Approve, decision.RecommendationType);
    }

    private static LoanApplication BuildApplication(
        decimal income = 120000,
        decimal emi = 30000,
        int credit = 720,
        int months = 36,
        decimal loan = 4000000,
        decimal property = 6000000,
        bool kyc = true,
        bool incomeProof = true,
        bool bank = true,
        bool taxReturn = true,
        bool watchlist = false)
    {
        var applicant = new Applicant
        {
            FullName = "Test Applicant",
            MonthlyIncome = income,
            ExistingMonthlyEmi = emi,
            CreditScore = credit,
            EmploymentDurationMonths = months,
            HasKycDocument = kyc,
            HasIncomeProof = incomeProof,
            HasBankStatement = bank,
            HasTaxReturn = taxReturn,
            WatchlistHit = watchlist
        };
        return new LoanApplication
        {
            Applicant = applicant,
            ApplicantId = applicant.ApplicantId,
            RequestedLoanAmount = loan,
            PropertyValue = property,
            DownPaymentAmount = Math.Max(0, property - loan)
        };
    }
}
