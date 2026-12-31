using AoC.Core.Input;
using AoC.Utils.Math2D;

namespace AoC.Tests.Utils.Math2D;

public class GridTests
{
    private readonly int[,] _rawGrid3x2 = { { 1, 2, 3 }, { 4, 5, 6 } };

    [Fact]
    public void GridDimensionsDefaultInitialization()
    {
        Grid2<int> grid = new();
        Assert.Equal(1, grid.MaxCol);
        Assert.Equal(1, grid.MaxRow);
    }

    [Fact]
    public void GridDimensionsRowColInitialization()
    {
        Grid2<int> grid = new(3, 2);
        Assert.Equal(3, grid.MaxCol);
        Assert.Equal(2, grid.MaxRow);
    }

    [Fact]
    public void GridDimensionsArrayInitialization()
    {
        Grid2<int> grid = new(_rawGrid3x2);
        Assert.Equal(3, grid.MaxCol);
        Assert.Equal(2, grid.MaxRow);
    }

    [Fact]
    public void GridRowColAccess()
    {
        Grid2<int> grid = new(_rawGrid3x2);

        Assert.Equal(1, grid[0, 0]);
        Assert.Equal(2, grid[1, 0]);
        Assert.Equal(3, grid[2, 0]);
        Assert.Equal(4, grid[0, 1]);
        Assert.Equal(5, grid[1, 1]);
        Assert.Equal(6, grid[2, 1]);
    }

    [Fact]
    public void GridVec2Access()
    {
        Grid2<int> grid = new(_rawGrid3x2);

        Assert.Equal(1, grid[new(0, 0)]);
        Assert.Equal(2, grid[new(1, 0)]);
        Assert.Equal(3, grid[new(2, 0)]);
        Assert.Equal(4, grid[new(0, 1)]);
        Assert.Equal(5, grid[new(1, 1)]);
        Assert.Equal(6, grid[new(2, 1)]);
    }

    [Fact]
    public void GridRowColContains()
    {
        Grid2<int> grid = new(_rawGrid3x2);

        Assert.True(grid.Contains(0, 0));
        Assert.True(grid.Contains(2, 0));
        Assert.True(grid.Contains(0, 1));
        Assert.True(grid.Contains(2, 1));

        Assert.False(grid.Contains(-1, 0));
        Assert.False(grid.Contains(0, -1));
        Assert.False(grid.Contains(-1, -1));

        Assert.False(grid.Contains(3, 0));
        Assert.False(grid.Contains(0, 2));
        Assert.False(grid.Contains(3, 2));
    }

    [Fact]
    public void GridVec2Contains()
    {
        Grid2<int> grid = new(_rawGrid3x2);

        Assert.True(grid.Contains(new(0, 0)));
        Assert.True(grid.Contains(new(2, 0)));
        Assert.True(grid.Contains(new(0, 1)));
        Assert.True(grid.Contains(new(2, 1)));

        Assert.False(grid.Contains(new(-1, 0)));
        Assert.False(grid.Contains(new(0, -1)));
        Assert.False(grid.Contains(new(-1, -1)));

        Assert.False(grid.Contains(new(3, 0)));
        Assert.False(grid.Contains(new(0, 2)));
        Assert.False(grid.Contains(new(3, 2)));
    }

    [Fact]
    public void GridChar()
    {
        string stringGrid = @"123
456";
        InlineInputProvider inlineInputProvider = new(stringGrid);
        CharGrid2InputProvider charGrid2InputProvider = new(inlineInputProvider);
        Grid2<char> grid = charGrid2InputProvider.GetInput();
        
        Assert.Equal('1', grid[0, 0]);
        Assert.Equal('2', grid[1, 0]);
        Assert.Equal('3', grid[2, 0]);
        Assert.Equal('4', grid[0, 1]);
        Assert.Equal('5', grid[1, 1]);
        Assert.Equal('6', grid[2, 1]);
    }

    [Fact]
    public void GridRotateClockwiseSquare()
    {
        string stringGrid = @"123
456
789";
        InlineInputProvider inlineInputProvider = new(stringGrid);
        CharGrid2InputProvider charGrid2InputProvider = new(inlineInputProvider);
        Grid2<char> grid = charGrid2InputProvider.GetInput();
        grid.RotateClockwise();
        
        Assert.Equal('7', grid[0, 0]);
        Assert.Equal('4', grid[1, 0]);
        Assert.Equal('1', grid[2, 0]);
        Assert.Equal('8', grid[0, 1]);
        Assert.Equal('5', grid[1, 1]);
        Assert.Equal('2', grid[2, 1]);
        Assert.Equal('9', grid[0, 2]);
        Assert.Equal('6', grid[1, 2]);
        Assert.Equal('3', grid[2, 2]);
    }

    [Fact]
    public void GridRotateClockwiseRectangle()
    {
        Grid2<int> grid = new(_rawGrid3x2);
        grid.RotateClockwise();
        
        Assert.Equal(4, grid[0, 0]);
        Assert.Equal(1, grid[1, 0]);
        Assert.Equal(5, grid[0, 1]);
        Assert.Equal(2, grid[1, 1]);
        Assert.Equal(6, grid[0, 2]);
        Assert.Equal(3, grid[1, 2]);
    }

