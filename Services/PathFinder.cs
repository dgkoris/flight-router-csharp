using FlightRouter.Models;
using System.Collections.Generic;
using System.Linq;

namespace FlightRouter.Services
{
    public class PathFinder
    {
        private readonly Dictionary<string, List<Route>> routesByOrigin;

        public PathFinder(List<Route> routes)
        {
            routesByOrigin = routes
                .GroupBy(route => route.From)
                .ToDictionary(group => group.Key, group => group.ToList());
        }

        public List<List<Route>> FindAllPaths(string origin, string destination)
        {
            List<List<Route>> paths = new List<List<Route>>();
            HashSet<string> visited = new HashSet<string>();
            List<Route> currentPath = new List<Route>();

            FindPaths(origin, destination, visited, currentPath, paths);

            return paths
                .OrderBy(path => path.Count)
                .ToList();
        }

        private void FindPaths(
            string current,
            string destination,
            HashSet<string> visited,
            List<Route> currentPath,
            List<List<Route>> paths)
        {
            if (current == destination)
            {
                paths.Add(new List<Route>(currentPath));
                return;
            }

            visited.Add(current);

            if (routesByOrigin.TryGetValue(current, out List<Route> availableRoutes))
            {
                foreach (Route route in availableRoutes)
                {
                    if (visited.Contains(route.To))
                    {
                        continue;
                    }

                    currentPath.Add(route);

                    FindPaths(
                        route.To,
                        destination,
                        visited,
                        currentPath,
                        paths);

                    currentPath.RemoveAt(currentPath.Count - 1);
                }
            }

            visited.Remove(current);
        }
    }
}
