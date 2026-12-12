using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Interfaces;

namespace AoC.Solid.Core.Input;

public abstract class EnumerableObjectInputProvider<T>(IEnumerableStringInputProvider stringInputProvider)
    : IEnumerableInputProvider<T>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;
    private IEnumerable<T> _objects = [];

    public IEnumerable<T> GetInput()
    {
        if (!_objects.Any())
        {
            _objects = _stringInputProvider.GetInput().Select(s => Parse(s));
        }
        return _objects;
    }

    protected abstract T Parse(string input);
}