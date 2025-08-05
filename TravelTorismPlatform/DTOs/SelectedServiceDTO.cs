namespace TravelTorismPlatform.DTOs
{
    public class SelectedTripDTO
    {
        public int Id { get; set; } 
        public string TripName { get; set; }
        public string Note { get; set; }
        public string Unit { get; set; }
        public float  Price { get; set; }
        public string EmployeeName { get; set; }
        public string LastModificationDate { get; set; }
    }
}
