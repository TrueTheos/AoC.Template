namespace AoC.Template.Utils;

public static class EnumerableExtensions
{
    extension(IEnumerable<int> source)
    {
        public long Product() => source.Aggregate(1L, (a, b) => checked(a * b));
    }

    extension(IEnumerable<long> source)
    {
        public long Product() => source.Aggregate(1L, (a, b) => checked(a * b));
    }

    extension<T>(IEnumerable<T> source) where T : notnull
    {
        public IEnumerable<T> MostCommon(int n) => source.CountBy(x => x).OrderByDescending(kv => kv.Value).Take(n).Select(kv => kv.Key);
        public IEnumerable<T> LeastCommon(int n) => source.CountBy(x => x).OrderBy(kv => kv.Value).Take(n).Select(kv => kv.Key);
    }

    extension<T>(IReadOnlyList<T> source)
    {
        public IEnumerable<T[]> Windows(int size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

            for (int i = 0; i + size <= source.Count; i++)
            {
                yield return Enumerable.Range(i, size).Select(j => source[j]).ToArray();
            }
        }

        public IEnumerable<(T First, T Second)> Pairs()
        {
            for (int i = 0; i < source.Count; i++)
            {
                for (int j = i + 1; j < source.Count; j++)
                {
                    yield return (source[i], source[j]);
                }
            }
        }

        public IEnumerable<T[]> Combinations(int k)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(k);

            if (k == 0)
            {
                yield return [];
                yield break;
            }

            for (int i = 0; i <= source.Count - k; i++)
            {
                foreach (T[] rest in source.Skip(i + 1).ToArray().Combinations(k - 1))
                {
                    yield return [source[i], .. rest];
                }
            }
        }

        public IEnumerable<T[]> Permutations()
        {
            if (source.Count == 0)
            {
                yield return [];
                yield break;
            }

            for (int i = 0; i < source.Count; i++)
            {
                int skip = i;
                foreach (T[] rest in source.Where((_, j) => j != skip).ToArray().Permutations())
                {
                    yield return [source[i], .. rest];
                }
            }
        }
    }

    extension(IEnumerable<(long Start, long End)> ranges)
    {
        public List<(long Start, long End)> MergeRanges()
        {
            var merged = new List<(long Start, long End)>();

            foreach (var range in ranges.OrderBy(r => r.Start))
            {
                if (range.Start > range.End)
                {
                    throw new ArgumentException($"Range {range} starts after it ends.");
                }

                if (merged.Count > 0 && range.Start <= merged[^1].End + 1)
                {
                    merged[^1] = (merged[^1].Start, Math.Max(merged[^1].End, range.End));
                }
                else
                {
                    merged.Add(range);
                }
            }

            return merged;
        }
    }
}
