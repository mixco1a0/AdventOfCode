using System;

namespace AoC.Solid.Utils.Algorithms;

public static class LinearSolver
{
    public static double Epsilon => 1e-9;

    public static double[] Solve(double[,] a)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        return GaussianElimination(a, m, n);
    }

    private static double[] GaussianElimination(double[,] a, int rMax, int cMax)
    {
        int varCount = cMax - 1;
        int[] pivotColForRow = new int[rMax];
        Array.Fill(pivotColForRow, -1);

        int r = 0;
        int c = 0;

        while (r < rMax && c < varCount)
        {
            // find pivot, largest value for current column
            int pivotRow = r;
            for (int _r = r + 1; _r < rMax; ++_r)
            {
                if (System.Math.Abs(a[_r, c]) > System.Math.Abs(a[pivotRow, c]))
                {
                    pivotRow = _r;
                }
            }

            // if there are zero pivots, skip the column
            if (System.Math.Abs(a[pivotRow, c]) < Epsilon)
            {
                ++c;
                continue;
            }

            // swap current row and pivot row
            if (pivotRow != r)
            {
                for (int _c = c; _c < cMax; ++_c)
                {
                    (a[r, _c], a[pivotRow, _c]) = (a[pivotRow, _c], a[r, _c]);
                }
            }
            pivotColForRow[r] = c;

            // normalize pivot row
            double pivotVal = a[r, c];
            for (int _c = c + 1; _c < cMax; ++_c)
            {
                a[r, _c] /= pivotVal;
            }
            a[r, c] = 1;

            // eliminate column from other rows
            for (int _r = 0; _r < rMax; ++_r)
            {
                if (_r == r)
                {
                    continue;
                }

                double factor = a[_r, c] * -1.0;
                if (System.Math.Abs(factor) < Epsilon)
                {
                    continue;
                }

                a[_r, c] = 0;
                for (int _c = c + 1; _c < cMax; ++_c)
                {
                    a[_r, _c] += a[r, _c] * factor;
                }
            }

            ++r;
            ++c;
        }

        // map solved variables (exclude constants column)
        double[] solve = new double[varCount];
        for (int _r = 0; _r < r; ++_r)
        {
            int _c = pivotColForRow[_r];
            if (_c != -1)
            {
                solve[_c] = a[_r, varCount];
            }
        }
        return solve;
    }
}
