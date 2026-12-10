using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AoC.Solid.Core.Interfaces;

namespace AoC.Solid.Solutions.Y2026;

public class Day04Solution : IDaySolution
{
    public int Version => 0;
    public int Day => 4;
    public int Year => 2026;
    private static readonly char _anyColor = '?';
    private static readonly char _regexWildcard = '.';
    private static readonly string _colors = "roygbv";

    private static string ConvertBarcodeToPartialRegex(string barcode)
    {
        // convert the pattern into regex
        StringBuilder sb = new();
        foreach (char c in barcode)
        {
            if (c == _anyColor)
            {
                sb.Append(_regexWildcard);
            }
            else
            {
                sb.Append('[');
                sb.Append(c);
                sb.Append('?');
                sb.Append(']');
            }
        }
        return sb.ToString();
    }

    private static bool DoesPartialRegexMatchBarcode(string barcode, int len)
    {
        HashSet<string> validChunks = [];
        // extend the barcode for pattern matching
        string extendedBarcode = barcode + new string('?', len - barcode.Length % len);
        for (int i = 0; i < extendedBarcode.Length; i += len)
        {
            string barcodeChunk = extendedBarcode[i..(i + len)];
            if (validChunks.Contains(barcodeChunk))
            {
                continue;
            }

            string partialRegex = ConvertBarcodeToPartialRegex(barcodeChunk);

            // full regex for matching
            StringBuilder sb = new();
            sb.Append("^(?:");
            sb.Append(partialRegex);
            sb.Append(")+$");
            string fullRegex = sb.ToString();

            if (!Regex.IsMatch(extendedBarcode, fullRegex))
            {
                return false;
            }

            validChunks.Add(barcodeChunk);
        }
        return true;
    }

    public string SolvePart1(IEnumerableStringInputProvider stringInputProvider)
    {
        int totalInstructionLength = 0;
        foreach (string barcode in stringInputProvider.GetInput())
        {
            string colors = string.Join("", barcode.Distinct().Where(c => c != _anyColor));
            int minLength = colors.Length;
            if (minLength <= 1)
            {
                ++totalInstructionLength;
                continue;
            }

            bool partialMatch = false;
            for (int i = minLength; i < barcode.Length; ++i)
            {
                if (DoesPartialRegexMatchBarcode(barcode, i))
                {
                    // match!
                    partialMatch = true;
                    totalInstructionLength += i;
                    break;
                }
            }

            if (!partialMatch)
            {
                totalInstructionLength += barcode.Length;
            }
        }
        return totalInstructionLength.ToString();
    }

    public string SolvePart2(IEnumerableStringInputProvider stringInputProvider)
    {
        string barcode = string.Join(string.Empty, stringInputProvider.GetInput());
        for (int i = _colors.Length; i < barcode.Length; ++i)
        {
            if (DoesPartialRegexMatchBarcode(barcode, i))
            {
                return i.ToString();
            }
        }
        return string.Empty;
    }
}