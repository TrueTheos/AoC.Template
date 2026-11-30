namespace AoC.Template.Utils;

public static class MathUtils
{
    public static long Gcd(long a, long b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return Math.Abs(a);
    }

    public static long Lcm(long a, long b) => a / Gcd(a, b) * b;
    public static long Lcm(IEnumerable<long> values) => values.Aggregate(Lcm);

    public static long Mod(long a, long m)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(m);
        return (a % m + m) % m;
    }

    public static long ModInverse(long a, long m)
    {
        (long oldR, long r) = (Mod(a, m), m);
        (long oldS, long s) = (1, 0);

        while (r != 0)
        {
            long q = oldR / r;
            (oldR, r) = (r, oldR - q * r);
            (oldS, s) = (s, oldS - q * s);
        }

        if (oldR != 1)
        {
            throw new ArgumentException($"{a} has no inverse modulo {m}.");
        }

        return Mod(oldS, m);
    }

    public static long ShoelaceArea(IReadOnlyList<Point> vertices)
    {
        if (vertices.Count < 3)
        {
            throw new ArgumentException("A polygon needs at least 3 vertices.");
        }

        long twiceArea = 0;

        for (int i = 0; i < vertices.Count; i++)
        {
            Point a = vertices[i];
            Point b = vertices[(i + 1) % vertices.Count];
            twiceArea += (long)a.X * b.Y - (long)b.X * a.Y;
        }

        return Math.Abs(twiceArea) / 2;
    }

    public static long PicksInterior(long area, long boundaryPoints) => area - boundaryPoints / 2 + 1;


    public static double[] SolveLinear(double[,] a, double[] b)
    {
        int n = b.Length;
        if (a.GetLength(0) != n || a.GetLength(1) != n)
        {
            throw new ArgumentException($"Expected a {n}x{n} matrix for {n} equations.");
        }

        double[,] m = new double[n, n + 1];

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                m[r, c] = a[r, c];
            }

            m[r, n] = b[r];
        }

        for (int col = 0; col < n; col++)
        {
            int pivot = Enumerable.Range(col, n - col).MaxBy(r => Math.Abs(m[r, col]));

            if (Math.Abs(m[pivot, col]) < 1e-12)
            {
                throw new InvalidOperationException("The system has no unique solution.");
            }

            for (int c = 0; c <= n; c++)
            {
                (m[col, c], m[pivot, c]) = (m[pivot, c], m[col, c]);
            }

            for (int r = 0; r < n; r++)
            {
                if (r == col)
                {
                    continue;
                }

                double factor = m[r, col] / m[col, col];
                for (int c = col; c <= n; c++)
                {
                    m[r, c] -= factor * m[col, c];
                }
            }
        }

        return Enumerable.Range(0, n).Select(r => m[r, n] / m[r, r]).ToArray();
    }
}
