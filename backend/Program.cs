using System.Text;
using IncidentTracker.Api.Data;
using IncidentTracker.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source = incidenttracker.db"));

// Register TokenService for dependency injection
builder.Services.AddScoped<TokenService>();   // blank A: which lifetime? (one per request is fine)

// Tell ASP.NET how to check the Bearer token on every request
var jwtKey = builder.Configuration["JWT:Key"]
 ?? throw new InvalidOperationException("JWT:Key is missing. Run: dotnet user-secrets set \"Jwt:Key\" \"...\"");

 builder.Services
 .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
 .AddJwtBearer(options =>
 {
     options.TokenValidationParameters = new TokenValidationParameters
     {
        ValidateIssuerSigningKey = true,
           IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true                 // blank B: should expired tokens be rejected?
     };
 });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();  

app.UseAuthorization();

app.MapControllers();

app.Run();


