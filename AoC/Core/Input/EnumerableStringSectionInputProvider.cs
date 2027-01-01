using System;
using System.Collections.Generic;
using System.Text;
using AoC.Core.Interfaces;

namespace AoC.Core.Input;

public class EnumerableStringSectionInputProvider(IEnumerableStringInputProvider stringInputProvider)
    : IEnumerableInputProvider<IEnumerableStringInputProvider>
{
    private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;

    public IEnumerable<IEnumerableStringInputProvider> GetInput()
    {
        StringBuilder stringBuilder = new();

        foreach (string input in _stringInputProvider.GetInput())
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                yield return new InlineInputProvider(stringBuilder.ToString().Trim());
                stringBuilder.Clear();
                continue;
            }

            stringBuilder.Append(input);
            stringBuilder.Append(Environment.NewLine);
        }
        yield return new InlineInputProvider(stringBuilder.ToString().Trim());
    }
}
