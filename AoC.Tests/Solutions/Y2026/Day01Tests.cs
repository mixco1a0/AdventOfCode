using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Services;
using AoC.Solid.Solutions.Y2026;

namespace AoC.Tests.Solutions.Y2026;

public class Day01Tests
{
    private readonly int _day = 1;
    private readonly int _year = 2026;

#region Part One
    private static void PartOneTestShared(string rawInput, string expectedOutput)
    {
        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day01Solution daySolution = new();
        string actualOutput = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartOneTest1()
    {
        const string rawInput = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";
        const string expectedOutput = "186276";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day01Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 1);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion

#region Part Two
    private static void PartTwoTestShared(string rawInput, string expectedOutput)
    {
        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day01Solution daySolution = new();
        string actualOutput = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartTwoTest1()
    {
        const string rawInput = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";
        const string expectedOutput = "193050";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day01Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 2);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion
}