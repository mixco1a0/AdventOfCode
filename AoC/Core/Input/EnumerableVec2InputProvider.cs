using AoC.Core.Interfaces;
using AoC.Utils.Math;
using AoC.Utils.Math2D;

namespace AoC.Core.Input;

/*
public class EnumerableVec2CustomInputProvider(IEnumerableStringInputProvider stringInputProvider)
    : EnumerableVec2InputProvider(stringInputProvider, "")
{
    protected override Vec2 Parse(string input)
    {
        List<int> ints = [.. Int.Split(input, _delimeters)];
        ints.Sort();
        return new(ints[0], ints[1]);
    }
}
*/

public class EnumerableVec2InputProvider(IEnumerableStringInputProvider stringInputProvider, string delimeters = ",")
    : EnumerableObjectInputProvider<Vec2>(stringInputProvider)
{
    protected readonly string _delimeters = delimeters;

    protected override Vec2 Parse(string input)
    {
        return new([.. Int.Split(input, _delimeters)]);
    }
}
