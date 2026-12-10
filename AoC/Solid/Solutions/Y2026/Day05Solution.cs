using System;
using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Interfaces;

namespace AoC.Solid.Solutions.Y2026;

public class Day05Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 5;
    public int Year => 2026;
    private static readonly string _replace = "->";
    private static readonly int _totalOps = 3;

    private enum Op : ushort
    {
        Append = ' ',
        Multiply = '*',
        Divide = '/',
        Replace = 'r',
        Octal = 'o',
        Backspace = 'b'
    }

    private record Button(Op Op, int A = -1, int B = -1)
    {
        public long Press(long value)
        {
            switch (Op)
            {
                case Op.Append:
                    if (value == 0)
                    {
                        return A;
                    }
                    return value * 10 + A;
                case Op.Multiply:
                    return value * A;
                case Op.Divide:
                    return value / A;
                case Op.Replace:
                    return long.Parse(value.ToString().Replace(A.ToString(), B.ToString()));
                case Op.Octal:
                    return long.Parse(Convert.ToString(value, 8));
                case Op.Backspace:
                    return (long)Math.Floor(value / 10.0);
            }
            return 0;
        }

        public long SafePress(long value)
        {
            long newValue = Press(value);
            if (newValue > 9999)
            {
                return value;
            }
            return newValue;
        }
    }

    private class ButtonInputProvider(IEnumerableStringInputProvider stringInputProvider) : IEnumerableInputProvider<Button>
    {
        private readonly IEnumerableStringInputProvider _stringInputProvider = stringInputProvider;

        public IEnumerable<Button> GetInput()
        {
            List<Button> buttons = [];
            string[] split = Utils.String.Split(_stringInputProvider.GetInput().First(), "[] ");
            foreach (string s in split)
            {
                switch ((Op)s[0])
                {
                    case Op.Multiply:
                        buttons.Add(new(Op.Multiply, int.Parse(s[1..])));
                        break;
                    case Op.Divide:
                        buttons.Add(new(Op.Divide, int.Parse(s[1..])));
                        break;
                    case Op.Octal:
                        buttons.Add(new(Op.Octal));
                        break;
                    case Op.Backspace:
                        buttons.Add(new(Op.Backspace));
                        break;
                    default:
                        if (s.Contains(_replace))
                        {
                            IEnumerable<int> ints = Utils.Math.Int.Split(s, _replace);
                            buttons.Add(new(Op.Replace, ints.First(), ints.Skip(1).First()));
                        }
                        else
                        {
                            buttons.Add(new(Op.Append, int.Parse(s)));
                        }
                        break;
                }
            }
            return buttons;
        }
    }

    private static void PressNextButton(IEnumerable<Button> buttons, long value, int opsLeft, ref HashSet<long> possibleValues)
    {
        if (opsLeft == 0)
        {
            possibleValues.Add(value);
            return;
        }

        foreach (Button button in buttons)
        {
            long newValue = button.Press(value);
            PressNextButton(buttons, newValue, opsLeft - 1, ref possibleValues);
        }
    }

    private static void KeepPressingButtons(IEnumerable<Button> buttons, long value, ref HashSet<long> possibleValues)
    {
        if (possibleValues.Contains(value))
        {
            return;
        }
        possibleValues.Add(value);

        foreach (Button button in buttons)
        {
            long newValue = button.SafePress(value);
            KeepPressingButtons(buttons, newValue, ref possibleValues);
        }
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        ButtonInputProvider instructionInputProvider = new(stringInputProvider);
        IEnumerable<Button> instructions = instructionInputProvider.GetInput();
        HashSet<long> possibleValues = [];
        PressNextButton(instructions, 0, _totalOps, ref possibleValues);
        return possibleValues.Sum().ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        ButtonInputProvider instructionInputProvider = new(stringInputProvider);
        IEnumerable<Button> instructions = instructionInputProvider.GetInput();
        HashSet<long> possibleValues = [];
        KeepPressingButtons(instructions, 0, ref possibleValues);
        return possibleValues.Sum().ToString();
    }
}