    [Fact]
    public void GridRotateCounterClockwiseSquare()
    {
        string stringGrid = @"123
456
789";
        InlineInputProvider inlineInputProvider = new(stringGrid);
        CharGrid2InputProvider charGrid2InputProvider = new(inlineInputProvider);
        Grid2<char> grid = charGrid2InputProvider.GetInput();
        grid.RotateCounterClockwise();
        
        Assert.Equal('3', grid[0, 0]);
        Assert.Equal('6', grid[1, 0]);
        Assert.Equal('9', grid[2, 0]);
        Assert.Equal('2', grid[0, 1]);
        Assert.Equal('5', grid[1, 1]);
        Assert.Equal('8', grid[2, 1]);
        Assert.Equal('1', grid[0, 2]);
        Assert.Equal('4', grid[1, 2]);
        Assert.Equal('7', grid[2, 2]);
    }

    [Fact]
    public void GridRotateCounterClockwiseRectangle()
    {
        Grid2<int> grid = new(_rawGrid3x2);
        grid.RotateCounterClockwise();
        
        Assert.Equal(3, grid[0, 0]);
        Assert.Equal(6, grid[1, 0]);
        Assert.Equal(2, grid[0, 1]);
        Assert.Equal(5, grid[1, 1]);
        Assert.Equal(1, grid[0, 2]);
        Assert.Equal(4, grid[1, 2]);
    }

    [Fact]
    public void GridFlipHorizontal()
    {
        string stringGrid = @"123
456
789";
        InlineInputProvider inlineInputProvider = new(stringGrid);
        CharGrid2InputProvider charGrid2InputProvider = new(inlineInputProvider);
        Grid2<char> grid = charGrid2InputProvider.GetInput();
        grid.FlipHorizontal();
        
        Assert.Equal('3', grid[0, 0]);
        Assert.Equal('2', grid[1, 0]);
        Assert.Equal('1', grid[2, 0]);
        Assert.Equal('6', grid[0, 1]);
        Assert.Equal('5', grid[1, 1]);
        Assert.Equal('4', grid[2, 1]);
        Assert.Equal('9', grid[0, 2]);
        Assert.Equal('8', grid[1, 2]);
        Assert.Equal('7', grid[2, 2]);
    }

    [Fact]
    public void GridFlipVertical()
    {
        string stringGrid = @"123
456
789";
        InlineInputProvider inlineInputProvider = new(stringGrid);
        CharGrid2InputProvider charGrid2InputProvider = new(inlineInputProvider);
        Grid2<char> grid = charGrid2InputProvider.GetInput();
        grid.FlipVertical();
        
        Assert.Equal('7', grid[0, 0]);
        Assert.Equal('8', grid[1, 0]);
        Assert.Equal('9', grid[2, 0]);
        Assert.Equal('4', grid[0, 1]);
        Assert.Equal('5', grid[1, 1]);
        Assert.Equal('6', grid[2, 1]);
        Assert.Equal('1', grid[0, 2]);
        Assert.Equal('2', grid[1, 2]);
        Assert.Equal('3', grid[2, 2]);
    }

    [Fact]
    public void GridVec2Enumerator()
    {
        Grid2<int> grid = new(_rawGrid3x2);
        IEnumerator<Grid2Iter<int>> enumerator = grid.GetEnumerator();
        
        Assert.True(enumerator.MoveNext());
        Assert.Equal(0, enumerator.Current.Vec2.X);
        Assert.Equal(0, enumerator.Current.Vec2.Y);
        Assert.Equal(1, enumerator.Current.Value);
        Assert.Equal(1, grid[enumerator.Current.Vec2]);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, enumerator.Current.Vec2.X);
        Assert.Equal(0, enumerator.Current.Vec2.Y);
        Assert.Equal(2, enumerator.Current.Value);
        Assert.Equal(2, grid[enumerator.Current.Vec2]);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(2, enumerator.Current.Vec2.X);
        Assert.Equal(0, enumerator.Current.Vec2.Y);
        Assert.Equal(3, enumerator.Current.Value);
        Assert.Equal(3, grid[enumerator.Current.Vec2]);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(0, enumerator.Current.Vec2.X);
        Assert.Equal(1, enumerator.Current.Vec2.Y);
        Assert.Equal(4, enumerator.Current.Value);
        Assert.Equal(4, grid[enumerator.Current.Vec2]);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, enumerator.Current.Vec2.X);
        Assert.Equal(1, enumerator.Current.Vec2.Y);
        Assert.Equal(5, enumerator.Current.Value);
        Assert.Equal(5, grid[enumerator.Current.Vec2]);

        Assert.True(enumerator.MoveNext());
        Assert.Equal(2, enumerator.Current.Vec2.X);
        Assert.Equal(1, enumerator.Current.Vec2.Y);
        Assert.Equal(6, enumerator.Current.Value);
        Assert.Equal(6, grid[enumerator.Current.Vec2]);
        
        Assert.False(enumerator.MoveNext());
    }
}