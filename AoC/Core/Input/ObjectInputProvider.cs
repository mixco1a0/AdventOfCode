using System.Collections.Generic;
using AoC.Core.Interfaces;

namespace AoC.Core.Input;

public abstract class ObjectInputProvider<T>(IEnumerableStringInputProvider stringInputProvider) : IInputProvider<T>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;

    public T GetInput()
    {
        return Parse(_stringInputProvider.GetInput());
    }

    protected abstract T Parse(IEnumerable<string> input);
}
