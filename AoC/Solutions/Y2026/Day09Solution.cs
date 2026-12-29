using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Utils.Math2D;

namespace AoC.Solutions.Y2026;

using G2C = Grid2<char>;
using G2CN = Grid2Node<char>;
using G2U = Grid2<ushort>;
using G2B = Grid2<bool>;

public class Day09Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 9;
    public int Year => 2026;

    private const char _obstruction = '#';
    private const char _damaged = '.';

    private Vec2 DebugMin { get; set; } = new();
    private Vec2 DebugMax { get; set; } = new();
    private bool FullPrint { get; set; } = false;
    private G2U DebugBits { get; set; } = [];

#pragma warning disable CA1069 // Enums values should not be duplicated
    [Flags]
    private enum Connection : ushort
    {
        Obstruction = Dir.None,
        Damaged = Dir.All,
        // -
        InV = Dir.North | Dir.South,
        OutV = InV,
        // |
        OutH = Dir.East | Dir.West,
        InH = OutH,
        // F
        OutF = Dir.East | Dir.South,
        InF = Dir.West | Dir.North,
        // 7
        Out7 = Dir.West | Dir.South,
        In7 = Dir.East | Dir.North,
        // L
        OutL = Dir.North | Dir.East,
        InL = Dir.South | Dir.West,
        // J
        OutJ = Dir.North | Dir.West,
        InJ = Dir.South | Dir.East,
    }
