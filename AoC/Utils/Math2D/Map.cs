using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using AoC.Utils.Math;

namespace AoC.Utils.Math2D;

public enum Dir : short
{
    None = -1,
    North,
    NorthEast,
    East,
    SouthEast,
    South,
    SouthWest,
    West,
    NorthWest,
    Max = NorthWest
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
    public static readonly FrozenDictionary<Dir, Dir> RotateCW45 = _cache.ToFrozenDictionary(p => p.Key, p => (Dir)Int.Mod((int)p.Key + 1, (int)Dir.Max));
    public static readonly FrozenDictionary<Dir, Dir> RotateCW90 = _cache.ToFrozenDictionary(p => p.Key, p => (Dir)Int.Mod((int)p.Key + 2, (int)Dir.Max));
    public static readonly FrozenDictionary<Dir, Dir> RotateCCW45 = _cache.ToFrozenDictionary(p => p.Key, p => (Dir)Int.Mod((int)p.Key - 1, (int)Dir.Max));
    public static readonly FrozenDictionary<Dir, Dir> RotateCCW90 = _cache.ToFrozenDictionary(p => p.Key, p => (Dir)Int.Mod((int)p.Key - 2, (int)Dir.Max));
}