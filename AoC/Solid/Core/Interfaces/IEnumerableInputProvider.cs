using System.Collections.Generic;

namespace AoC.Solid.Core.Interfaces;

public interface IEnumerableInputProvider<T> : IInputProvider<IEnumerable<T>>
{
    public new IEnumerable<T> GetInput();
}