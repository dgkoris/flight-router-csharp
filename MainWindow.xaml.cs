using FlightRouter.Models;
using FlightRouter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace FlightRouter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<Route> routes;
        private readonly List<Flight> flights;
        private readonly PathFinder pathFinder;
        private readonly JourneyBuilder journeyBuilder;

        public MainWindow()
        {
            InitializeComponent();

            JsonLoader loader = new JsonLoader();

            routes = loader.LoadRoutes("Data/Routes.json");
            flights = loader.LoadFlights("Data/Flights.json");

            pathFinder = new PathFinder(routes);
            journeyBuilder = new JourneyBuilder(flights);
        }

        private void FindPaths_Click(object sender, RoutedEventArgs e)
        {
            string origin;
            string destination;

            if (!TryGetLocations(out origin, out destination))
            {
                return;
            }

            ResetResults(origin, destination);

            List<List<Route>> paths =
                pathFinder.FindAllPaths(origin, destination);

            if (paths.Count == 0)
            {
                summaryTextBlock.Text =
                    $"No path exists from {origin} to {destination}.";

                return;
            }

            foreach (List<Route> path in paths)
            {
                string pathText =
                    string.Join(" -> ", path.Select(route => route.From))
                    + " -> "
                    + path.Last().To;

                int flights = path.Count;
                int connections = flights - 1;

                resultsListBox.Items.Add(
                    $"{pathText} | Flights: {flights} | Connections: {connections}");
            }

            summaryTextBlock.Text =
                $"Found {paths.Count} paths from {origin} to {destination}.";
        }

        private void FindCheapest_Click(object sender, RoutedEventArgs e)
        {
            string origin;
            string destination;

            if (!TryGetLocations(out origin, out destination))
            {
                return;
            }

            int minimumDepartureTime;

            try
            {
                minimumDepartureTextBox.Text =
                    minimumDepartureTextBox.Text.Trim();

                minimumDepartureTime =
                    DepartureTimeParser.Parse(
                        minimumDepartureTextBox.Text);
            }
            catch (FormatException exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Invalid departure time",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ResetResults(origin, destination);

            List<List<Route>> paths =
                pathFinder.FindAllPaths(origin, destination);

            List<Journey> journeys =
                journeyBuilder.BuildJourneys(
                    paths,
                    minimumDepartureTime);

            if (journeys.Count == 0)
            {
                summaryTextBlock.Text =
                    $"No valid journeys exist from {origin} to {destination}.";

                return;
            }

            foreach (Journey journey in journeys)
            {
                resultsListBox.Items.Add(FormatJourney(journey));
            }

            summaryTextBlock.Text =
                $"Found {journeys.Count} valid journeys, ordered by price.";
        }

        private void FindShortest_Click(object sender, RoutedEventArgs e)
        {
            string origin;
            string destination;

            if (!TryGetLocations(out origin, out destination))
            {
                return;
            }

            int minimumDepartureTime;

            try
            {
                minimumDepartureTextBox.Text =
                    minimumDepartureTextBox.Text.Trim();

                minimumDepartureTime =
                    DepartureTimeParser.Parse(
                        minimumDepartureTextBox.Text);
            }
            catch (FormatException exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Invalid departure time",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ResetResults(origin, destination);

            List<List<Route>> paths =
                pathFinder.FindAllPaths(origin, destination);

            List<Journey> journeys =
                journeyBuilder.BuildJourneys(
                    paths,
                    minimumDepartureTime)
                .OrderBy(journey => journey.TotalDuration)
                .ThenBy(journey => journey.TotalPrice)
                .ToList();

            if (journeys.Count == 0)
            {
                summaryTextBlock.Text =
                    $"No valid journeys exist from {origin} to {destination}.";

                return;
            }

            foreach (Journey journey in journeys)
            {
                resultsListBox.Items.Add(FormatJourney(journey));
            }

            summaryTextBlock.Text =
                $"Found {journeys.Count} valid journeys, ordered by duration.";
        }

        private void ClearResults()
        {
            resultsListBox.Items.Clear();
            summaryTextBlock.Text = string.Empty;
            Title = "Flight Router";
        }

        private bool TryGetLocations(
            out string origin,
            out string destination)
        {
            ClearResults();

            origin = originTextBox.Text = originTextBox.Text.Trim().ToUpper();
            destination = destinationTextBox.Text = destinationTextBox.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(origin) ||
                string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show(
                    "Please enter an origin and destination.",
                    "Missing input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (origin == destination)
            {
                MessageBox.Show(
                    "Origin and destination must be different.",
                    "Invalid input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            return true;
        }

        private void ResetResults(
            string origin,
            string destination)
        {
            resultsListBox.Items.Clear();
            summaryTextBlock.Text = string.Empty;

            Title = $"Flight Router: {origin} -> {destination}";
        }

        private string FormatJourney(Journey journey)
        {
            StringBuilder result = new StringBuilder();

            for (int index = 0; index < journey.Legs.Count; index++)
            {
                JourneyLeg leg = journey.Legs[index];

                if (index > 0)
                {
                    result.Append(" | ");
                }

                result.Append(
                    $"{leg.Route.From}->{leg.Route.To} "
                    + $"({leg.Flight.Provider}, "
                    + $"£{leg.Flight.Price}, "
                    + $"{FormatTime(leg.DepartureTime)}-"
                    + $"{FormatTime(leg.ArrivalTime)})");
            }

            result.Append(
                $" | Total: £{journey.TotalPrice}"
                + $" | Duration: {journey.TotalDuration} hours");

            return result.ToString();
        }

        private string FormatTime(int totalHours)
        {
            int days = totalHours / 24;
            int hours = totalHours % 24;

            return $"+{days}d {hours}h";
        }
    }
}
