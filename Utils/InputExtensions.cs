using System.Text.RegularExpressions;

namespace AoC.Template.Utils;

public static partial class InputExtensions
{
    extension(string input)
    {
        public string[] Lines(bool trim = false)
        {
            string[] lines = input.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
            return trim ? lines.Select(l => l.Trim()).ToArray() : lines;
        }

        public string[] Blocks()
        {
            return input.ReplaceLineEndings("\n").TrimEnd('\n').Split("\n\n");
        }

        public int[] Ints()
        {
            return NumberRegex().Matches(input).Select(m => int.Parse(m.Value)).ToArray();
        }

        public long[] Longs()
        {
            return NumberRegex().Matches(input).Select(m => long.Parse(m.Value)).ToArray();
        }

        public int[] Digits()
        {
            return input.Where(char.IsAsciiDigit).Select(c => c - '0').ToArray();
        }

        public Grid<char> ToGrid()
        {
            return input.ToGrid(c => c);
        }

        public Grid<T> ToGrid<T>(Func<char, T> selector)
        {
            string[] lines = input.Lines();
            if (lines.Any(l => l.Length != lines[0].Length))
            {
                throw new ArgumentException("All grid lines must have the same length.");
            }

            var cells = new T[lines.Length, lines[0].Length];

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    cells[y, x] = selector(lines[y][x]);
                }
            }

            return new Grid<T>(cells);
        }
    }

    [GeneratedRegex(@"(?<!\d)-?\d+")]
    private static partial Regex NumberRegex();
}
