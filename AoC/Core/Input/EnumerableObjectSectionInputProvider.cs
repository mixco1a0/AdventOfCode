using System.Collections.Generic;
using AoC.Core.Interfaces;

namespace AoC.Core.Input;

/*
public class CustomClass
{
    private record CustomRecord(Grid2<char> Grid);

    private class CustomInputProvider(IEnumerableStringInputProvider stringInputProvider)
        : EnumerableObjectSectionInputProvider<CustomRecord>(stringInputProvider)
    {
        public override IEnumerable<CustomRecord> GetInput()
        {
            foreach (IEnumerableStringInputProvider inputProvider in GetSectionInput())
            {
                CharGrid2InputProvider charGrid2inputProvider = new(inputProvider);
                Grid2<char> grid = charGrid2inputProvider.GetInput();
                yield return new CustomRecord(grid);
            }
        }
    }
}
*/

public abstract class EnumerableObjectSectionInputProvider<T>(IEnumerableStringInputProvider stringInputProvider)
    : IEnumerableInputProvider<T>
{
    private readonly EnumerableStringSectionInputProvider _sectionInputProvider = new(stringInputProvider);

    protected IEnumerable<IEnumerableStringInputProvider> GetSectionInput()
    {
        foreach (IEnumerableStringInputProvider enumerableStringInputProvider in _sectionInputProvider.GetInput())
        {
            yield return enumerableStringInputProvider;
        }
    }

    public abstract IEnumerable<T> GetInput();
}
