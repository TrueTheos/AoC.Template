namespace AoC.Template.Utils;

// Screen coordinates: Y grows downward, so Up is (0, -1).
public readonly record struct Point(int X, int Y)
{
    public static readonly Point Zero = new(0, 0);
    public static readonly Point Up = new(0, -1);
    public static readonly Point Down = new(0, 1);
    public static readonly Point Left = new(-1, 0);
    public static readonly Point Right = new(1, 0);

    public static readonly Point[] Directions4 = [Up, Right, Down, Left];
    public static readonly Point[] Directions8 = [Up, new(1, -1), Right, new(1, 1), Down, new(-1, 1), Left, new(-1, -1)];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator -(Point a) => new(-a.X, -a.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);

    public int Manhattan(Point other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    public Point TurnRight() => new(-Y, X);
    public Point TurnLeft() => new(Y, -X);

    public IEnumerable<Point> Neighbors4()
    {
        Point self = this;
        return Directions4.Select(d => self + d);
    }

    public IEnumerable<Point> Neighbors8()
    {
        Point self = this;
        return Directions8.Select(d => self + d);
    }

    public static Point FromChar(char c) => c switch
    {
        '^' or 'U' or 'N' => Up,
        'v' or 'D' or 'S' => Down,
        '<' or 'L' or 'W' => Left,
        '>' or 'R' or 'E' => Right,
        _ => throw new ArgumentException($"Unknown direction '{c}'.")
    };
}
