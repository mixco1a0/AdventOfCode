using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Services;
using AoC.Solid.Solutions.Y2026;

namespace AoC.Tests.Solutions.Y2026;

public class Day02Tests
{
    private readonly int _day = 2;
    private readonly int _year = 2026;

#region Part One
    private static void PartOneTestShared(string rawInput, string expectedOutput)
    {
        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string actualOutput = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartOneTest1()
    {
        const string rawInput = @"obbvb";
        const string expectedOutput = "16";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest2()
    {
        const string rawInput = @"roygbv";
        const string expectedOutput = "11";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest3()
    {
        const string rawInput = @"vbgyor";
        const string expectedOutput = "30";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest4()
    {
        const string rawInput = @"vvvvvv";
        const string expectedOutput = "35";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day02Solution daySolution = new();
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
        Day02Solution daySolution = new();
        string actualOutput = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartTwoTest1()
    {
        const string rawInput = @"rybryb";
        const string expectedOutput = "32";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoTest2()
    {
        const string rawInput = @"vrvbvg";
        const string expectedOutput = "33";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoTest3()
    {
        const string rawInput = @"groovyyoyo";
        const string expectedOutput = "55";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoTest4()
    {
        const string rawInput = @"roygbvroygbvroygbv";
        const string expectedOutput = "103";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 2);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion
}