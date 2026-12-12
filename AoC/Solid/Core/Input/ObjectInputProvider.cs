using System.Collections.Generic;
using AoC.Solid.Core.Interfaces;

namespace AoC.Solid.Core.Input;

public abstract class ObjectInputProvider<T>(IEnumerableStringInputProvider stringInputProvider) : IInputProvider<T>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;
    private T? _object = default;

    public T GetInput()
    {
        _object ??= Parse(_stringInputProvider.GetInput());
        return _object;
    }

    protected abstract T Parse(IEnumerable<string> input);
}