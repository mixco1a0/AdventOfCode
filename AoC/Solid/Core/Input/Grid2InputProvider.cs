using System;
using System.Collections.Generic;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Core.Input;

public class Grid2InputProvider<T>(IEnumerableStringInputProvider stringInputProvider, Func<IEnumerable<string>, Grid2<T>> parseFunc) : IInputProvider<Grid2<T>>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;
    private readonly Func<IEnumerable<string>, Grid2<T>> _parseFunc = parseFunc;
    private Grid2<T>? _grid = default;

    public Grid2<T> GetInput()
    {
        _grid ??= _parseFunc(_stringInputProvider.GetInput());
        return _grid;
    }
}