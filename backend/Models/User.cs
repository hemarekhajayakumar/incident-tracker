namespace IncidentTracker.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    // We never store the real password, only a scrambled (hashed) version of it.
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; } = Role.Developer;

    
}