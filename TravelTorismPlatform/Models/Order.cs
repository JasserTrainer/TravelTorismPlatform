namespace TravelTorismPlatform.Models
{
    public class Order : MainEntity
    {
        public string Title { get; set; }
        public string? Note { get; set; } 
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public float? TotalPrice { get; set; }
        public DateTime? TripDate { get; set; }
        public DateTime? CompletDate { get; set; }
        public int CustomerId { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsComplete { get; set; }
        public bool? IsPaid { get; set; }
        public bool? IsCheckedOut { get; set; }
        public int? PaymentMethodId { get; set; }
    }
}
