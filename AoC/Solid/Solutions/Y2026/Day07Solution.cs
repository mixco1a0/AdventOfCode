using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AoC.Solid.Core.Input;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Algorithms;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Solutions.Y2026;

public class Day07Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 7;
    public int Year => 2026;
    private readonly string _shovel = "SHOVEL";
    private readonly string _treasure = "X";

    private enum Type : ushort
    {
        Value,
        Offset,
        Between
    }

    private record Instruction(string Id, Type Type, Vec2 Vec2, string SourceA, string SourceB)
    {
        private string Vec2String()
        {
            return $"({Vec2.X},{Vec2.Y})";
        }

        public override string ToString()
        {
            return Type switch
            {
                Type.Value => $"{Id} = {Vec2String()}",
                Type.Offset => $"{Id} = {SourceA} + {Vec2String()}",
                Type.Between => $"{Id} = ({SourceA} + {SourceB}) / 2",
                _ => "",
            };
        }
    }

    private class Day07InputProvider(IEnumerableStringInputProvider stringInputProvider)
        : EnumerableObjectInputProvider<Instruction>(stringInputProvider)
    {
        private readonly string _regex = @"^([A-Z]+)\s(is\sbetween\s([A-Z]+)\sand\s([A-Z]+)|is\sat\s(-?\d+,-?\d+)|is\s([+-]\d+,[+-]\d+)\sfrom\s([A-Z]+))$";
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
                return new Instruction(id, Type.Value, Vec2.Parse(values[5], _delimeters), string.Empty, string.Empty);
            }

            // value is offset from another point
            if (!string.IsNullOrWhiteSpace(values[6]) && !string.IsNullOrWhiteSpace(values[7]))
            {
                return new Instruction(id, Type.Offset, Vec2.Parse(values[6].Replace(_plus, _space), _delimeters), values[7], string.Empty);
            }

            // value is set between two other points
            if (!string.IsNullOrWhiteSpace(values[3]) && !string.IsNullOrWhiteSpace(values[4]))
            {
                return new Instruction(id, Type.Between, new(), values[3], values[4]);
            }

            throw new Exception();
        }
    }

    private static void SolveCurrent(IEnumerable<Instruction> instructions, ref Dictionary<string, Vec2> solvedIds)
    {
        HashSet<string> localSolvedIds = [.. solvedIds.Keys];

        // find data dependant on single locations first
        IEnumerable<Instruction> solvable = instructions.Where(d => d.Type == Type.Offset && (
                                                                    (!localSolvedIds.Contains(d.Id) && localSolvedIds.Contains(d.SourceA)) ||
                                                                    (localSolvedIds.Contains(d.Id) && !localSolvedIds.Contains(d.SourceA))));
        foreach (Instruction s in solvable)
        {
            if (localSolvedIds.Contains(s.SourceA))
            {
                solvedIds[s.Id] = solvedIds[s.SourceA] + s.Vec2;
            }
            else
            {
                solvedIds[s.SourceA] = solvedIds[s.Id] - s.Vec2;
            }
        }
        localSolvedIds = [.. solvedIds.Keys];

        solvable = instructions.Where(d => d.Type == Type.Between && (
                                            (!localSolvedIds.Contains(d.Id) && localSolvedIds.Contains(d.SourceA) && localSolvedIds.Contains(d.SourceB)) ||
                                            (!localSolvedIds.Contains(d.SourceA) && localSolvedIds.Contains(d.Id) && localSolvedIds.Contains(d.SourceB)) ||
                                            (!localSolvedIds.Contains(d.SourceB) && localSolvedIds.Contains(d.SourceA) && localSolvedIds.Contains(d.Id))));
        foreach (Instruction s in solvable)
        {
            if (!localSolvedIds.Contains(s.Id))
            {
                Vec2 a = solvedIds[s.SourceA];
                Vec2 b = solvedIds[s.SourceB];
                solvedIds[s.Id] = (a + b) / 2;
            }
            else if (!localSolvedIds.Contains(s.SourceA))
            {
                Vec2 a = solvedIds[s.Id];
                Vec2 b = solvedIds[s.SourceB];
                solvedIds[s.SourceA] = a * 2 - b;
            }
            else if (!localSolvedIds.Contains(s.SourceB))
            {
                Vec2 a = solvedIds[s.Id];
                Vec2 b = solvedIds[s.SourceA];
                solvedIds[s.SourceB] = a * 2 - b;
            }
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
        Day07InputProvider day07InputProvider = new(stringInputProvider);
        IEnumerable<Instruction> instructions = day07InputProvider.GetInput();
        Dictionary<string, int> ids = [];
        foreach (string id in instructions.SelectMany(i => new List<string>([i.Id, i.SourceA, i.SourceB])).Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            ids.TryAdd(id, ids.Count);
        }

        int rows = instructions.Count();
        int cols = ids.Count;
        double[,] matX = new double[rows, cols + 1];
        double[,] matY = new double[rows, cols + 1];

        int r = 0;
        foreach (Instruction i in instructions)
        {
            int idIdx = ids[i.Id];
            int sourceAIdx = 0;
            int sourceBIdx = 0;
            switch (i.Type)
            {
                case Type.Value:
                    matX[r, idIdx] = 1;
                    matX[r, cols] = i.Vec2.X;

                    matY[r, idIdx] = 1;
                    matY[r, cols] = i.Vec2.Y;
                    break;
                case Type.Offset:
                    sourceAIdx = ids[i.SourceA];
                    matX[r, idIdx] = 1;
                    matX[r, sourceAIdx] = -1;
                    matX[r, cols] = i.Vec2.X;

                    matY[r, idIdx] = 1;
                    matY[r, sourceAIdx] = -1;
                    matY[r, cols] = i.Vec2.Y;
                    break;
                case Type.Between:
                    sourceAIdx = ids[i.SourceA];
                    sourceBIdx = ids[i.SourceB];
                    matX[r, idIdx] = 2;
                    matX[r, sourceAIdx] = -1;
                    matX[r, sourceBIdx] = -1;

                    matY[r, idIdx] = 2;
                    matY[r, sourceAIdx] = -1;
                    matY[r, sourceBIdx] = -1;
                    break;
            }
            ++r;
        }

        double[] solvedX = LinearSolver.Solve(matX);
        double[] solvedY = LinearSolver.Solve(matY);
        return $"{(int)solvedX[ids[_treasure]]},{(int)solvedY[ids[_treasure]]}";
    }
}