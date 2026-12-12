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

    private readonly Vec2 _1 = new(47, 30);
    private readonly Vec2 _2 = new(29, 59);
    private readonly Vec2 _3 = new(56, 35);

    private record Light(int Id, int[] Connections);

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

    private bool GridMatches(Vec2 pos1, Vec2 pos2, Vec2 pos3)
    {
        Vec2 _1_to_2 = _1 - _2;
        Vec2 _1_to_3 = _1 - _3;
        Vec2 _2_to_3 = _2 - _3;

        Vec2 p1_to_p2 = pos1 - pos2;
        Vec2 p1_to_p3 = pos1 - pos3;
        Vec2 p2_to_p3 = pos2 - pos3;

        return _1_to_2.Equals(p1_to_p2) && _1_to_3.Equals(p1_to_p3) && _2_to_3.Equals(p2_to_p3);
    }

    private bool RotateCoords(int max, ref Vec2 pos1, ref Vec2 pos2, ref Vec2 pos3, ref Vec2 target)
    {
        // rotate cw
        // [x, y] -> [MAX - 1 - y, x]
        pos1 = new(max - 1 - pos1.Y, pos1.X);
        pos2 = new(max - 1 - pos2.Y, pos2.X);
        pos3 = new(max - 1 - pos3.Y, pos3.X);
        target = new(max - 1 - target.Y, target.X);
        return GridMatches(pos1, pos2, pos3);
    }

    private bool RotateAllCoords(int max, ref Vec2 pos1, ref Vec2 pos2, ref Vec2 pos3, ref Vec2 target)
    {
        for (int i = 0; i < 4; ++i)
        {
            if (RotateCoords(max, ref pos1, ref pos2, ref pos3, ref target))
            {
                return true;
            }
        }

        return false;
    }

    private static void FlipCoords(int max, bool horizontal, ref Vec2 pos1, ref Vec2 pos2, ref Vec2 pos3, ref Vec2 target)
    {
        if (horizontal)
        {
            pos1 = new(pos1.X, max - 1 - pos1.Y);
            pos2 = new(pos2.X, max - 1 - pos2.Y);
            pos3 = new(pos3.X, max - 1 - pos3.Y);
            target = new(target.X, max - 1 - target.Y);
        }
        else
        {
            pos1 = new(max - 1 - pos1.X, pos1.Y);
            pos2 = new(max - 1 - pos2.X, pos2.Y);
            pos3 = new(max - 1 - pos3.X, pos3.Y);
            target = new(max - 1 - target.X, target.Y);
        }
    }

    private Vec2 FindTarget(ref Grid2<int> grid)
    {
        // get initial positions
        Vec2 pos1 = new(), pos2 = new(), pos3 = new(), target = new();
        foreach (Vec2 vec2 in grid)
        {
            if (grid[vec2] == 1)
            {
                pos1 = vec2;
            }
            else if (grid[vec2] == 2)
            {
                pos2 = vec2;
            }
            else if (grid[vec2] == 3)
            {
                pos3 = vec2;
            }
            else if (grid[vec2] == 2026)
            {
                target = vec2;
            }
        }

        if (!RotateAllCoords(grid.MaxCol, ref pos1, ref pos2, ref pos3, ref target))
        {
            FlipCoords(grid.MaxCol, false, ref pos1, ref pos2, ref pos3, ref target);
            if (!RotateAllCoords(grid.MaxCol, ref pos1, ref pos2, ref pos3, ref target))
            {
                FlipCoords(grid.MaxCol, true, ref pos1, ref pos2, ref pos3, ref target);
                if (!RotateAllCoords(grid.MaxCol, ref pos1, ref pos2, ref pos3, ref target))
                {
                    FlipCoords(grid.MaxCol, false, ref pos1, ref pos2, ref pos3, ref target);
                    RotateAllCoords(grid.MaxCol, ref pos1, ref pos2, ref pos3, ref target);
                }
            }
        }

        Vec2 finalDiff = _1 - pos1;
        return target + finalDiff;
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
        Day06InputProvider lightInputProvider = new(stringInputProvider);
        IEnumerable<Light> lights = lightInputProvider.GetInput();
        GetLightConnections(lights, out Dictionary<int, HashSet<int>> connections);
        BuildGrid(connections, out Grid2<int> grid);
        Vec2 target = FindTarget(ref grid);
        return $"{target.X},{target.Y}";
    }
}