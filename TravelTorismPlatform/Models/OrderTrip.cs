namespace TravelTorismPlatform.Models
{
    public class OrderTrip: MainEntity
    {
        public int OrderId { get; set; }
        public int TripId { get; set; }
        public string? Note { get; set; }
        public int Units { get; set; }
    }
}
