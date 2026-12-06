namespace IncidentTracker.Api.Models;

public class Comment
{
    public int Id { get;set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int IncidentId { get; set; }
    public Incident? Incident { get; set; }

    public int AuthorId { get; set; }
    public User? Author {get; set; }
}