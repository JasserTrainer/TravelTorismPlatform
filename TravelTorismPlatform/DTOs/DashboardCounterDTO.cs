namespace TravelTorismPlatform.DTOs
{
    public class DashboardCounterDTO
    {
        public int UserCount { get; set; }
        public int TripCount { get; set; }
        public int OrderCompleted { get; set; }
        public int CategoriesCount { get; set; }
        public int ProvidedTripCount { get; set; }
        public int EmployeeCount { get; set; }
        public int Testimonails { get; set; } = 0;
    }
}
