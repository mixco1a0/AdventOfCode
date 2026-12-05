using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math;

namespace AoC.Solid.Solutions.Y2026;

public class Day02Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 2;
    public int Year => 2026;
    private static readonly string _colors = "roygbv";
    private static readonly string _colorPriority = "rvbgyo";

    private record Target(int Index, int Count);
    private readonly Dictionary<string, Target> _colorToColorCache = [];

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        _colorToColorCache.Clear();
        int index = 0;
        int total = 0;
        foreach (char targetColor in stringInputProvider.GetInput().First())
        {
            char curColor = _colors[index];
            if (curColor == targetColor)
            {
                total += _colors.Length;
                continue;
            }

            string sourceDestination = new([curColor, targetColor]);
            if (_colorToColorCache.TryGetValue(sourceDestination, out Target? target))
            {
                index = target.Index;
                total += target.Count;
            }
            else
            {
                int targetIndex = _colors.IndexOf(targetColor);
                int targetCount = Int.Mod(targetIndex - index, _colors.Length);
                _colorToColorCache[sourceDestination] = new(targetIndex, targetCount);
                index = targetIndex;
                total += targetCount;
            }
        }
        return total.ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        string working = stringInputProvider.GetInput().First();
        char curColor = 'r';
        int total = 0;
        foreach (char c in _colorPriority)
        {
            if (working.Contains(c))
            {
                if (c != curColor)
                {
                    working = working.Remove(working.IndexOf(c), 1);
                    total += Int.Mod(_colors.IndexOf(c) - _colors.IndexOf(curColor), _colors.Length);
                }
                string adjusted = working.Replace($"{c}", string.Empty);
                total += (working.Length - adjusted.Length) * _colors.Length;
                working = adjusted;
                curColor = c;
            }
        }
        return total.ToString();
    }
}