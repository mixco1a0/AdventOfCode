namespace AoC.Solid.Core.Interfaces;

public interface IDaySolution
{
    int Version { get; }
    int Day { get; }
    int Year { get; }

    string SolvePart1(IEnumerableStringInputProvider stringInputProvider);
    string SolvePart2(IEnumerableStringInputProvider stringInputProvider);
}