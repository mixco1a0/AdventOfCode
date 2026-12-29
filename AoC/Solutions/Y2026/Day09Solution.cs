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
        foreach (Vec2 unknown in unknowns)
        {
            char cur = grid[unknown];
            if (cur != _damaged)
            {
                knowns.Add(unknown);
                continue;
            }

            ushort forcedBits = CheckBits(unknown, ref bits, ref grid);

            // if there are two force bits, then this is known
            if (BitOperations.PopCount(forcedBits) == 2)
            {
                bits[unknown] = forcedBits;
            }

            // if there only two possible bits, then this is known
            if (BitOperations.PopCount(bits[unknown]) == 2)
            {
                foreach (Node node in _nodes.Values)
                {
                    if ((ushort)node.Out == bits[unknown])
                    {
                        grid[unknown] = node.Trace;
                        knowns.Add(unknown);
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

    private void GuessSubGrid(ref G2C grid, ref G2U bits, ref HashSet<Vec2> unknowns, int maxTraceCount)
    {
        int minX = Math.Max(0, unknowns.Min(v => v.X) - 2);
        int maxX = Math.Min(grid.MaxCol, unknowns.Max(v => v.X) + 3);
        int minY = Math.Max(0, unknowns.Min(v => v.Y) - 2);
        int maxY = Math.Min(grid.MaxRow, unknowns.Max(v => v.Y) + 3);
        Vec2 min = new(minX, minY);
        Vec2 max = new(maxX, maxY);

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

            // need at least a single forced bit, or there isn't enough information to try and resolve yet
            ushort forcedBits = CheckBits(cur, ref bits, ref grid);
            int forcedBitCount = BitOperations.PopCount(forcedBits);
            if (forcedBitCount == 0)
            {
                // not enough information to guess on this trace
                queue.Enqueue(cur);
                continue;
            }

            // check to see if a previous solve resolves this one as well
            else if (forcedBitCount == 2)
            {
                var kvp = _nodes.First(n => n.Value.Out == (Connection)forcedBits);
                grid[cur] = kvp.Key;
                bits[cur] = (ushort)kvp.Value.Out;
                LogicFill(ref grid, ref bits, unknowns);
                continue;
            }

            // need at most 2 unknown bits, 3 adds too much variance
            int bitCount = BitOperations.PopCount(bits[cur]);
            // if (bitCount - forcedBitCount > 2)
            // {
            //     // not enough information to guess on this trace
            //     queue.Enqueue(cur);
            //     continue;
            // }

            // check to see if a previous solve resolves this one as well
            /*else*/
            if (bitCount == 2)
            {
                Connection bit = (Connection)bits[cur];
                var kvp = _nodes.First(n => n.Value.Out == bit);
                grid[cur] = kvp.Key;
                bits[cur] = (ushort)kvp.Value.Out;
                LogicFill(ref grid, ref bits, unknowns);
                continue;
            }

            // try forcing specific bits
            bool reEnqueue = false;
            foreach (Dir dir in Map.Cardinal)
            {
                // skip forced bits
                bool isForced = (forcedBits & (ushort)dir) != 0;
                if (isForced)
                {
                    continue;
                }

                // skip impossible bits
                if ((bits[cur] & (ushort)dir) == 0)
                {
                    continue;
                }

                // make a temporary copy and force this bit to see what happens
                G2C gridGuess = new(grid);
                G2U bitsGuess = new(bits);
                HashSet<Vec2> unknownsGuess = [.. unknowns];
                bitsGuess[cur] = (ushort)(forcedBits | (ushort)dir);
                var gridVal = _nodes.First(n => n.Value.Out == (Connection)bitsGuess[cur]);
                gridGuess[cur] = gridVal.Key;

                FillGrid(ref gridGuess, ref bitsGuess, unknownsGuess);
                int loopLength = GetMinLoopLength(gridGuess, unknownsGuess, maxTraceCount);
                if (loopLength > 0 && loopLength < maxTraceCount)
                {
                    // forcing this bit messed things up
                    // remove it from being possible
                    bits[cur] &= (ushort)((ushort)Dir.All ^ (ushort)dir);
                    bitCount = BitOperations.PopCount(bits[cur]);

                    // only 2 possible bits possible, force it
                    if (bitCount == 2)
                    {
                        ushort newBits = bits[cur];
                        var kvp = _nodes.First(n => n.Value.Out == (Connection)newBits);
                        grid[cur] = kvp.Key;
                        LogicFill(ref grid, ref bits, unknowns);
                    }
                    else
                    {
                        reEnqueue = true;
                    }
                    break;
                }
            }

            if (reEnqueue)
            {
                // try it again later
                queue.Enqueue(cur);
            }
        }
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

    private static readonly Vec2 invalidVec2 = new(-1, -1);
    private void Print(G2C grid, string line = "<blank>", Vec2? cur = null, Vec2? min = null, Vec2? max = null)
    {
        cur ??= invalidVec2;

        Console.WriteLine($"| {line} |");
        for (int y = min?.Y ?? 0; y < (max?.Y ?? grid.MaxRow); ++y)
        {
            string row = string.Empty;
            for (int x = min?.X ?? 0; x < (max?.X ?? grid.MaxCol); ++x)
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
        InitGrid(stringInputProvider, out G2C grid, out G2U bits, out int maxTraceCount);
        HashSet<Vec2> unknowns = LogicFill(ref grid, ref bits);
        GuessGrid(ref grid, ref bits, unknowns, maxTraceCount);
        Print(grid, "Post Guess");
        return ScoreGrid(grid).ToString();
    }
}