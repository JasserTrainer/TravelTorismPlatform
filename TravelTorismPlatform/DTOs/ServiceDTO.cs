namespace TravelTorismPlatform.DTOs
{
    public class TripDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public float Price { get; set; }
        public string Unit { get; set; }
        public string Category { get; set; }
        public string Time { get; set; }
    }
}
