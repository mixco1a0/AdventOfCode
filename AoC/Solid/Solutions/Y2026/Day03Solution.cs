using System;
using System.Collections.Generic;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Solutions.Y2026;

public class Day03Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 3;
    public int Year => 2026;
    private readonly char _tree = '#';

    private record Square(Vec2[] Vec2s);

    private HashSet<Vec2> ParseTrees(IEnumerable<string> strings, out int maxRow, out int maxCol)
    {
        maxRow = 0;
        maxCol = 0;
        HashSet<Vec2> trees = [];
        int curRow = 0;
        foreach (string s in strings)
        {
            int curCol = 0;
            foreach (char c in s)
            {
                if (c == _tree)
                {
                    trees.Add(new(curCol, curRow));
                }
                maxCol = int.Max(curCol, maxCol);
                ++curCol;
            }
            maxRow = int.Max(curRow, maxRow);
            ++curRow;
        }
        return trees;
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        //CharGrid2InputProvider charGrid2InputProvider = new(stringInputProvider);
        //Grid2<char> grid = charGrid2InputProvider.GetInput();
        int treeCount = 0;
        HashSet<Vec2> trees = ParseTrees(stringInputProvider.GetInput(), out int maxRow, out int maxCol);
        foreach (Vec2 tree in trees)
        {
            for (int x = tree.X + 1; x <= maxCol; ++x)
            {
                if (trees.TryGetValue(new Vec2(x, tree.Y), out _))
                {
                    int len = x - tree.X;
                    if (trees.Contains(new(tree.X, tree.Y + len)) && trees.Contains(new(tree.X + len, tree.Y + len)))
                    {
                        ++treeCount;
                    }
                }
            }
        }
        return treeCount.ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}