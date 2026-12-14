using System.Collections.Generic;

namespace AoC.Core.Interfaces;

public interface IEnumerableInputProvider<T> : IInputProvider<IEnumerable<T>>
{
    public new IEnumerable<T> GetInput();
}