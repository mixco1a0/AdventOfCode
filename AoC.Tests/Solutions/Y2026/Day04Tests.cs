using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Services;
using AoC.Solid.Solutions.Y2026;
using Xunit.Abstractions;

namespace AoC.Tests.Solutions.Y2026;

public class Day04Tests(ITestOutputHelper output) : IDisposable
{
    private readonly TextWriter _originalOut = Console.Out;
    private readonly StringWriter _stringWriter = new();
    private readonly int _day = 4;
    private readonly int _year = 2026;

#region Part One
    private void PartOneTestShared(string rawInput, string expectedOutput)
    {
        Console.SetOut(_stringWriter);

        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day04Solution daySolution = new();
        string actualOutput = daySolution.SolvePart1(stringInputProvider);

        string capturedText = _stringWriter.ToString();
        output.WriteLine(capturedText);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartOneTest0()
    {
        const string rawInput = @"?rr
???ro?o
???rr?
??b?bb
b?o?y??y
roygbv";
        const string expectedOutput = "14";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest1()
    {
        const string rawInput = @"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???";
        const string expectedOutput = "16";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day04Solution daySolution = new();
        string output = daySolution.SolvePart1(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 1);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion

#region Part Two
    private void PartTwoTestShared(string rawInput, string expectedOutput)
    {
        Console.SetOut(_stringWriter);

        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day04Solution daySolution = new();
        string actualOutput = daySolution.SolvePart2(stringInputProvider);

        string capturedText = _stringWriter.ToString();
        output.WriteLine(capturedText);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartTwoTest1()
    {
        const string rawInput = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";
        const string expectedOutput = "16";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day04Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 2);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
#endregion

    public void Dispose()
    {
        Console.SetOut(_originalOut);
        _stringWriter.Dispose();
        GC.SuppressFinalize(this);
    }
}