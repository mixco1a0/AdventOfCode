using System;
using System.Collections.Generic;
using System.Linq;
using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Utils.Math2D;

namespace AoC.Solutions.Y2026;

using Grid = Grid2<char>;
using GridIter = Grid2Iter<char>;
using VecSet = HashSet<Vec2>;

public static class GridExentions
{
    public static void Print(this Grid grid, Vec2? min = null, Vec2? max = null, Vec2? cur = null)
    {
        min ??= new();
        max ??= new(grid.MaxCol, grid.MaxRow);
        cur ??= Grid.InvalidIndex;

        Console.WriteLine($"| Grid {grid.MaxCol}x{grid.MaxRow}");
        for (int y = min.Y; y < max.Y; ++y)
        {
            string row = string.Empty;
            for (int x = min.X; x < max.X; ++x)
            {
                if (cur.X == x && cur.Y == y)
                {
                    row += '*';
                }
                else
                {
                    row += grid[x, y];
                }
            }
            Console.WriteLine($"{y:D3} | {row}");
        }
    }
}

public class Day10Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 10;
    public int Year => 2026;

    private const char _path = '.';
    private const char _robot = '@';
    private const char _crystal = '#';
    private const char _shelter = 'S';

    private record Region(Grid Grid, VecSet Robots, VecSet Shelters);

    private class Day10InputProvider(IEnumerableStringInputProvider stringInputProvider)
        : EnumerableObjectSectionInputProvider<Region>(stringInputProvider)
    {
        public override IEnumerable<Region> GetInput()
        {
            foreach (IEnumerableStringInputProvider inputProvider in GetSectionInput())
            {
                CharGrid2InputProvider charGrid2inputProvider = new(inputProvider);
                Grid grid = charGrid2inputProvider.GetInput();
                yield return new(
                    grid,
                    [.. grid.Where(iter => iter.Value == _robot).Select(iter => iter.Vec2)],
                    [.. grid.Where(iter => iter.Value == _shelter).Select(iter => iter.Vec2)]
                );
            }
        }
    }

    private record CellScore(Vec2 Cell, long Score);

    private long ScoreRobot(Region region, Vec2 robotCell)
    {
        VecSet visited = [];
        Queue<CellScore> queue = [];
        queue.Enqueue(new(robotCell, 0));
        while (queue.Count != 0)
        {
            CellScore cellScore = queue.Dequeue();
            visited.Add(cellScore.Cell);

            // end state
            if (region.Grid[cellScore.Cell] == _shelter)
            {
                return cellScore.Score;
            }

            // add all valid neighbors
            foreach (Dir dir in Map.Cardinal)
            {
                Vec2 neighbor = cellScore.Cell + Map.Neighbor[dir];
                if (region.Grid.Contains(neighbor) && region.Grid[neighbor] != _crystal && !visited.Contains(neighbor))
                {
                    queue.Enqueue(new CellScore(neighbor, cellScore.Score + 1));
                }
            }
        }

        return 0;
    }

    private long ScoreRegion(Region region)
    {
        long score = 0;
        foreach (Vec2 robotCell in region.Robots)
        {
            score += ScoreRobot(region, robotCell);
        }
        return score;
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        Day10InputProvider day10InputProvider = new(stringInputProvider);
        long score = 1;
        foreach (Region region in day10InputProvider.GetInput())
        {
            score *= ScoreRegion(region);
        }
        return score.ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}
