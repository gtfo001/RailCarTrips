namespace RailCarTrips.Shared.Dtos
{
    public class TripDto
    {
        public int Id { get; set; }
        public string EquipmentId { get; set; } = default!;
        public string OriginCity { get; set; } = default!;
        public string DestinationCity { get; set; } = default!;
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public double TotalTripHours { get; set; }
    }
}
