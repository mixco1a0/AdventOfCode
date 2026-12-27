using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;

namespace AoC.Utils.Math2D;

[Flags]
public enum Dir : ushort
{
    None = 0,
    North = 1 << 0,
    East = 1 << 1,
    South = 1 << 2,
    West = 1 << 3,
    NorthEast = North | East,
    SouthEast = South | East,
    SouthWest = South | West,
    NorthWest = North | West,
    All = North | East | South | West
}

public static class Map
{
    public static readonly Dir[] Cardinal =
    [
        Dir.North,
        Dir.East,
        Dir.South,
        Dir.West
    ];

    public static readonly Dir[] Ordinal =
    [
        Dir.NorthEast,
        Dir.SouthEast,
        Dir.SouthWest,
        Dir.NorthWest
    ];

    public static readonly Dir[] All =
    [
        Dir.North,
        Dir.NorthEast,
        Dir.East,
        Dir.SouthEast,
        Dir.South,
        Dir.SouthWest,
        Dir.West,
        Dir.NorthWest
    ];

    private const char _emptySimpleArrow = '_';

    /// <summary>
    /// NorthWest (-1, -1) | North     ( 0, -1) | NorthEast ( 1, -1)
    /// West      (-1,  0) | None      ( 0,  0) | East      ( 1,  0)
    /// SouthWest (-1,  1) | South     ( 0,  1) | SouthEast ( 1,  1)
    /// </summary>
    private record Node(Dir Dir, Vec2 Vec2, char Arrow, char SimpleArrow = _emptySimpleArrow);

    private static readonly FrozenDictionary<Dir, Node> _cache =
        new Dictionary<Dir, Node>
        {
            [Dir.None] = new Node(Dir.None, new(), '.', '.'),
            [Dir.North] = new(Dir.North, new(0, -1), '↑', '^'),
            [Dir.NorthEast] = new(Dir.NorthEast, new(1, -1), '↗'),
            [Dir.East] = new(Dir.East, new(1, 0), '→', '>'),
            [Dir.SouthEast] = new(Dir.SouthEast, new(1, 1), '↘'),
            [Dir.South] = new(Dir.South, new(0, 1), '↓', 'v'),
            [Dir.SouthWest] = new(Dir.SouthWest, new(-1, 1), '↙'),
            [Dir.West] = new(Dir.West, new(-1, 0), '←', '<'),
            [Dir.NorthWest] = new(Dir.NorthWest, new(-1, -1), '↖')
        }.ToFrozenDictionary();

    public static readonly FrozenDictionary<Dir, Vec2> Neighbor = _cache.ToFrozenDictionary(p => p.Key, p => p.Value.Vec2);
    public static readonly FrozenDictionary<Dir, char> Arrow = _cache.ToFrozenDictionary(p => p.Key, p => p.Value.Arrow);
    public static readonly FrozenDictionary<Dir, char> SimpleArrow = _cache.Where(p => p.Value.SimpleArrow != _emptySimpleArrow)
                                                                        .ToFrozenDictionary(p => p.Key, p => p.Value.SimpleArrow);
    public static readonly FrozenDictionary<char, Dir> SimpleArrowFlipped = _cache.Where(p => p.Value.SimpleArrow != _emptySimpleArrow)
                                                                        .ToFrozenDictionary(p => p.Value.SimpleArrow, p => p.Key);

    public static readonly FrozenDictionary<Dir, Dir> RotateCW45 =
        new Dictionary<Dir, Dir>
        {
            [Dir.None] = Dir.None,
            [Dir.North] = Dir.NorthEast,
            [Dir.NorthEast] = Dir.East,
            [Dir.East] = Dir.SouthEast,
            [Dir.SouthEast] = Dir.South,
            [Dir.South] = Dir.SouthWest,
            [Dir.SouthWest] = Dir.West,
            [Dir.West] = Dir.NorthWest,
            [Dir.NorthWest] = Dir.North
        }.ToFrozenDictionary();

    public static readonly FrozenDictionary<Dir, Dir> RotateCW90 =
        new Dictionary<Dir, Dir>
        {
            [Dir.None] = Dir.None,
            [Dir.North] = Dir.East,
            [Dir.NorthEast] = Dir.SouthEast,
            [Dir.East] = Dir.South,
            [Dir.SouthEast] = Dir.SouthWest,
            [Dir.South] = Dir.West,
            [Dir.SouthWest] = Dir.NorthWest,
            [Dir.West] = Dir.North,
            [Dir.NorthWest] = Dir.NorthEast
        }.ToFrozenDictionary();

    public static readonly FrozenDictionary<Dir, Dir> RotateCW180 =
        new Dictionary<Dir, Dir>
        {
            [Dir.None] = Dir.None,
            [Dir.North] = Dir.South,
            [Dir.NorthEast] = Dir.SouthWest,
            [Dir.East] = Dir.West,
            [Dir.SouthEast] = Dir.NorthWest,
            [Dir.South] = Dir.North,
            [Dir.SouthWest] = Dir.NorthEast,
            [Dir.West] = Dir.East,
            [Dir.NorthWest] = Dir.SouthEast
        }.ToFrozenDictionary();

    public static readonly FrozenDictionary<Dir, Dir> RotateCCW45 =
        new Dictionary<Dir, Dir>
        {
            [Dir.None] = Dir.None,
            [Dir.North] = Dir.NorthWest,
            [Dir.NorthEast] = Dir.North,
            [Dir.East] = Dir.NorthEast,
            [Dir.SouthEast] = Dir.East,
            [Dir.South] = Dir.SouthEast,
            [Dir.SouthWest] = Dir.South,
            [Dir.West] = Dir.SouthWest,
            [Dir.NorthWest] = Dir.West
        }.ToFrozenDictionary();

    public static readonly FrozenDictionary<Dir, Dir> RotateCCW90 =
        new Dictionary<Dir, Dir>
        {
            [Dir.None] = Dir.None,
            [Dir.North] = Dir.West,
            [Dir.NorthEast] = Dir.NorthWest,
            [Dir.East] = Dir.North,
            [Dir.SouthEast] = Dir.NorthEast,
            [Dir.South] = Dir.East,
            [Dir.SouthWest] = Dir.SouthEast,
            [Dir.West] = Dir.South,
            [Dir.NorthWest] = Dir.SouthWest
        }.ToFrozenDictionary();
}