using System.Collections.Generic;

namespace FlightRouter.Models
{
    public class Journey
    {
        public List<JourneyLeg> Legs { get; } = new List<JourneyLeg>();

        public decimal TotalPrice { get; set; }

        public int TotalDuration { get; set; }
    }
}
