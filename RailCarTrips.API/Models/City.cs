namespace RailCarTrips.API.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string TimeZoneId { get; set; } = default!;
    }
}
