using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace AoC.Utils.Math2D;

public record Grid2Node<T>(T Value, Vec2 Vec2);

public class Grid2<T> : IEnumerable<Grid2Node<T>>
{
    protected T[,] _array;
    public int MaxCol => _array.GetLength(1);
    public int MaxRow => _array.GetLength(0);

    public static Vec2 InvalidIndex => new(-1, -1);

    public Grid2()
    {
        _array = new T[1, 1];
    }

    public Grid2(int maxSize)
    {
        _array = new T[maxSize, maxSize];
    }

    public Grid2(int maxCols, int maxRows)
    {
        _array = new T[maxRows, maxCols];
    }

    public Grid2(T[,] array)
    {
        _array = (T[,])array.Clone();
    }

    public Grid2(Grid2<T> grid)
    {
        _array = (T[,])grid._array.Clone();
    }

    public T this[int col, int row]
    {
        get => _array[row, col];
        set => _array[row, col] = value;
    }

    public T this[Vec2 vec2]
    {
        get => _array[vec2.Y, vec2.X];
        set => _array[vec2.Y, vec2.X] = value;
    }

    public bool Contains(int col, int row)
    {
        return col >= 0 && col < MaxCol && row >= 0 && row < MaxRow;
    }

    public bool Contains(Vec2 vec2)
    {
        return Contains(vec2.X, vec2.Y);
    }

    public void RotateClockwise()
    {
        T[,] rotated = new T[MaxCol, MaxRow];

        for (int _r = 0; _r < MaxRow; ++_r)
        {
            for (int _c = 0; _c < MaxCol; ++_c)
            {
                rotated[_c, _r] = _array[MaxRow - 1 - _r, _c];
            }
        }

        _array = rotated;
    }

    public void RotateCounterClockwise()
    {
        T[,] rotated = new T[MaxCol, MaxRow];

        for (int _r = 0; _r < MaxRow; ++_r)
        {
            for (int _c = 0; _c < MaxCol; ++_c)
            {
                rotated[_c, _r] = _array[_r, MaxCol - 1 - _c];
            }
        }

        _array = rotated;
    }

    public void FlipHorizontal()
    {
        for (int _r = 0; _r < MaxRow; ++_r)
        {
            for (int _c = 0; _c < MaxCol / 2; ++_c)
            {
                (_array[_r, _c], _array[_r, MaxCol - 1 - _c]) = (_array[_r, MaxCol - 1 - _c], _array[_r, _c]);
            }
        }
    }

    public void FlipVertical()
    {
        for (int _c = 0; _c < MaxCol; ++_c)
        {
            for (int _r = 0; _r < MaxRow / 2; ++_r)
            {
                (_array[_r, _c], _array[MaxRow - 1 - _r, _c]) = (_array[MaxRow - 1 - _r, _c], _array[_r, _c]);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerator<Grid2Node<T>> GetEnumerator()
    {
        for (int _r = 0; _r < MaxRow; ++_r)
        {
            for (int _c = 0; _c < MaxCol; ++_c)
            {
                yield return new(_array[_r, _c], new(_c, _r));
            }
        }
    }
    
    public IEnumerable<T> Cast()
    {
        return _array.Cast<T>();
    }
}