using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FlightRouter.Models;
using FlightRouter.Services;

namespace FlightRouter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<Route> routes;
        private readonly List<Flight> flights;

        public MainWindow()
        {
            InitializeComponent();

            JsonLoader loader = new JsonLoader();

            routes = loader.LoadRoutes("Data/Routes.json");
            flights = loader.LoadFlights("Data/Flights.json");
        }
    }
}
