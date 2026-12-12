using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Solutions.Y2026;

public class Day07Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 7;
    public int Year => 2026;
    private readonly string _shovel = "SHOVEL";

    private record Instruction(string Id, Vec2 Vec2, string SourceA, string SourceB);

    private class Day07InputProvider(IEnumerableStringInputProvider stringInputProvider)
        : EnumerableObjectInputProvider<Instruction>(stringInputProvider)
    {
        private readonly string _regex = @"^([A-Z]+)\s(is\sbetween\s([A-Z]+)\sand\s([A-Z]+)|is\sat\s(\d+,\d+)|is\s([+-]\d+,[+-]\d+)\sfrom\s([A-Z]+))$";
        private readonly string _delimeters = ",";
        private readonly char _plus = '+';
        private readonly char _space = ' ';

        protected override Instruction Parse(string input)
        {
            /*
group 1, 5 -> is
group 1,6,7 -> set from
group 1, 3, 4 -> between
            */
            Match match = Regex.Match(input, _regex);
            string[] values = [.. match.Groups.Cast<Group>().Select(g => g.Value)];

            string id = values[1];
            string a = values[3];
            string b = values[4];
            string vec = values[5];
            string vecDif = values[6];
            string source = values[7];

            // value is set directly
            if (!string.IsNullOrWhiteSpace(values[5]))
            {
                return new Instruction(id, Vec2.Parse(values[5], _delimeters), string.Empty, string.Empty);
            }

            // value is offset from another point
            if (!string.IsNullOrWhiteSpace(values[6]) && !string.IsNullOrWhiteSpace(values[7]))
            {
                return new Instruction(id, Vec2.Parse(values[6].Replace(_plus, _space), _delimeters), values[7], string.Empty);
            }

            // value is set between two other points
            if (!string.IsNullOrWhiteSpace(values[3]) && !string.IsNullOrWhiteSpace(values[4]))
            {
                return new Instruction(id, new(), values[3], values[4]);
            }

            throw new Exception();
        }
    }

    private void SolveCurrent(IEnumerable<Instruction> instructions, ref Dictionary<string, Vec2> locations)
    {
        HashSet<string> knownLocations = [..locations.Keys];

        // find data dependant on single locations first
        IEnumerable<Instruction> solvable = instructions.Where(d => !knownLocations.Contains(d.Id) && string.IsNullOrWhiteSpace(d.SourceB) && knownLocations.Contains(d.SourceA));
        foreach (Instruction s in solvable)
        {
            locations[s.Id] = locations[s.SourceA] + s.Vec2;
        }
        knownLocations = [..locations.Keys];

        // find data dependant on two locations
        solvable = instructions.Where(d => !knownLocations.Contains(d.Id) && knownLocations.Contains(d.SourceA) && knownLocations.Contains(d.SourceB));
        foreach (Instruction s in solvable)
        {
            Vec2 a = locations[s.SourceA];
            Vec2 b = locations[s.SourceB];
            locations[s.Id] = (a + b) / 2;
        }
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        Day07InputProvider day07InputProvider = new(stringInputProvider);
        IEnumerable<Instruction> instructions = day07InputProvider.GetInput();
        Dictionary<string, Vec2> locations = instructions.Where(d => string.IsNullOrWhiteSpace(d.SourceA)).ToDictionary(d => d.Id, d => d.Vec2);
        while (!locations.ContainsKey(_shovel))
        {
            SolveCurrent(instructions, ref locations);
        }
        return $"{locations[_shovel].X},{locations[_shovel].Y}";
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        return string.Empty;
    }
}