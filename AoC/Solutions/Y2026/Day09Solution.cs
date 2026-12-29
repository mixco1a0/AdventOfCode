using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Utils.Math2D;

namespace AoC.Solutions.Y2026;

using Grid = Grid2<char>;
using GridIter = Grid2Node<char>;
using Bits = Grid2<byte>;

public class Day09Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 9;
    public int Year => 2026;

    private const char _obstruction = '#';
    private const char _damaged = '.';

    [Flags]
    private enum Trace : byte
    {
        ENone = 0,
        EF = 1 << 0,
        EH = 1 << 1,
        E7 = 1 << 2,
        EV = 1 << 3,
        EJ = 1 << 4,
        EL = 1 << 5,
        EAll = EF | EH | E7 | EV | EJ | EL,
    }
    private static readonly FrozenDictionary<Trace, char> _traceToChar = FrozenDictionary.Create<Trace, char>([
        new(Trace.ENone, _obstruction),
        new(Trace.EF, 'F'),
        new(Trace.EH, '-'),
        new(Trace.E7, '7'),
        new(Trace.EV, '|'),
        new(Trace.EJ, 'J'),
        new(Trace.EL, 'L'),
        new(Trace.EAll, _damaged),
    ]);
    private static readonly FrozenDictionary<char, Trace> _charToTrace = _traceToChar.ToFrozenDictionary(kvp => kvp.Value, kvp => kvp.Key);

    private readonly FrozenDictionary<char, long> _costs = FrozenDictionary.Create<char, long>([
        new(_obstruction, 0),
        new(_damaged, 0),
        new('|', 2),
        new('-', 3),
        new('F', 5),
        new('7', 7),
        new('L', 11),
        new('J', 13),
    ]);

    private readonly FrozenDictionary<Dir, Trace> _supportedTraces = FrozenDictionary.Create<Dir, Trace>([
        new(Dir.North, Trace.EF | Trace.E7 | Trace.EV),
        new(Dir.East, Trace.EH | Trace.E7 | Trace.EJ),
        new(Dir.South, Trace.EV | Trace.EJ | Trace.EL),
        new(Dir.West, Trace.EF | Trace.EH | Trace.EL),
    ]);

    private readonly FrozenDictionary<char, HashSet<Dir>> _connections = FrozenDictionary.Create<char, HashSet<Dir>>([
        new(_obstruction, []),
        new('|', [Dir.North, Dir.South]),
        new('-', [Dir.East, Dir.West]),
        new('F', [Dir.East, Dir.South]),
        new('7', [Dir.South, Dir.West]),
        new('L', [Dir.North, Dir.East]),
        new('J', [Dir.North, Dir.West]),
        new(_damaged, [Dir.North, Dir.East, Dir.South, Dir.West]),
    ]);

    private Grid? _grid;
    private Bits? _bits;
    private int _maxLoopSize = 0;

    private record Path(Vec2 Start, Vec2 End);
    private readonly HashSet<Path> _paths = [];

    private void InitGrid(IEnumerableStringInputProvider stringInputProvider)
    {
        _maxLoopSize = 0;
        CharGrid2InputProvider inputProvider = new(stringInputProvider);
        _grid = inputProvider.GetInput();
        _bits = new(_grid.MaxCol, _grid.MaxRow);
        foreach (GridIter iter in _grid)
        {
            switch (iter.Value)
            {
                case _obstruction:
                    --_maxLoopSize;
                    continue;
                default:
                    _bits[iter.Vec2] = (byte)_charToTrace[iter.Value];
                    ++_maxLoopSize;
                    break;
            }
        }
    }

    private HashSet<Vec2> DeduceCells(HashSet<Vec2> unknownCells)
    {
        HashSet<Vec2> knownCells = [];

        foreach (Vec2 curCell in unknownCells)
        {
            char curCellValue = _grid?[curCell] ?? _obstruction;
            if (curCellValue != _damaged)
            {
                knownCells.Add(curCell);
                continue;
            }

            // check neighbors
            foreach (Dir dir in Map.Cardinal)
            {
                Vec2 neighbor = curCell + Map.Neighbor[dir];
                Dir neighborDir = Map.RotateCW180[dir];
                if (!_grid?.Contains(neighbor) ?? false)
                {
                    // remove all traces that require this direction
                    _bits?[curCell] &= (byte)((byte)Trace.EAll ^ (byte)_supportedTraces[neighborDir]);
                    continue;
                }

                char neighborCellValue = _grid?[neighbor] ?? _obstruction;
                if (!_connections[neighborCellValue].Contains(neighborDir))
                {
                    // remove all traces that require this direction
                    _bits?[curCell] &= (byte)((byte)Trace.EAll ^ (byte)_supportedTraces[neighborDir]);
                }
                else if (neighborCellValue != _damaged)
                {
                    // force include all traces that require this direction
                    _bits?[curCell] &= (byte)_supportedTraces[neighborDir];
                }
            }

            if (BitOperations.PopCount(_bits?[curCell] ?? 0) == 1)
            {
                Trace trace = (Trace)(_bits?[curCell] ?? (byte)Trace.ENone);
                _grid?[curCell] = _traceToChar[trace];
                knownCells.Add(curCell);
            }
        }

        return knownCells;
    }

    private void DeduceGrid(out HashSet<Vec2> unknownCells)
    {
        unknownCells = [.. _grid?.Where(iter => iter.Value == _damaged).Select(iter => iter.Vec2) ?? []];

        bool deduced = false;
        do
        {
            HashSet<Vec2> knownCells = DeduceCells(unknownCells);
            unknownCells.ExceptWith(knownCells);
            deduced = knownCells.Count > 0;
        } while (deduced);
    }

    private long ScoreGrid()
    {
        if (_grid == null)
        {
            return 0;
        }

        long score = 0;
        foreach (GridIter iter in _grid)
        {
            score += _costs[iter.Value] * (1 + iter.Vec2.Y + iter.Vec2.X * 1000);
        }
        return score;
    }

    private void Print(Grid? grid = null, Vec2? cur = null)
    {
        grid ??= _grid ?? new();
        cur ??= Grid.InvalidIndex;

        Console.WriteLine($"| Grid {grid.MaxCol}x{grid.MaxRow}");
        int startY = 0;
        for (int y = startY; y < grid.MaxRow; ++y)
        {
            string row = string.Empty;
            for (int x = 0; x < grid.MaxCol; ++x)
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

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        InitGrid(stringInputProvider);
        DeduceGrid(out HashSet<Vec2> _);
        return ScoreGrid().ToString();
    }

    private void GeneratePaths()
    {
        
    }

    private void GuessGrid()
    {
        DeduceGrid(out HashSet<Vec2> unknownCells);
        Queue<Vec2> guessCells = [];

    }

    // TOO LOW - 8729483494
    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        //         const string rawInput = @"############
        // #F--------7#
        // #|F...F..-J#
        // #||##.L..-7#
        // #||##..---J#
        // #|L----...7#
        // #|F----...J#
        // #|L--..#####
        // #|F-...#####
        // #|L--..---7#
        // #L--------J#
        // ############";
        //         IEnumerableStringInputProvider i2 = new InlineInputProvider(rawInput);

        //         InitGrid(stringInputProvider, out Grid grid, out G2U bits, out int maxTraceCount);
        //         DebugBits = bits;
        //         HashSet<Vec2> unknowns = LogicFill(ref grid, ref bits);
        //         Print(grid, "Pre Guess");
        //         GuessGrid(ref grid, ref bits, unknowns, maxTraceCount);
        //         Print(grid, "Post Guess");
        //         return ScoreGrid(grid).ToString();
        InitGrid(stringInputProvider);
        GuessGrid();
        Print();
        return ScoreGrid().ToString();
    }
}