using System;
using System.Collections.Generic;
using System.Linq;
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

    private record Square(Vec2 Q1, Vec2 Q2, Vec2 Q3, Vec2 Q4);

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
        int treeCount = 0;
        HashSet<Vec2> trees = ParseTrees(stringInputProvider.GetInput(), out int maxRow, out int maxCol);
        foreach (Vec2 tree in trees)
        {
            foreach (Vec2 corner in trees.Where(t => t.X > tree.X && t.Y == tree.Y))
            {
                int len = corner.X - tree.X;
                if (trees.Contains(new(tree.X, tree.Y + len)) && trees.Contains(new(tree.X + len, tree.Y + len)))
                {
                    ++treeCount;
                }
            }
        }
        return treeCount.ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        HashSet<Square> squares = [];
        HashSet<Vec2> trees = ParseTrees(stringInputProvider.GetInput(), out int maxRow, out int maxCol);
        foreach (Vec2 tree in trees)
        {
            foreach (Vec2 corner in trees.Where(t => t != tree && t.X >= tree.X && t.Y >= tree.Y))
            {
                int xLen = corner.X - tree.X;
                int yLen = corner.Y - tree.Y;

                Vec2 c3 = new(corner.X - yLen, corner.Y + xLen);
                Vec2 c4 = new(tree.X - yLen, tree.Y + xLen);
                if (trees.Contains(c3) && trees.Contains(c4))
                {
                    Vec2[] vec2s = [tree, corner, c3, c4];
                    vec2s.Sort();
                    Square square = new(vec2s[0], vec2s[1], vec2s[2], vec2s[3]);
                    if (!squares.Contains(square))
                    {
                        Console.WriteLine($"test {square.Q1} -> {square.Q2} -> {square.Q3} -> {square.Q4}");
                        squares.Add(square);
                    }
                }
            }
        }
        return squares.Count.ToString();
    }
}