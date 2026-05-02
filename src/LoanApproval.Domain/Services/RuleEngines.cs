using LoanApproval.Domain.Entities;
using LoanApproval.Domain.Enums;

namespace LoanApproval.Domain.Services;

public static class LoanRiskCalculator
{
    public static RiskAssessmentResult Calculate(LoanApplication application)
    {
        var applicant = application.Applicant;
        var dti = applicant.MonthlyIncome <= 0 ? 100 : applicant.ExistingMonthlyEmi / applicant.MonthlyIncome * 100;
        var ltv = application.PropertyValue <= 0 ? 100 : application.RequestedLoanAmount / application.PropertyValue * 100;
        var flags = new List<string>();
        var score = 0;

        AddCredit(applicant.CreditScore, ref score, flags);
        AddRangeRisk(dti, 50, 40, 25, 15, "DTI is above 50%", "DTI is between 40% and 50%", ref score, flags);
        AddRangeRisk(ltv, 90, 80, 25, 15, "LTV is above 90%", "LTV is between 80% and 90%", ref score, flags);

        if (applicant.EmploymentDurationMonths < 12) { score += 20; flags.Add("Employment duration is under 12 months"); }
        else if (applicant.EmploymentDurationMonths < 24) { score += 10; flags.Add("Employment duration is between 12 and 24 months"); }

        if (applicant.WatchlistHit) { score += 30; flags.Add("Watchlist hit requires escalation"); }

        foreach (var missing in MissingCriticalDocuments(applicant))
        {
            score += 10;
            flags.Add($"{missing} is missing");
        }

        var affordabilityScore = applicant.MonthlyIncome > applicant.ExistingMonthlyEmi * 2.5m ? 100 : 45;
        if (affordabilityScore < 50) flags.Add("Income does not exceed EMI burden by 2.5x");

        var level = score <= 30 ? RiskLevel.Low : score <= 60 ? RiskLevel.Medium : RiskLevel.High;
        var explanation = $"DTI {dti:N1}%, LTV {ltv:N1}%, credit score {applicant.CreditScore}, employment {applicant.EmploymentDurationMonths} months. Overall risk is {level}.";
        return new RiskAssessmentResult(dti, ltv, affordabilityScore, CreditRiskScore(applicant.CreditScore), Math.Min(score, 100), level, flags, explanation);
    }

    private static void AddCredit(int creditScore, ref int score, List<string> flags)
    {
        if (creditScore < 650) { score += 25; flags.Add("Credit score below 650"); }
        else if (creditScore < 700) { score += 15; flags.Add("Credit score between 650 and 700"); }
    }

    private static void AddRangeRisk(decimal value, int high, int medium, int highScore, int mediumScore, string highFlag, string mediumFlag, ref int score, List<string> flags)
    {
        if (value > high) { score += highScore; flags.Add(highFlag); }
        else if (value > medium) { score += mediumScore; flags.Add(mediumFlag); }
    }

    private static IEnumerable<string> MissingCriticalDocuments(Applicant applicant)
    {
        if (!applicant.HasKycDocument) yield return "KYC document";
        if (!applicant.HasIncomeProof) yield return "Income proof";
        if (!applicant.HasBankStatement) yield return "Bank statement";
    }

    private static int CreditRiskScore(int creditScore) => creditScore >= 700 ? 90 : creditScore >= 650 ? 65 : 35;
}

public static class ComplianceRuleEvaluator
{
    public static ComplianceAssessment Evaluate(LoanApplication application)
    {
        var applicant = application.Applicant;
        var passed = new List<string>();
        var failed = new List<string>();
        var review = new List<string>();

        Add(applicant.HasKycDocument, "KYC document present", "Missing KYC document", review, passed);
        Add(applicant.HasIncomeProof, "Income proof present", "Missing income proof", review, passed);
        Add(applicant.HasBankStatement, "Bank statement present", "Missing bank statement", review, passed);
        Add(applicant.HasTaxReturn, "Tax return present", "Missing tax return", review, passed);

        if (applicant.WatchlistHit) failed.Add("Watchlist hit detected");
        else passed.Add("No watchlist hit");

        if (applicant.MonthlyIncome <= 0 || application.RequestedLoanAmount <= 0 || application.PropertyValue <= 0)
            review.Add("Suspicious mismatch or invalid financial values");
        else
            passed.Add("Financial values are present and positive");

        var status = failed.Count > 0 ? ComplianceStatus.Failed : review.Count > 0 ? ComplianceStatus.ManualReviewRequired : ComplianceStatus.Passed;
        var explanation = status == ComplianceStatus.Passed
            ? "All core compliance checks passed."
            : "Compliance review found items requiring underwriter attention.";
        return new ComplianceAssessment(passed, failed, review, status, explanation);
    }

    private static void Add(bool condition, string pass, string manualReview, List<string> review, List<string> passed)
    {
        if (condition) passed.Add(pass);
        else review.Add(manualReview);
    }
}

public static class DecisionRulesEngine
{
    public static DecisionRecommendation Recommend(ComplianceAssessment compliance, RiskAssessmentResult risk)
    {
        if (compliance.FailedRules.Any(rule => rule.Contains("Watchlist", StringComparison.OrdinalIgnoreCase)))
        {
            return Reject(86, "Watchlist hit detected.", "The application must be rejected or escalated under compliance policy before any credit decision is made.");
        }

        if (risk.RiskLevel == RiskLevel.Low && compliance.ComplianceStatus == ComplianceStatus.Passed)
        {
            return new DecisionRecommendation(
                RecommendationType.Approve,
                91,
                "Recommended approval subject to human underwriter confirmation.",
                "Financial ratios, credit quality, employment history, affordability, and compliance checks are within acceptable thresholds. AI is advisory only.",
                ["Prepare offer terms", "Ask underwriter to confirm final decision"],
                ["Human underwriter approval"]);
        }

        if (risk.RiskLevel == RiskLevel.High || compliance.ComplianceStatus == ComplianceStatus.Failed)
        {
            return Reject(78, "High risk or failed compliance detected.", "Risk and compliance signals exceed policy thresholds. Human review may still override according to bank policy.");
        }

        return new DecisionRecommendation(
            RecommendationType.ManualReview,
            82,
            "Manual review required.",
            "One or more financial, employment, documentation, or compliance signals require underwriter review before a final decision.",
            ["Collect missing documents", "Validate affordability", "Route to senior underwriter"],
            ["Manual underwriting decision"]);
    }

    private static DecisionRecommendation Reject(int confidence, string summary, string detail) =>
        new(RecommendationType.Reject, confidence, summary, detail,
            ["Notify underwriter", "Document adverse action reason", "Escalate if compliance policy requires"],
            ["Human rejection or escalation decision"]);
}
