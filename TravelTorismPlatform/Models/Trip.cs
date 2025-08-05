namespace TravelTorismPlatform.Models
{
    public class Trip : MainEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public float Price { get; set; }
        public string Unit { get; set; }
        public int CategoryId { get; set; }
    }
}
