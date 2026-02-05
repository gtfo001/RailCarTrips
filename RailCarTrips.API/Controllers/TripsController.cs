using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailCarTrips.API.Services;
using RailCarTrips.Shared.Dtos;

namespace RailCarTrips.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TripsController : ControllerBase
    {
        private readonly RailDbContext _db;
        private readonly IEventImportService _importService;

        public TripsController(RailDbContext db, IEventImportService importService)
        {
            _db = db;
            _importService = importService;
        }

        [HttpPost("upload-events")]
        public async Task<IActionResult> UploadEvents(IFormFile file, CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            using var stream = file.OpenReadStream();
            await _importService.ImportAndProcessTripsAsync(stream, ct);
            return Ok();
        }

        [HttpGet]
        public async Task<IEnumerable<TripDto>> GetTrips(CancellationToken ct)
        {
            return await _db.Trips
                .Include(t => t.OriginCity)
                .Include(t => t.DestinationCity)
                .OrderBy(t => t.EquipmentId)
                .ThenBy(t => t.StartUtc)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    EquipmentId = t.EquipmentId,
                    OriginCity = t.OriginCity.Name,
                    DestinationCity = t.DestinationCity.Name,
                    StartUtc = t.StartUtc,
                    EndUtc = t.EndUtc,
                    TotalTripHours = t.TotalTripHours
                })
                .ToListAsync(ct);
        }

        [HttpGet("{id}/events")]
        public async Task<ActionResult<IEnumerable<TripEventDto>>> GetTripEvents(int id, CancellationToken ct)
        {
            var events = await _db.EquipmentEvents
                .Where(e => e.TripId == id)
                .Include(e => e.City)
                .OrderBy(e => e.EventUtcTime)
                .Select(e => new TripEventDto
                {
                    Id = e.Id,
                    EquipmentId = e.EquipmentId,
                    EventCode = e.EventCode,
                    CityName = e.City.Name,
                    EventLocalTime = e.EventLocalTime,
                    EventUtcTime = e.EventUtcTime
                })
                .ToListAsync(ct);

            if (!events.Any()) return NotFound();

            return events;
        }

    }
}





