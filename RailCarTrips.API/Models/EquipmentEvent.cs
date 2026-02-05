namespace RailCarTrips.API.Models
{
    public class EquipmentEvent
    {
        public int Id { get; set; }
        public string EquipmentId { get; set; } = default!;
        public string EventCode { get; set; } = default!; // W, Z, A, D, etc.
        public DateTime EventLocalTime { get; set; } 
        public DateTime EventUtcTime { get; set; }
        public int CityId { get; set; }
        public City City { get; set; } = default!;
        public int? TripId { get; set; }
        public Trip? Trip { get; set; }

    }
}
