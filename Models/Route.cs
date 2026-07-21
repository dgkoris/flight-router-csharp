using Newtonsoft.Json;

namespace FlightRouter.Models
{
    public class Route
    {
        [JsonProperty("route_id")]
        public string RouteId { get; set; }

        [JsonProperty("from")]
        public string From { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("duration")]
        public int Duration { get; set; }
    }
}
