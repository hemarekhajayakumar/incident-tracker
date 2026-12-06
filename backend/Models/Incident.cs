namespace IncidentTracker.Api.Models;

public class Incident
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Severity Severity { get; set; } = Severity.Low;
    public IncidentStatus Status { get; set; } = IncidentStatus.New;
    public string? SourceSystem { get; set; }
    public string? BusinessUnit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; } //Nullable by default

    public int CreatedById { get; set; }  // required: every incident has a creator
    public User? CreatedBy { get; set; }
    public int? AssignedToId { get; set; } // Nullable foreign key
    public User? AssignedTo { get; set; }

    public List<Comment> Comments { get; set; } = new();
}
