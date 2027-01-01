using AoC.Core.Interfaces;
using AoC.Utils.Math;
using AoC.Utils.Math3D;

namespace AoC.Core.Input;

/*
public class EnumerableVec3CustomInputProvider(IEnumerableStringInputProvider stringInputProvider)
    : EnumerableVec3InputProvider(stringInputProvider, "")
{
    protected override Vec3 Parse(string input)
    {
        List<int> ints = [.. Int.Split(input, _delimeters)];
        ints.Sort();
        return new(ints[0], ints[1], ints[2]);
    }
}
*/

public class EnumerableVec3InputProvider(IEnumerableStringInputProvider stringInputProvider, string delimeters = ",")
    : EnumerableObjectInputProvider<Vec3>(stringInputProvider)
{
    protected readonly string _delimeters = delimeters;

    protected override Vec3 Parse(string input)
    {
        return new([.. Int.Split(input, _delimeters)]);
    }
}
