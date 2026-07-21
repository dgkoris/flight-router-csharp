namespace FlightRouter.Models
{
    public class Flight
    {
        public int FlightId { get; set; }
        public string Route { get; set; }
        public string Provider { get; set; }
        public decimal Price { get; set; }
        public string Departure { get; set; }
    }
}
