namespace TravelTorismPlatform.Models
{
    public class PaymentMethod : MainEntity
    {
        public string VisaNumber { get; set; }
        public string Code { get; set; }
        public DateTime ExpireDate { get; set; }
        public float Balance { get; set; }
    }
}
