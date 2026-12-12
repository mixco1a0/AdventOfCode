using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Solutions.Y2026;

public class Day06Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 6;
    public int Year => 2026;

    private record Light(int Id, int[] Connections);

    private record DirectionalLight(int Id, int North, int East, int South, int West);

    private class Day06InputProvider(IEnumerableStringInputProvider stringInputProvider, string delimeters = ",-")
        : EnumerableObjectInputProvider<Light>(stringInputProvider)
    {
        protected readonly string _delimeters = delimeters;

        protected override Light Parse(string input)
        {
            IEnumerable<int> split = Utils.Math.Int.Split(input, _delimeters);
            return new(split.First(), [.. split.Skip(1)]);
        }
    }

    private static void GetLightConnections(IEnumerable<Light> lights, out Dictionary<int, HashSet<int>> connections)
    {
        connections = [];
        foreach (Light light in lights)
        {
            if (!connections.TryGetValue(light.Id, out HashSet<int>? value))
            {
                value = [];
                connections[light.Id] = value;
            }
            foreach (int c in light.Connections)
            {
                value.Add(c);
                if (!connections.TryGetValue(c, out HashSet<int>? value1))
                {
                    value1 = [];
                    connections[c] = value1;
                }
                value1.Add(light.Id);
            }
        }
    }

    private static void InitGrid(Dictionary<int, HashSet<int>> connections, out Grid2<int> grid, out HashSet<int> solvedLights)
    {
        int maxSize = connections.Count(l => l.Value.Count == 3) / 4 + 2;
        grid = new(maxSize);

        int start = connections.Where(l => l.Value.Count == 2).Select(l => l.Key).First();
        int east = connections[start].First();
        int south = connections[start].Last();
        connections.Remove(start);

        grid[0, 0] = start;
        grid[0, 1] = east;
        grid[1, 0] = south;

        IEnumerable<int> eastList = connections[east].Where(l => l != start);
        IEnumerable<int> southList = connections[south];
        int southEast = eastList.Intersect(southList).First();
        grid[1, 1] = southEast;

        solvedLights = [start, east, south, southEast];
    }

    private static void BuildGrid(Dictionary<int, HashSet<int>> connections, out Grid2<int> grid)
    {
        InitGrid(connections, out grid, out HashSet<int> solvedLights);

        for (int i = 2; i < grid.MaxRow; ++i)
        {
            for (int j = 0; j <= i; ++j)
            {
                // previous nodes (west or north) only have 1 more connection
                if (j == 0)
                {
                    // solve for grid[i,j]
                    int west = grid[i - 1, j];
                    int east = connections[west].First(l => !solvedLights.Contains(l));
                    grid[i, j] = east;
                    solvedLights.Add(east);

                    int north = grid[j, i - 1];
                    int south = connections[north].First(l => !solvedLights.Contains(l));
                    grid[j, i] = south;
                    solvedLights.Add(south);
                }
                // can't use just previous node, have to use two previous nodes
                else
                {
                    // solve for grid[i,j]
                    {
                        int west = grid[i - 1, j];
                        int north = grid[i, j - 1];
                        int node = connections[west].Intersect(connections[north]).First(l => !solvedLights.Contains(l));
                        grid[i, j] = node;
                        solvedLights.Add(node);
                    }

                    if (i == j)
                    {
                        continue;
                    }

                    // solve for grid[j,i]
                    {
                        int west = grid[j - 1, i];
                        int north = grid[j, i - 1];
                        int node = connections[west].Intersect(connections[north]).First(l => !solvedLights.Contains(l));
                        grid[j, i] = node;
                        solvedLights.Add(node);
                    }
                }
            }
        }
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        Day06InputProvider lightInputProvider = new(stringInputProvider);
        IEnumerable<Light> lights = lightInputProvider.GetInput();
        GetLightConnections(lights, out Dictionary<int, HashSet<int>> connections);
        BuildGrid(connections, out Grid2<int> grid);
        return grid[grid.MaxCol / 2, grid.MaxRow / 2].ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}