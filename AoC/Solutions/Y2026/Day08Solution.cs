using System.Linq;
using AoC.Core.Interfaces;

namespace AoC.Solutions.Y2026;

public class Day08Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 8;
    public int Year => 2026;

    private record PasswordDetails(string Seed, int Start, int Length);

    private class Day08InputProvider(IEnumerableStringInputProvider stringInputProvider) : IInputProvider<PasswordDetails>
    {
        private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;

        public PasswordDetails GetInput()
        {
            string[] lines = [.._stringInputProvider.GetInput()];
            string seed = Utils.String.Split(lines[0], ": ").Last();
            int start = Utils.Math.Int.Split(lines[1], ": ").Last();
            int length = Utils.Math.Int.Split(lines[2], ": ").Last();
            return new PasswordDetails(seed, start, length);
        }
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        PasswordDetails pd = new Day08InputProvider(stringInputProvider).GetInput();
        string pass = pd.Seed;
        int n = 1;
        while (pass.Length < (pd.Length + pd.Start - 1))
        {
            string sub = new([..pass.Substring(n - 1, n).Reverse()]);
            pass += sub;
            ++n;
        }
        return pass.Substring(pd.Start - 1, pd.Length);
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}