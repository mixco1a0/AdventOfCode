using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math;
using AoC.Solid.Utils.Math3D;

namespace AoC.Solid.Core.Input;

/*
public class EnumerableVec3SampleInputProvider(IEnumerableStringInputProvider stringInputProvider)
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