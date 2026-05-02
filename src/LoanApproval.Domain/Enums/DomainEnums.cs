namespace LoanApproval.Domain.Enums;

public enum LoanType { PersonalLoan, HomeLoan, Mortgage }
public enum ApplicationStatus { Draft, Submitted, AIReviewInProgress, RecommendedApproval, RecommendedRejection, ManualReviewRequired, HumanApproved, HumanRejected }
public enum RecommendationType { Approve, Reject, ManualReview }
public enum RiskLevel { Low, Medium, High }
public enum ComplianceStatus { Passed, Failed, ManualReviewRequired }
public enum EmploymentType { Salaried, SelfEmployed, Contract, Retired, Other }
public enum AuditSeverity { Info, Warning, Error }
