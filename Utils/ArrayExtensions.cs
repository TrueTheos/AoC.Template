namespace AoC.Template.Utils;

public static class ArrayExtensions
{
    extension<T>(T[,] matrix)
    {
        public T[,] Transpose()
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var result = new T[cols, rows];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    result[c, r] = matrix[r, c];
                }
            }

            return result;
        }

        public T[,] FlipHorizontal()
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var result = new T[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    result[r, cols - 1 - c] = matrix[r, c];
                }
            }

            return result;
        }

        public T[,] FlipVertical()
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            var result = new T[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    result[rows - 1 - r, c] = matrix[r, c];
                }
            }

            return result;
        }

        public T[,] RotateClockwise() => matrix.Transpose().FlipHorizontal();
        public T[,] RotateCounterClockwise() => matrix.Transpose().FlipVertical();
    }

    extension<T>(T[][] rows)
    {
        public T[][] Transpose()
        {
            if (rows.Length == 0 || rows.Any(r => r.Length != rows[0].Length))
            {
                throw new ArgumentException("Rows must be non-empty and all the same length.");
            }

            return Enumerable.Range(0, rows[0].Length).Select(c => rows.Select(r => r[c]).ToArray()).ToArray();
        }
    }
}
