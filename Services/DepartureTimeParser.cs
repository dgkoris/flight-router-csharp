using System;
using System.Text.RegularExpressions;

namespace FlightRouter.Services
{
    public static class DepartureTimeParser
    {
        private static readonly Regex DeparturePattern =
            new Regex(
                @"^\+(?<days>\d+)\s+day\s+(?<hours>\d+)\s+hour$",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static int Parse(string departure)
        {
            if (string.IsNullOrWhiteSpace(departure))
            {
                throw new FormatException("Departure time cannot be empty.");
            }

            Match match = DeparturePattern.Match(departure.Trim());

            if (!match.Success)
            {
                throw new FormatException($"Invalid departure time format: {departure}");
            }

            int days = int.Parse(match.Groups["days"].Value);
            int hours = int.Parse(match.Groups["hours"].Value);

            return days * 24 + hours;
        }
    }
}
