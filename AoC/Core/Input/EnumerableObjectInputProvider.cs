using System.Collections.Generic;
using System.Linq;
using AoC.Core.Interfaces;

namespace AoC.Core.Input;

public abstract class EnumerableObjectInputProvider<T>(IEnumerableStringInputProvider stringInputProvider)
    : IEnumerableInputProvider<T>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;

    public IEnumerable<T> GetInput()
    {
        return _stringInputProvider.GetInput().Select(Parse);
    }

    protected abstract T Parse(string input);
}
