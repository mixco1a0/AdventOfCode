using System;
using System.Collections.Generic;
using System.Linq;
using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Utils.Math;
using AoC.Utils.Math2D;

namespace AoC.Solutions.Y2026;

using Grid = Grid2<char>;
using VecList = List<Vec2>;
using VecSet = HashSet<Vec2>;

public static class Day10Exentions
{
    public static int Pack(this Vec2 vec2)
    {
        return (vec2.X << 16) | (vec2.Y & 0xffff);
    }

    public static void Print(this Grid grid, Vec2? min = null, Vec2? max = null, Vec2? cur = null)
    {
        min ??= new();
        max ??= new(grid.MaxCol, grid.MaxRow);
        cur ??= Grid.InvalidIndex;

        Console.WriteLine($"| Grid {grid.MaxCol}x{grid.MaxRow}");
        for (int y = min?.Y ?? 0; y < max?.Y; ++y)
        {
            string row = string.Empty;
            for (int x = min?.X ?? 0; x < max?.X; ++x)
            {
                if (cur?.X == x && cur?.Y == y)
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

    public static void PrintRobots(this Grid grid, VecList robots)
    {
        Console.WriteLine($"| Current Robots");
        for (int y = 0; y < grid.MaxRow; ++y)
        {
            string row = string.Empty;
            for (int x = 0; x < grid.MaxCol; ++x)
            {
                Vec2 vec2 = new(x, y);
                if (robots.Contains(vec2))
                {
                    if (grid[vec2] == 'S')
                    {
                        row += "*";
                    }
                    else
                    {
                        row += "@";
                    }
                }
                else
                {
                    char cellValue = grid[vec2];
                    if (cellValue == '@')
                    {
                        cellValue = '.';
                    }
                    row += cellValue;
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

    private record Region(Grid Grid, VecList Robots, VecList Shelters);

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

    private record CellsScore(VecList Cells, long Score);

    private long ScoreRobots(Region region)
    {
        HashSet<int[]> visited = new(IntArrayComparer.Default);
        PriorityQueue<CellsScore, long> queue = new();
        queue.Enqueue(new([.. region.Robots], 0), 0);
        while (queue.Count != 0)
        {
            CellsScore cellsScore = queue.Dequeue();
            visited.Add([.. cellsScore.Cells.Select(c => c.Pack())]);

            if (region.Shelters.SequenceEqual(cellsScore.Cells))
            {
                return cellsScore.Score;
            }

            foreach (Dir dir in Map.Cardinal)
            {
                VecList newRobots = [];
                foreach (Vec2 cell in cellsScore.Cells)
                {
                    Vec2 neighbor = cell + Map.Neighbor[dir];
                    if (region.Grid.Contains(neighbor) && region.Grid[neighbor] != _crystal)
                    {
                        newRobots.Add(neighbor);
                    }
                    else
                    {
                        newRobots.Add(cell);
                    }
                }
                CellsScore nextCellsScore = new(newRobots, cellsScore.Score + 1);
                int[] nextState = [.. nextCellsScore.Cells.Select(c => c.Pack())];
                if (visited.Add(nextState))
                {
                    // int priority = 0;
                    // for (int i = 0; i < nextState.Length; ++i)
                    // {
                    //     Vec2 vec2 = nextCellsScore.Cells[i];
                    //     Vec2 shelter = region.Shelters[i];
                    //     priority += vec2.Manhattan(shelter);
                    // }
                    queue.Enqueue(nextCellsScore, nextCellsScore.Score);
                }
            }
        }

        return 0;
    }

    private long ScoreRegion(Region region, bool broadcastMode = false)
    {
        long score = 0;
        if (broadcastMode)
        {
            long tempScore = ScoreRobots(region);
            region.Grid.Print();
            Console.WriteLine($"Score: {tempScore}");
            score += tempScore;
        }
        else
        {
            foreach (Vec2 robotCell in region.Robots)
            {
                score += ScoreRobot(region, robotCell);
            }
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
        Day10InputProvider day10InputProvider = new(stringInputProvider);
        long score = 1;
        foreach (Region region in day10InputProvider.GetInput())
        {
            score *= ScoreRegion(region, true);
        }
        return score.ToString();
    }
}
