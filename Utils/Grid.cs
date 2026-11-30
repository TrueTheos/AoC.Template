namespace AoC.Template.Utils;

public class Grid<T>
{
    public T[,] Cells { get; }
    public int Width => Cells.GetLength(1);
    public int Height => Cells.GetLength(0);

    public Grid(T[,] cells)
    {
        Cells = cells;
    }

    public Grid(int width, int height, T fill = default!) : this(new T[Positive(height), Positive(width)])
    {
        foreach (Point p in Points())
        {
            this[p] = fill;
        }
    }

    public T this[Point p]
    {
        get => Cells[p.Y, p.X];
        set => Cells[p.Y, p.X] = value;
    }

    public T this[int x, int y]
    {
        get => Cells[y, x];
        set => Cells[y, x] = value;
    }

    public bool InBounds(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;

    public T GetOrDefault(Point p, T fallback) => InBounds(p) ? this[p] : fallback;

    public IEnumerable<Point> Points()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                yield return new Point(x, y);
            }
        }
    }

    public IEnumerable<T> Row(int y) => Enumerable.Range(0, Width).Select(x => Cells[y, x]);
    public IEnumerable<T> Column(int x) => Enumerable.Range(0, Height).Select(y => Cells[y, x]);

    public Point Find(T value)
    {
        foreach (Point p in Points())
        {
            if (Same(this[p], value))
            {
                return p;
            }
        }

        throw new InvalidOperationException($"'{value}' is not in the grid.");
    }

    public IEnumerable<Point> FindAll(T value) => Points().Where(p => Same(this[p], value));

    public IEnumerable<Point> Neighbors4(Point p) => p.Neighbors4().Where(InBounds);
    public IEnumerable<Point> Neighbors8(Point p) => p.Neighbors8().Where(InBounds);

    public IEnumerable<Point> Ray(Point start, Point direction)
    {
        if (direction == Point.Zero)
        {
            throw new ArgumentException("Direction must not be zero.");
        }

        for (Point p = start + direction; InBounds(p); p += direction)
        {
            yield return p;
        }
    }

    public List<HashSet<Point>> Regions()
    {
        var seen = new HashSet<Point>();
        var regions = new List<HashSet<Point>>();

        foreach (Point start in Points())
        {
            if (seen.Contains(start))
            {
                continue;
            }

            var region = Algorithms.Bfs(start, p => Neighbors4(p).Where(n => Same(this[n], this[p]))).Keys.ToHashSet();
            seen.UnionWith(region);
            regions.Add(region);
        }

        return regions;
    }

    public Grid<T> Clone() => new((T[,])Cells.Clone());
    public Grid<T> Transpose() => new(Cells.Transpose());
    public Grid<T> RotateClockwise() => new(Cells.RotateClockwise());
    public Grid<T> RotateCounterClockwise() => new(Cells.RotateCounterClockwise());
    public Grid<T> FlipHorizontal() => new(Cells.FlipHorizontal());
    public Grid<T> FlipVertical() => new(Cells.FlipVertical());

    public override string ToString()
    {
        return string.Join('\n', Enumerable.Range(0, Height).Select(y => string.Concat(Row(y))));
    }

    private static bool Same(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);

    private static int Positive(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        return size;
    }
}
