using System.ComponentModel.DataAnnotations;

namespace IncidentTracker.Api.Dtos;

// What the browser sends to register
public class RegisterRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]                          // blank A: an attribute that checks the email format
    public string Email { get; set; } = "";

    [Required, MinLength(6)]               // blank B: a sensible minimum password length
    public string Password { get; set; } = "";
}

// What the browser sends to log in
public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";    // blank C
}

// What the API sends back after register or login
public record AuthResponse(string Token, string Name, string Email, string Role);   // blank D