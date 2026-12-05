using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Interfaces;

namespace AoC.Solid.Solutions.Y2026;

public class Day01Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 1;
    public int Year => 2026;

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        List<KeyValuePair<string, int>> all = [.. stringInputProvider.GetInput().CountBy(s => s)];
        all.Sort((a, b) => b.Value.CompareTo(a.Value));
        return all.Take(3).Aggregate(1, (acc, x) => acc * int.Parse(x.Key)).ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        List<KeyValuePair<string, int>> all = [.. stringInputProvider.GetInput().CountBy(s => s)];
        all.Sort((a, b) => a.Value.CompareTo(b.Value));
        return all.Take(3).Aggregate(1, (acc, x) => acc * int.Parse(x.Key)).ToString();
    }
}