using AoC.Solid.Utils.Algorithms;
using AoC.Solid.Utils.Math;

namespace AoC.Tests.Utils.Math;

public class LinearSolverTests
{
    [Fact]
    public void FourUnknowns()
    {
        double[,] matrix = new double[,]
        {
            { 0,  2,  1, -1, 8.0 },
            { 1,  1,  1,  1, 7.0 },
            { 2, -1,  0,  3, 4.0 },
            { 1,  3, -2,  2, 5.5 }
        };
        double[] solved = LinearSolver.Solve(matrix);

        Assert.Equal(9.25, solved[0], LinearSolver.Epsilon);
        Assert.Equal(1.75, solved[1], LinearSolver.Epsilon);
        Assert.Equal(0.25, solved[2], LinearSolver.Epsilon);
        Assert.Equal(-4.25, solved[3], LinearSolver.Epsilon);
    }

    [Fact]
    public void FiveUnknownsFreeVariables()
    {
        double[,] matrix = new double[,]
        {
            { 0,  2,  1, -1, 0, 8.0 },
            { 1,  1,  1,  1, 0, 7.0 },
            { 2, -1,  0,  3, 0, 4.0 },
            { 1,  3, -2,  2, 0, 5.5 },
            { 0,  0,  0,  1, 1, -4.5 } // d + e = -4.5 -> forces e = -0.25
        };
        double[] solved = LinearSolver.Solve(matrix);


        Assert.Equal(9.25, solved[0], LinearSolver.Epsilon);
        Assert.Equal(1.75, solved[1], LinearSolver.Epsilon);
        Assert.Equal(0.25, solved[2], LinearSolver.Epsilon);
        Assert.Equal(-4.25, solved[3], LinearSolver.Epsilon);
        Assert.Equal(-0.25, solved[4], LinearSolver.Epsilon);
    }

    [Fact]
    public void SevenEquationsSixVariables()
    {
        double[,] matrix = new double[,]
        {
            {  0,  0,  0,  2, -1,  0,   7.50 },
            {  0,  3,  0, -1,  2,  0, -17.25 },
            {  2, -1,  0,  1,  0,  0,  10.75 },
            {  0,  0,  2,  0,  0,  4,  10.00 },
            {  1,  2,  0,  0, -3,  0,  12.50 },
            {  2, -1,  0,  3, -1,  0,  18.25 },
            { -4,  1,  0,  2,  1,  0, -17.75 }
        };
        double[] solved = LinearSolver.Solve(matrix);

        Assert.Equal(3.5, solved[0], LinearSolver.Epsilon);
        Assert.Equal(-2.25, solved[1], LinearSolver.Epsilon);
        Assert.Equal(1.5, solved[3], LinearSolver.Epsilon);
        Assert.Equal(-4.5, solved[4], LinearSolver.Epsilon);

        var validOutcomes = new[] { (2.0, 0.0), (5.0, 0.0) };
        Assert.Contains(validOutcomes, expected =>
            System.Math.Abs(expected.Item1 - solved[2]) <= LinearSolver.Epsilon &&
            System.Math.Abs(expected.Item2 - solved[5]) <= LinearSolver.Epsilon);
    }
}

