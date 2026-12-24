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

public class Day09Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 9;
    public int Year => 2026;

    private const char _obstruction = '#';
    private const char _damaged = '.';

    [Flags]
    private enum Connection : ushort
    {
        None = 0,
        N = 1 << 0,
        E = 1 << 1,
        S = 1 << 2,
        W = 1 << 3,
        All = N | E | S | W,
    }

    private enum TraceIn : ushort
    {
        O = Connection.None,
        D = Connection.All,
        V = Connection.N | Connection.S,
        H = Connection.E | Connection.W,
        F = Connection.W | Connection.N,
        S = Connection.E | Connection.N,
        L = Connection.S | Connection.W,
        J = Connection.S | Connection.E,
    }

    private enum TraceOut : ushort
    {
        O = Connection.None,
        D = Connection.All,
        V = Connection.N | Connection.S,
        H = Connection.E | Connection.W,
        F = Connection.E | Connection.S,
        S = Connection.W | Connection.S,
        L = Connection.N | Connection.E,
        J = Connection.N | Connection.W,
    }

    private record Node(char Trace, TraceIn TraceIn, TraceOut TraceOut, long Cost);
    FrozenDictionary<char, Node> _nodes =
        new Dictionary<char, Node>
        {
            ['F'] = new Node('F', TraceIn.F, TraceOut.F, 5),
            ['7'] = new Node('7', TraceIn.S, TraceOut.S, 7),
            ['L'] = new Node('L', TraceIn.L, TraceOut.L, 11),
            ['J'] = new Node('J', TraceIn.J, TraceOut.J, 13),
            ['-'] = new Node('-', TraceIn.H, TraceOut.H, 3),
            ['|'] = new Node('|', TraceIn.V, TraceOut.V, 2),
        }.ToFrozenDictionary();

    private record DirData(ushort Out, ushort In);
    FrozenDictionary<Dir, DirData> _dirData =
        new Dictionary<Dir, DirData>
        {
            [Dir.North] = new DirData((ushort)Connection.N, (ushort)Connection.S),
            [Dir.East] = new DirData((ushort)Connection.E, (ushort)Connection.W),
            [Dir.South] = new DirData((ushort)Connection.S, (ushort)Connection.N),
            [Dir.West] = new DirData((ushort)Connection.W, (ushort)Connection.E),
        }.ToFrozenDictionary();

    private void InitGrid(IEnumerableStringInputProvider stringInputProvider, out G2C grid, out G2U bits)
    {
        CharGrid2InputProvider inputProvider = new(stringInputProvider);
        grid = inputProvider.GetInput();
        bits = new(grid.MaxCol, grid.MaxRow);
        foreach (G2CN g2CN in grid)
        {
            switch (g2CN.Value)
            {
                case _obstruction:
                    bits[g2CN.Vec2] = (ushort)Connection.None;
                    break;
                case _damaged:
                    bits[g2CN.Vec2] = (ushort)Connection.All;
                    break;
                default:
                    Node n = _nodes[g2CN.Value];
                    bits[g2CN.Vec2] = (ushort)n.TraceOut;
                    break;
            }
        }
    }

    private bool FillGrid(ref G2C grid, ref G2U bits, HashSet<Vec2> unknowns)
    {
        bool solved = false;
        foreach (Vec2 unknown in unknowns)
        {
            char cur = grid[unknown];
            if (cur != _damaged)
            {
                continue;
            }

            ushort forcedBits = 0;
            foreach (Dir dir in Map.Cardinal)
            {
                Vec2 neighbor = unknown + Map.Neighbor[dir];
                DirData dirData = _dirData[dir];
                // if out of range or neighbor can't support direction, remove it
                if (!bits.Contains(neighbor) || ((bits[neighbor] & dirData.In) == 0))
                {
                    ushort flip = (ushort)((ushort)Connection.All ^ dirData.Out);
                    bits[unknown] &= flip;
                    continue;
                }

                // if neighbor is known, then it must force that connection
                if (grid.Contains(neighbor) && grid[neighbor] != _damaged && ((bits[neighbor] & dirData.In) != 0) )
                {
                    forcedBits |= dirData.Out;
                }
            }
    
            // if there are two force bits, then this is known
            if (BitOperations.PopCount(forcedBits) == 2)
            {
                bits[unknown] = forcedBits;
            }

            // if there only two possible bits, then this is known
            if (BitOperations.PopCount(bits[unknown]) == 2)
            {
                foreach(Node node in _nodes.Values)
                {
                    if ((ushort)node.TraceOut == bits[unknown])
                    {
                        grid[unknown] = node.Trace;
                        solved = true;
                        break;
                    }
                }
            }
        }
        return solved;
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

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        InitGrid(stringInputProvider, out G2C grid, out G2U bits);
        HashSet<Vec2> damaged = [.. grid.Where(n => n.Value == _damaged).Select(n => n.Vec2)];
        while (FillGrid(ref grid, ref bits, damaged))
        {
            damaged = [.. grid.Where(n => n.Value == _damaged).Select(n => n.Vec2)];
        }
        return ScoreGrid(grid).ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}