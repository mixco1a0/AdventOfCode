using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Services;
using AoC.Solutions.Y2026;
using Xunit.Abstractions;

namespace AoC.Tests.Solutions.Y2026;

public class Day09Tests(ITestOutputHelper output) : IDisposable
{
    private readonly TextWriter _originalOut = Console.Out;
    private readonly StringWriter _stringWriter = new();
    private readonly int _day = 9;
    private readonly int _year = 2026;

#region Part One
    private void PartOneTestShared(string rawInput, string expectedOutput)
    {
        Console.SetOut(_stringWriter);

        IEnumerableStringInputProvider stringInputProvider = new InlineInputProvider(rawInput);
        Day09Solution daySolution = new();
        string actualOutput = daySolution.SolvePart1(stringInputProvider);

        string capturedText = _stringWriter.ToString();
        output.WriteLine(capturedText);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartOneTest1()
    {
        const string rawInput = @"...#..
......
F...F.
L..7..
......
...#..";
        const string expectedOutput = "290521";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest2()
    {
        const string rawInput = @"F-7
|#|
L-J";
        const string expectedOutput = "50104";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneTest3()
    {
        const string rawInput = @"..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........";
        const string expectedOutput = "1853455";
        PartOneTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartOneInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day09Solution daySolution = new();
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
        Day09Solution daySolution = new();
        string actualOutput = daySolution.SolvePart2(stringInputProvider);

        string capturedText = _stringWriter.ToString();
        output.WriteLine(capturedText);

        Assert.Equal(expectedOutput, actualOutput);
    }

    [Fact]
    public void PartTwoTest1()
    {
        const string rawInput = @"F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ";
        const string expectedOutput = "662985";
        PartTwoTestShared(rawInput, expectedOutput);
    }

    [Fact]
    public void PartTwoTest2()
    {
        const string rawInput = @"F7F-.....7
|||F..|L..
..||FJL-..
...LJF-..J
L..7#L..-7
F..JF-.F7|
|F7#L..|||
|||F...JLJ
||||..---7
LJLJL----J";
        const string expectedOutput = "2663193";
        PartTwoTestShared(rawInput, expectedOutput);
    }

/*
    [Fact]
    public void PartTwoInput()
    {
        IEnumerableStringInputProvider stringInputProvider = InputService.GetInputProvider(_year, _day);
        Day09Solution daySolution = new();
        string output = daySolution.SolvePart2(stringInputProvider);

        string expectedOutput = OutputService.GetOutput(_year, _day, 2);
        Assert.False(string.IsNullOrEmpty(expectedOutput));

        Assert.Equal(expectedOutput, output);
    }
*/
#endregion

    public void Dispose()
    {
        Console.SetOut(_originalOut);
        _stringWriter.Dispose();
        GC.SuppressFinalize(this);
    }
}