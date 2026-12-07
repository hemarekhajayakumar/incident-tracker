using IncidentTracker.Api.Data;
using IncidentTracker.Api.Dtos;
using IncidentTracker.Api.Models;
using IncidentTracker.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        // 1. Is this email already taken?
        if (await _db.Users.AnyAsync(u => u.Email == email))          // blank A
            return Conflict(new { message = "This email is already registered." });

        // 2. Create the user. Never store the plain password!
        var user = new User { Name = request.Name.Trim(), Email = email };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);  // blank B

        _db.Users.Add(user);
        await _db.SaveChangesAsync();                                              // blank C: save to the database

        return new AuthResponse(_tokens.CreateToken(user), user.Name, user.Email, user.Role.ToString());
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Same message for "no such user" and "wrong password". Why? 🤔
        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)                    // blank D
            return Unauthorized(new { message = "Wrong email or password." }); // blank E: which status? 401!

        return new AuthResponse(_tokens.CreateToken(user), user.Name, user.Email, user.Role.ToString());   // blank F
    }
}  