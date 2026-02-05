namespace RailCarTrips.Shared.Dtos
{
    public class TripEventDto
    {
        public int Id { get; set; }
        public string EquipmentId { get; set; } = default!;
        public string EventCode { get; set; } = default!;
        public string CityName { get; set; } = default!;
        public DateTime EventLocalTime { get; set; }
        public DateTime EventUtcTime { get; set; }
    }
}
