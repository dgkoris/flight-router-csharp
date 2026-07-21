using FlightRouter.Models;
using FlightRouter.Services;
using System.Collections.Generic;
using System.Linq;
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

        public MainWindow()
        {
            InitializeComponent();

            JsonLoader loader = new JsonLoader();

            routes = loader.LoadRoutes("Data/Routes.json");
            flights = loader.LoadFlights("Data/Flights.json");

            pathFinder = new PathFinder(routes);
        }

        private void FindPaths_Click(object sender, RoutedEventArgs e)
        {
            string origin = originTextBox.Text = originTextBox.Text.Trim().ToUpper();
            string destination = destinationTextBox.Text = destinationTextBox.Text.Trim().ToUpper();

            pathsListBox.Items.Clear();
            summaryTextBlock.Text = string.Empty;

            Title = "Flight Router";

            if (string.IsNullOrWhiteSpace(origin) ||
                string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show(
                    "Please enter an origin and destination.",
                    "Missing input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (origin == destination)
            {
                MessageBox.Show(
                    "Origin and destination must be different.",
                    "Invalid input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            List<List<Route>> paths = pathFinder.FindAllPaths(origin, destination);

            Title = $"Flight Router: {origin} -> {destination}";

            if (paths.Count > 0)
            {
                foreach (List<Route> path in paths)
                {
                    string pathText =
                        string.Join(" -> ", path.Select(route => route.From))
                        + " -> "
                        + path.Last().To;

                    pathsListBox.Items.Add(pathText);
                }

                summaryTextBlock.Text =
                    $"Found {paths.Count} paths from {origin} to {destination}.";
            }
            else
            {
                summaryTextBlock.Text =
                    $"No path exists from {origin} to {destination}.";
            }
        }
    }
}
