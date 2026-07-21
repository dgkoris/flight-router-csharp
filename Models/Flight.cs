using Newtonsoft.Json;

namespace FlightRouter.Models
{
    public class Flight
    {
        [JsonProperty("flight_id")]
        public int FlightId { get; set; }

        [JsonProperty("route")]
        public string Route { get; set; }

        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("departure")]
        public string Departure { get; set; }
    }
}
