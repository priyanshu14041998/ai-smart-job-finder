namespace JobFinder.Domain.Enums;

// All enums are stored as strings, so members can be reordered but must not be renamed without a migration.

public enum ResumeStatus { Uploaded, TextExtracted, Analyzed, Failed }

public enum SkillCategory { Other, Language, Frontend, Backend, Database, Framework, Cloud, Tool, Soft }

public enum SkillSource { Resume, Manual }

public enum CompanyCategoryType { Size, BusinessModel }

public enum JobSourceType { Manual, Api, SearchLink, CompanyPortal, Aggregator }

public enum EmploymentType { FullTime, PartTime, Contract, Internship }

public enum WorkMode { OnSite, Hybrid, Remote }

public enum ApplicationStatus { Applied, Interviewing, Offered, Rejected, Withdrawn }

public enum CustomizedResumeStatus { Draft, AwaitingConfirmation, Final }

public enum AiMessageRole { System, User, Assistant }

public enum AiConversationPurpose { ResumeAnalysis, ResumeCustomization, InterviewPreparation, General }
