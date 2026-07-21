using FlightRouter.Models;
using System.Collections.Generic;
using System.Linq;

namespace FlightRouter.Services
{
    public class JourneyBuilder
    {
        private readonly Dictionary<string, List<Flight>> flightsByRoute;

        public JourneyBuilder(List<Flight> flights)
        {
            flightsByRoute = flights
                .GroupBy(flight => flight.Route)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .OrderBy(flight =>
                            DepartureTimeParser.Parse(flight.Departure))
                        .ToList());
        }

        public List<Journey> BuildJourneys(
            List<List<Route>> paths,
            int minimumDepartureTime)
        {
            List<Journey> journeys = new List<Journey>();

            foreach (List<Route> path in paths)
            {
                BuildJourney(
                    path,
                    0,
                    minimumDepartureTime,
                    new List<JourneyLeg>(),
                    journeys);
            }

            return journeys
                .OrderBy(journey => journey.TotalPrice)
                .ToList();
        }

        private void BuildJourney(
            List<Route> path,
            int routeIndex,
            int earliestDepartureTime,
            List<JourneyLeg> currentLegs,
            List<Journey> journeys)
        {
            if (routeIndex == path.Count)
            {
                Journey journey = new Journey();

                foreach (JourneyLeg leg in currentLegs)
                {
                    journey.Legs.Add(leg);
                }

                journey.TotalPrice =
                    currentLegs.Sum(leg => leg.Flight.Price);

                journey.TotalDuration =
                    currentLegs[currentLegs.Count - 1].ArrivalTime
                    - currentLegs[0].DepartureTime;

                journeys.Add(journey);
                return;
            }

            Route route = path[routeIndex];

            if (!flightsByRoute.TryGetValue(
                route.RouteId,
                out List<Flight> availableFlights))
            {
                return;
            }

            foreach (Flight flight in availableFlights)
            {
                int departureTime =
                    DepartureTimeParser.Parse(flight.Departure);

                if (departureTime < earliestDepartureTime)
                {
                    continue;
                }

                int arrivalTime =
                    departureTime + route.Duration;

                JourneyLeg leg = new JourneyLeg
                {
                    Route = route,
                    Flight = flight,
                    DepartureTime = departureTime,
                    ArrivalTime = arrivalTime
                };

                currentLegs.Add(leg);

                BuildJourney(
                    path,
                    routeIndex + 1,
                    arrivalTime,
                    currentLegs,
                    journeys);

                currentLegs.RemoveAt(currentLegs.Count - 1);
            }
        }
    }
}
