using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IncidentTracker.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace IncidentTracker.Api.Services;

public class TokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config) => _config = config;

    public string CreateToken(User user)
    {
        // The claims: what goes inside the token's payload
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())    // blank A: the new part!
        };

        // The signature: made with your secret key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));   // blank B: the secret's name
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),           // blank C: how long should a login last?
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}