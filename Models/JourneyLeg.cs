namespace FlightRouter.Models
{
    public class JourneyLeg
    {
        public Route Route { get; set; }

        public Flight Flight { get; set; }

        public int DepartureTime { get; set; }

        public int ArrivalTime { get; set; }
    }
}