#pragma warning restore CA1069 // Enums values should not be duplicated

    private enum Loop
    {
        Forced,
        Impossible,
        Failed,
        NoIssues,
    }

    private record Node(char Trace, Connection In, Connection Out, long Cost);
    private readonly FrozenDictionary<char, Node> _nodes =
        new Dictionary<char, Node>
        {
            ['F'] = new Node('F', Connection.InF, Connection.OutF, 5),
            ['7'] = new Node('7', Connection.In7, Connection.Out7, 7),
            ['L'] = new Node('L', Connection.InL, Connection.OutL, 11),
            ['J'] = new Node('J', Connection.InJ, Connection.OutJ, 13),
            ['-'] = new Node('-', Connection.InH, Connection.OutH, 3),
            ['|'] = new Node('|', Connection.InV, Connection.OutV, 2),
        }.ToFrozenDictionary();

    private void InitGrid(IEnumerableStringInputProvider stringInputProvider, out G2C grid, out G2U bits, out int maxTraceCount)
    {
        maxTraceCount = 0;
        CharGrid2InputProvider inputProvider = new(stringInputProvider);
        grid = inputProvider.GetInput();
        bits = new(grid.MaxCol, grid.MaxRow);
        foreach (G2CN g2CN in grid)
        {
            switch (g2CN.Value)
            {
                case _obstruction:
                    bits[g2CN.Vec2] = (ushort)Connection.Obstruction;
                    break;
                case _damaged:
                    bits[g2CN.Vec2] = (ushort)Connection.Damaged;
                    ++maxTraceCount;
                    break;
                default:
                    Node n = _nodes[g2CN.Value];
                    bits[g2CN.Vec2] = (ushort)n.Out;
                    ++maxTraceCount;
                    break;
            }
        }
    }

    private static ushort CheckBits(Vec2 unknown, ref G2U bits, ref G2C grid)
    {
        ushort forcedBits = 0;
        foreach (Dir dir in Map.Cardinal)
        {
            Vec2 neighbor = unknown + Map.Neighbor[dir];
            ushort inDir = (ushort)Map.RotateCW180[dir];
            // if out of range or neighbor can't support direction, remove it
            if (!bits.Contains(neighbor) || ((bits[neighbor] & inDir) == 0))
            {
                ushort flip = (ushort)((ushort)Dir.All ^ (ushort)dir);
                bits[unknown] &= flip;
                continue;
            }

            // if neighbor is known, then it must force that connection
            if (grid.Contains(neighbor) && grid[neighbor] != _damaged && ((bits[neighbor] & inDir) != 0))
            {
                forcedBits |= (ushort)dir;
            }
        }
        return forcedBits;
    }

    private HashSet<Vec2> FillGrid(ref G2C grid, ref G2U bits, IEnumerable<Vec2> unknowns)
    {
        HashSet<Vec2> knowns = [];
        foreach (Vec2 cur in unknowns)
        {
            char curChar = grid[cur];
            if (curChar != _damaged)
            {
                knowns.Add(cur);
                continue;
            }

            ushort forcedBits = CheckBits(cur, ref bits, ref grid);

            // if there are two force bits, then this is known
            if (BitOperations.PopCount(forcedBits) == 2)
            {
                bits[cur] = forcedBits;
            }

            // if there only two possible bits, then this is known
            if (BitOperations.PopCount(bits[cur]) == 2)
            {
                foreach (Node node in _nodes.Values)
                {
                    if ((ushort)node.Out == bits[cur])
                    {
                        grid[cur] = node.Trace;
                        knowns.Add(cur);
                        break;
                    }
                }
            }
        }
        return knowns;
    }

    private int GetMinLoopLength(G2C grid, IEnumerable<Vec2> modified, int maxLoopLength)
    {
        HashSet<Vec2> visited = [];
        foreach (Vec2 m in modified)
        {
            if (grid[m] == _obstruction)
            {
                continue;
            }

            // only check nodes once
            if (visited.Contains(m))
            {
                continue;
            }

            // find a loop for this node
            bool forward = true;
            Vec2 cur = m;
            int curLoopLength = 1;
            while (true)
            {
                // open loop, ignore it
                if (grid[cur] == _damaged)
                {
                    curLoopLength = int.MaxValue;
                    cur = G2C.InvalidIndex;
                    break;
                }

                visited.Add(cur);
                Vec2 prev = cur;
                Connection to = _nodes[grid[cur]].Out;
                foreach (Dir dir in Map.Cardinal)
                {
                    if (((ushort)to & (ushort)dir) != 0)
                    {
                        Vec2 next = cur + Map.Neighbor[dir];
                        if (!visited.Contains(next))
                        {
                            ++curLoopLength;
                            cur = next;
                            break;
                        }
                    }
                }

                if (cur == prev)
                {
                    if (forward)
                    {
                        forward = false;
                        cur = m;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            if (curLoopLength != int.MaxValue)
            {
                return curLoopLength;
            }
        }

        return -1;
    }

    static bool printHere = false;
    private void GuessSubGrid(ref G2C grid, ref G2U bits, ref HashSet<Vec2> unknowns, int maxTraceCount)
    {
        int minX = Math.Max(0, unknowns.Min(v => v.X) - 2);
        int maxX = Math.Min(grid.MaxCol, unknowns.Max(v => v.X) + 3);
        int minY = Math.Max(0, unknowns.Min(v => v.Y) - 2);
        int maxY = Math.Min(grid.MaxRow, unknowns.Max(v => v.Y) + 3);
        DebugMin = new(minX, minY);
        DebugMax = new(maxX, maxY);
        // Console.WriteLine($"{nameof(GuessSubGrid)} | {DebugMin} -> {DebugMax}");
        if (printHere)
        {
            Print(grid, $"@{unknowns.First()}", null, DebugMin, DebugMax);
        }

        Queue<Vec2> queue = [];
        foreach (Vec2 vec2 in unknowns)
        {
            queue.Enqueue(vec2);
        }

        Dictionary<Vec2, int> queueCheck = [];

        while (queue.Count > 0)
        {
            Vec2 cur = queue.Dequeue();
            if (grid[cur] != _damaged)
            {
                continue;
            }

            // check to see if a previous solve resolves this one as well
            ushort forcedBits = CheckBits(cur, ref bits, ref grid);
            int forcedBitCount = BitOperations.PopCount(forcedBits);
            if (forcedBitCount == 2)
            {
                var kvp = _nodes.First(n => n.Value.Out == (Connection)forcedBits);
                grid[cur] = kvp.Key;
                bits[cur] = (ushort)kvp.Value.Out;
                LogicFill(ref grid, ref bits, unknowns);
                continue;
            }

            // need at least a single forced on or off bit, or there isn't enough information to try and resolve yet
            int bitCount = BitOperations.PopCount(bits[cur]);
            // if (bitCount == 4)
            // {
            //     // not enough information to guess on this trace
            //     // queue.Enqueue(cur);
            //     continue;
            // }

            // check to see if a previous solve resolves this one as well
            if (bitCount == 2)
            {
                Connection bit = (Connection)bits[cur];
                var kvp = _nodes.First(n => n.Value.Out == bit);
                grid[cur] = kvp.Key;
                bits[cur] = (ushort)kvp.Value.Out;
                LogicFill(ref grid, ref bits, unknowns);
                continue;
            }

            // if (forcedBits == 0)
            // {
            //     // not enough information to guess on this trace, skip it
            //     continue;
            // }

            // try forcing specific bits

            // TODO: handle no forced bits, cycle through all other bits instead
            // convert this function to handle 2 enabled bits instead of forced + other
            // need to track forced off bits as well as forced on bits
            // check all other bits as well in different combinations to determine if a bit could
            // ever be on, or would need to be disabled permanently at all times

            if (forcedBitCount == 0 || bitCount >= 3)
            {
                Dictionary<char, Loop> nodeChecks = [];
                foreach (Dir dir in Map.Cardinal)
                {
                    foreach (Dir dir2 in Map.Cardinal)
                    {
                        if (dir == dir2)
                        {
                            continue;
                        }

                        // is this combination going to mess up?
                        var kvp = _nodes.First(n => n.Value.Out == (Connection)(dir | dir2));
                        nodeChecks[kvp.Key] = GuessSubGridWithBits(ref grid, ref bits, ref unknowns, cur, dir, dir2, (forcedBits & (byte)dir2) != 0, maxTraceCount);
                    }
                }

                Dictionary<Dir, int> failedBitCounts = new() { [Dir.North] = 0, [Dir.East] = 0, [Dir.West] = 0, [Dir.South] = 0, };
                foreach (var kvp in nodeChecks)
                {
                    Node node = _nodes[kvp.Key];
                    if (kvp.Value == Loop.Failed || kvp.Value == Loop.Impossible)
                    {
                        foreach (Dir dir in Map.Cardinal)
                        {
                            if (((ushort)node.Out & (ushort)dir) != 0)
                            {
                                ++failedBitCounts[dir];
                            }
                        }
                    }
                }
                // did any of these bits just not work at all?
                // remove bits that failed in all attempts
                foreach (var kvp in failedBitCounts)
                {
                    // bit failed on all attempts, remove it
                    if (kvp.Value >= 3)
                    {
                        bits[cur] &= (ushort)((ushort)Dir.All ^ (ushort)kvp.Key);
                    }
                }
                // we are removing all failures, but make sure forced bits remain
                bits[cur] |= forcedBits;
            }
            else
            {
                foreach (Dir dir in Map.Cardinal)
                {
                    Loop loop = GuessSubGridWithBits(ref grid, ref bits, ref unknowns, cur, dir, (Dir)forcedBits, true, maxTraceCount);
                    if (loop == Loop.Failed)
                    {
                        // forcing this bit messed things up
                        // remove it from being possible
                        bits[cur] &= (ushort)((ushort)Dir.All ^ (ushort)dir);
                        break;
                    }
                }
            }


            // only 2 possible bits possible, force it
            bitCount = BitOperations.PopCount(bits[cur]);
            if (bitCount == 2)
            {
                ushort newBits = bits[cur];
                var kvp = _nodes.First(n => n.Value.Out == (Connection)newBits);
                grid[cur] = kvp.Key;
                LogicFill(ref grid, ref bits, unknowns);
            }
            else
            {
                // might need more guessing
                // queue.Enqueue(cur);
            }
        }
    }

    private Loop GuessSubGridWithBits(ref G2C grid, ref G2U bits, ref HashSet<Vec2> unknowns, Vec2 cur, Dir dir, Dir dir2, bool dir2IsForced, int maxTraceCount)
    {
        // skip forced bits
        bool isForced = dir2IsForced && ((ushort)dir2 & (ushort)dir) != 0;
        if (isForced)
        {
            return Loop.Forced;
        }
        // skip impossible bits
        else if ((bits[cur] & (ushort)dir2) == 0)
        {
            return Loop.Impossible;
        }

        // skip impossible bits
        if ((bits[cur] & (ushort)dir) == 0)
        {
            return Loop.Impossible;
        }


        // make a temporary copy and force this bit to see what happens
        G2C gridGuess = new(grid);
        G2U bitsGuess = new(bits);
        HashSet<Vec2> unknownsGuess = [.. unknowns];
        bitsGuess[cur] = (ushort)((ushort)dir2 | (ushort)dir);
        var gridVal = _nodes.First(n => n.Value.Out == (Connection)bitsGuess[cur]);
        gridGuess[cur] = gridVal.Key;

        LogicFill(ref gridGuess, ref bitsGuess, unknownsGuess);
        int loopLength = GetMinLoopLength(gridGuess, unknowns, maxTraceCount);
        if (loopLength > 0 && loopLength < maxTraceCount)
        {
            return Loop.Failed;
        }

        return Loop.NoIssues;
    }

    private void GuessGrid(ref G2C grid, ref G2U bits, HashSet<Vec2> unknowns, int maxTraceCount)
    {
        Queue<Vec2> allUnknowns = [];
        foreach (Vec2 vec2 in unknowns)
        {
            allUnknowns.Enqueue(vec2);
        }

        while (allUnknowns.Count > 0)
        {
            // start with a sub group of damaged traces
            HashSet<Vec2> subUnknowns = [];
            Vec2 curUnknown = allUnknowns.Dequeue();
            if (grid[curUnknown] != _damaged)
            {
                continue;
            }

            // simple a* to get all of them
            Queue<Vec2> queue = [];
            queue.Enqueue(curUnknown);
            while (queue.Count > 0)
            {
                Vec2 curSubGroup = queue.Dequeue();
                subUnknowns.Add(curSubGroup);

                foreach (Dir dir in Map.Cardinal)
                {
                    Vec2 next = curSubGroup + Map.Neighbor[dir];
                    if (grid.Contains(next) && grid[next] == _damaged && !subUnknowns.Contains(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            HashSet<Vec2> dup = [.. subUnknowns];
            GuessSubGrid(ref grid, ref bits, ref subUnknowns, maxTraceCount);
            if (printHere)
            {
                Print(grid, $"start: {dup.Count}, end: {subUnknowns.Count}", null, DebugMin, DebugMax);
            }

            if (subUnknowns.Contains(curUnknown))
            {
                allUnknowns.Enqueue(curUnknown);
            }
        }
    }

    private long ScoreGrid(G2C grid)
    {
        long score = 0;
        foreach (G2CN node in grid)
        {
            if (_nodes.ContainsKey(node.Value))
            {
                score += _nodes[node.Value].Cost * (1 + node.Vec2.Y + node.Vec2.X * 1000);
            }
        }
        return score;
    }

    private void Print(G2C grid, string line = "<blank>", Vec2? cur = null, Vec2? min = null, Vec2? max = null)
    {
        cur ??= G2C.InvalidIndex;

        Console.WriteLine($"| {line} |");
        int startY = min?.Y ?? 0;
        for (int y = startY; y < (max?.Y ?? grid.MaxRow); ++y)
        {
            string[] fullRows = new string[3];
            string row = string.Empty;
            for (int x = min?.X ?? 0; x < (max?.X ?? grid.MaxCol); ++x)
            {
                if (FullPrint)
                {
                    Vec2 vec2 = new(x, y);
                    char c = grid[vec2];
                    char n = (DebugBits[vec2] & (byte)Dir.North) != 0 ? '+' : '-';
                    char e = (DebugBits[vec2] & (byte)Dir.East) != 0 ? '+' : '-';
                    char s = (DebugBits[vec2] & (byte)Dir.South) != 0 ? '+' : '-';
                    char w = (DebugBits[vec2] & (byte)Dir.West) != 0 ? '+' : '-';
                    fullRows[0] += $" {n} |";
                    fullRows[1] += $"{w}{c}{e}|";
                    fullRows[2] += $" {s} |";
                }
                else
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
            }

            if (FullPrint)
            {
                if (y == startY)
                {
                    row = string.Empty;
                    for (int x = min?.X ?? 0; x < (max?.X ?? grid.MaxCol); ++x)
                    {
                        row += $"{x:D3}|";
                    }
                    Console.WriteLine($"{0:D3} | {row}");
                    Console.WriteLine($"    | {new string('-', fullRows[0].Length)}");
                }
                Console.WriteLine($" .  | {fullRows[0]}");
                Console.WriteLine($"{y:D3} | {fullRows[1]}");
                Console.WriteLine($" .. | {fullRows[2]}");
                Console.WriteLine($"    | {new string('-', fullRows[0].Length)}");
            }
            else
            {
                Console.WriteLine($"{y:D3} | {row}");
            }
        }
    }

    private HashSet<Vec2> LogicFill(ref G2C grid, ref G2U bits, HashSet<Vec2>? unknowns = null)
    {
        unknowns ??= [.. grid.Where(n => n.Value == _damaged).Select(n => n.Vec2)];
        bool solved = false;
        while (!solved)
        {
            int pre = unknowns.Count;
            HashSet<Vec2> knowns = FillGrid(ref grid, ref bits, unknowns);
            unknowns.ExceptWith(knowns);
            solved = unknowns.Count == pre;
        }
        return unknowns;
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        InitGrid(stringInputProvider, out G2C grid, out G2U bits, out int _);
        LogicFill(ref grid, ref bits);
        return ScoreGrid(grid).ToString();
    }

    // TOO LOW - 8729483494
    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        const string rawInput = @"############
#F--------7#
#|F...F..-J#
#||##.L..-7#
#||##..---J#
#|L----...7#
#|F----...J#
#|L--..#####
#|F-...#####
#|L--..---7#
#L--------J#
############";
        IEnumerableStringInputProvider i2 = new InlineInputProvider(rawInput) ;

        InitGrid(stringInputProvider, out G2C grid, out G2U bits, out int maxTraceCount);
        DebugBits = bits;
        HashSet<Vec2> unknowns = LogicFill(ref grid, ref bits);
        GuessGrid(ref grid, ref bits, unknowns, maxTraceCount);
        Print(grid, "Post Guess");
        return ScoreGrid(grid).ToString();
    }
}