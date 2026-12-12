using System.Collections.Generic;
using System.Linq;
using AoC.Solid.Core.Interfaces;
using AoC.Solid.Utils.Math2D;

namespace AoC.Solid.Core.Input;

public class CharGrid2InputProvider(IEnumerableStringInputProvider stringInputProvider)
    : ObjectInputProvider<Grid2<char>>(stringInputProvider)
{
    protected override Grid2<char> Parse(IEnumerable<string> grid)
    {
        int maxCols = grid.First().Length;
        int maxRows = grid.Count();
        Grid2<char> grid2 = new(maxCols, maxRows);
        int curRow = 0;
        foreach (string g in grid)
        {
            for (int curCol = 0; curCol < maxCols; ++curCol)
            {
                grid2[curCol, curRow] = g[curCol];
            }
            ++curRow;
        }
        return grid2;
    }
}