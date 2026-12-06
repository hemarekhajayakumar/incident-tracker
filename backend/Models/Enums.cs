namespace IncidentTracker.Api.Models;

public enum Role
{
    Admin,
    Developer
}

public enum Severity
{
    Low, 
    Medium,
    High,
    Critical
}

public enum IncidentStatus
{
    New,
    Triaged,
    InProgress,
    Resolved
}