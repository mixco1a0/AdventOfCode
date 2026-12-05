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
    [Fact]
    public void PartOneTest1()
    {
        const string rawInput = @"obbvb";
        const string expectedOutput = "16";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartOneTest2()
    {
        const string rawInput = @"roygbv";
        const string expectedOutput = "11";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartOneTest3()
    {
        const string rawInput = @"vbgyor";
        const string expectedOutput = "30";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartOneTest4()
    {
        const string rawInput = @"vvvvvv";
        const string expectedOutput = "35";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartOneInput()
    {
        IStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 1);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion

#region Part Two
    [Fact]
    public void PartTwoTest1()
    {
        const string rawInput = @"rybryb";
        const string expectedOutput = "32";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartTwoTest2()
    {
        const string rawInput = @"vrvbvg";
        const string expectedOutput = "33";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartTwoTest3()
    {
        const string rawInput = @"groovyyoyo";
        const string expectedOutput = "55";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartTwoTest4()
    {
        const string rawInput = @"roygbvroygbvroygbv";
        const string expectedOutput = "103";

        IStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void PartTwoInput()
    {
        IStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day02Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 2);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion
}