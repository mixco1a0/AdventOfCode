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
    All = North | East | South | West,
}

public static class Map
{
    public static readonly Dir[] Cardinal = [Dir.North, Dir.East, Dir.South, Dir.West];

    public static readonly Dir[] Ordinal = [Dir.NorthEast, Dir.SouthEast, Dir.SouthWest, Dir.NorthWest];

    public static readonly Dir[] All =
    [
        Dir.North,
        Dir.NorthEast,
        Dir.East,
        Dir.SouthEast,
        Dir.South,
        Dir.SouthWest,
        Dir.West,
        Dir.NorthWest,
    ];

    private const char _emptySimpleArrow = '_';

    /// <summary>
    /// NorthWest (-1, -1) | North     ( 0, -1) | NorthEast ( 1, -1)
    /// West      (-1,  0) | None      ( 0,  0) | East      ( 1,  0)
    /// SouthWest (-1,  1) | South     ( 0,  1) | SouthEast ( 1,  1)
    /// </summary>
    private record Node(Dir Dir, Vec2 Vec2, char Arrow, char SimpleArrow = _emptySimpleArrow);

    private static readonly FrozenDictionary<Dir, Node> _cache = FrozenDictionary.Create<Dir, Node>([
        new(Dir.None, new Node(Dir.None, new(), '.', '.')),
        new(Dir.North, new(Dir.North, new(0, -1), '↑', '^')),
        new(Dir.NorthEast, new(Dir.NorthEast, new(1, -1), '↗')),
        new(Dir.East, new(Dir.East, new(1, 0), '→', '>')),
        new(Dir.SouthEast, new(Dir.SouthEast, new(1, 1), '↘')),
        new(Dir.South, new(Dir.South, new(0, 1), '↓', 'v')),
        new(Dir.SouthWest, new(Dir.SouthWest, new(-1, 1), '↙')),
        new(Dir.West, new(Dir.West, new(-1, 0), '←', '<')),
        new(Dir.NorthWest, new(Dir.NorthWest, new(-1, -1), '↖')),
    ]);

    public static readonly FrozenDictionary<Dir, Vec2> Neighbor = _cache.ToFrozenDictionary(
        iter => iter.Key,
        iter => iter.Value.Vec2
    );

    public static readonly FrozenDictionary<Dir, char> Arrow = _cache.ToFrozenDictionary(
        iter => iter.Key,
        iter => iter.Value.Arrow
    );

    public static readonly FrozenDictionary<Dir, char> SimpleArrow = _cache
        .Where(p => p.Value.SimpleArrow != _emptySimpleArrow)
        .ToFrozenDictionary(p => p.Key, p => p.Value.SimpleArrow);

    public static readonly FrozenDictionary<char, Dir> SimpleArrowFlipped = _cache
        .Where(p => p.Value.SimpleArrow != _emptySimpleArrow)
        .ToFrozenDictionary(p => p.Value.SimpleArrow, p => p.Key);

    public static readonly FrozenDictionary<Dir, Dir> RotateCW45 = FrozenDictionary.Create<Dir, Dir>([
        new(Dir.None, Dir.None),
        new(Dir.North, Dir.NorthEast),
        new(Dir.NorthEast, Dir.East),
        new(Dir.East, Dir.SouthEast),
        new(Dir.SouthEast, Dir.South),
        new(Dir.South, Dir.SouthWest),
        new(Dir.SouthWest, Dir.West),
        new(Dir.West, Dir.NorthWest),
        new(Dir.NorthWest, Dir.North),
    ]);

    public static readonly FrozenDictionary<Dir, Dir> RotateCW90 = FrozenDictionary.Create<Dir, Dir>([
        new(Dir.None, Dir.None),
        new(Dir.North, Dir.East),
        new(Dir.NorthEast, Dir.SouthEast),
        new(Dir.East, Dir.South),
        new(Dir.SouthEast, Dir.SouthWest),
        new(Dir.South, Dir.West),
        new(Dir.SouthWest, Dir.NorthWest),
        new(Dir.West, Dir.North),
        new(Dir.NorthWest, Dir.NorthEast),
    ]);

    public static readonly FrozenDictionary<Dir, Dir> RotateCW180 = FrozenDictionary.Create<Dir, Dir>([
        new(Dir.None, Dir.None),
        new(Dir.North, Dir.South),
        new(Dir.NorthEast, Dir.SouthWest),
        new(Dir.East, Dir.West),
        new(Dir.SouthEast, Dir.NorthWest),
        new(Dir.South, Dir.North),
        new(Dir.SouthWest, Dir.NorthEast),
        new(Dir.West, Dir.East),
        new(Dir.NorthWest, Dir.SouthEast),
    ]);

    public static readonly FrozenDictionary<Dir, Dir> RotateCCW45 = FrozenDictionary.Create<Dir, Dir>([
        new(Dir.None, Dir.None),
        new(Dir.North, Dir.NorthWest),
        new(Dir.NorthEast, Dir.North),
        new(Dir.East, Dir.NorthEast),
        new(Dir.SouthEast, Dir.East),
        new(Dir.South, Dir.SouthEast),
        new(Dir.SouthWest, Dir.South),
        new(Dir.West, Dir.SouthWest),
        new(Dir.NorthWest, Dir.West),
    ]);

    public static readonly FrozenDictionary<Dir, Dir> RotateCCW90 = FrozenDictionary.Create<Dir, Dir>([
        new(Dir.None, Dir.None),
        new(Dir.North, Dir.West),
        new(Dir.NorthEast, Dir.NorthWest),
        new(Dir.East, Dir.North),
        new(Dir.SouthEast, Dir.NorthEast),
        new(Dir.South, Dir.East),
        new(Dir.SouthWest, Dir.SouthEast),
        new(Dir.West, Dir.South),
        new(Dir.NorthWest, Dir.SouthWest),
    ]);
}
