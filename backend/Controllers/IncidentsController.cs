using IncidentTracker.Api.Data;
using IncidentTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Api.Controllers;

[ApiController]
[Route("api/incidents")]
[Authorize]
public class IncidentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public IncidentsController(AppDbContext db)
    {
        _db = db;       // blank B: dependency injection!
    }

      // GET /api/incidents?status=New&severity=High&page=1&pageSize=20
      [HttpGet]
      public async Task<List<Incident>> GetAll(IncidentStatus? status, Severity? severity, int page = 1, int pageSize = 20)
      {
        IQueryable<Incident> query = _db.Incidents;

        if(status != null)
        query = query.Where(incident => incident.Status == status);

        if(severity != null)
        query = query.Where(incident => incident.Severity == severity);

        return await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page-1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
      }

}