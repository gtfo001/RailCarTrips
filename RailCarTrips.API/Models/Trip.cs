namespace RailCarTrips.API.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public string EquipmentId { get; set; } = default!;
        public int OriginCityId { get; set; }
        public City OriginCity { get; set; } = default!;
        public int DestinationCityId { get; set; }
        public City DestinationCity { get; set; } = default!;
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public double TotalTripHours { get; set; }

        public ICollection<EquipmentEvent> Events { get; set; } = new List<EquipmentEvent>();
    }

}
