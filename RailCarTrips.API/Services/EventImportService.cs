using Microsoft.EntityFrameworkCore;
using RailCarTrips.API.Helpers;
using RailCarTrips.API.Models;
using System.Globalization;

namespace RailCarTrips.API.Services
{
    public interface IEventImportService
    {
        Task ImportAndProcessTripsAsync(Stream csvStream, CancellationToken ct = default);
    }


    public class EventImportService : IEventImportService
    {
        private readonly RailDbContext _db;
        private readonly ITimeZoneConverter _tz;

        public EventImportService(RailDbContext db, ITimeZoneConverter tz)
        {
            _db = db;
            _tz = tz;
        }

        public async Task ImportAndProcessTripsAsync(Stream csvStream, CancellationToken ct = default)
        {
            using var reader = new StreamReader(csvStream);
            string? line = await reader.ReadLineAsync(); // skip header

            var events = new List<EquipmentEvent>();

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');

                var equipmentId = parts[0].Trim();
                var eventCode = parts[1].Trim();
                var eventLocal = DateTime.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                var cityId = int.Parse(parts[3].Trim());

                var city = await _db.Cities.FindAsync(new object[] { cityId }, ct)
                           ?? throw new InvalidOperationException($"City {cityId} not found");

                var utc = _tz.ToUtc(eventLocal, city.TimeZoneId);

                // TODO: if same file is uploaded multiple times, events will duplicate. 
                //      Add some checks here to avoid duplicates.
                events.Add(new EquipmentEvent
                {
                    EquipmentId = equipmentId,
                    EventCode = eventCode,
                    EventLocalTime = eventLocal,
                    EventUtcTime = utc,
                    CityId = cityId
                });
            }

            // Save raw events
            _db.EquipmentEvents.AddRange(events);
            await _db.SaveChangesAsync(ct);

            // Process trips
            await BuildTripsAsync(ct);
        }

        private async Task BuildTripsAsync(CancellationToken ct)
        {
            // Clear existing trips if you want a full rebuild
            // (or adjust to incremental logic)
            var existingTrips = _db.Trips.Include(t => t.Events);
            _db.Trips.RemoveRange(existingTrips);
            await _db.SaveChangesAsync(ct);

            var allEvents = await _db.EquipmentEvents
                .Include(e => e.City)
                .OrderBy(e => e.EquipmentId)
                .ThenBy(e => e.EventUtcTime)
                .ToListAsync(ct);

            var grouped = allEvents.GroupBy(e => e.EquipmentId);

            var newTrips = new List<Trip>();

            foreach (var group in grouped)
            {
                Trip? currentTrip = null;
                var currentEvents = new List<EquipmentEvent>();

                foreach (var ev in group)
                {
                    if (ev.EventCode == "W") // Released -> start trip
                    {
                        // If there was an open trip without Z, you could close it here or discard.
                        currentTrip = new Trip
                        {
                            EquipmentId = ev.EquipmentId,
                            OriginCityId = ev.CityId,
                            StartUtc = ev.EventUtcTime
                        };
                        currentEvents.Clear();
                        currentEvents.Add(ev);
                    }
                    else if (ev.EventCode == "Z" && currentTrip != null) // Placed -> end trip
                    {
                        currentEvents.Add(ev);

                        currentTrip.DestinationCityId = ev.CityId;
                        currentTrip.EndUtc = ev.EventUtcTime;
                        currentTrip.TotalTripHours = (currentTrip.EndUtc - currentTrip.StartUtc).TotalHours;

                        currentTrip.Events = new List<EquipmentEvent>(currentEvents);
                        newTrips.Add(currentTrip);

                        currentTrip = null;
                        currentEvents.Clear();
                    }
                    else if (currentTrip != null)
                    {
                        // Intermediate events (A, D, etc.) inside a trip
                        currentEvents.Add(ev);
                    }
                }
            }

            _db.Trips.AddRange(newTrips);
            await _db.SaveChangesAsync(ct);
        }
    }

}
