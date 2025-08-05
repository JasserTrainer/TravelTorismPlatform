namespace TravelTorismPlatform.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CreatedDate { get; set; }
        public string CompletedDate { get; set; }
        public string TripDate { get; set; }
        public float TotalPrice { get; set; }
        public string Status { get; set; }  
        public bool? IsApproved { get; set; }
    }
}
