using FlightRouter.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace FlightRouter.Services
{
    public class JsonLoader
    {
        public List<Route> LoadRoutes(string path)
        {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<Route>>(json);
        }

        public List<Flight> LoadFlights(string path)
        {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<Flight>>(json);
        }
    }
}
