namespace AoC.Template.Utils;

public static class Algorithms
{
    // Every reachable node with its step count from start
    public static Dictionary<T, int> Bfs<T>(T start, Func<T, IEnumerable<T>> neighbors) where T : notnull
    {
        var distances = new Dictionary<T, int>();
        Bfs(start, neighbors, _ => false, distances);
        return distances;
    }

    // Steps to the nearest goal, -1 if no goal is reachable
    public static int Bfs<T>(T start, Func<T, IEnumerable<T>> neighbors, Func<T, bool> isGoal) where T : notnull
    {
        return Bfs(start, neighbors, isGoal, new Dictionary<T, int>());
    }

    private static int Bfs<T>(T start, Func<T, IEnumerable<T>> neighbors, Func<T, bool> isGoal, Dictionary<T, int> distances) where T : notnull
    {
        var queue = new Queue<T>();
        distances[start] = 0;
        queue.Enqueue(start);

        while (queue.TryDequeue(out T? current))
        {
            int distance = distances[current];
            if (isGoal(current))
            {
                return distance;
            }

            foreach (T next in neighbors(current))
            {
                if (distances.TryAdd(next, distance + 1))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return -1;
    }

    // Every reachable node with its cheapest total cost from start
    public static Dictionary<T, long> Dijkstra<T>(T start, Func<T, IEnumerable<(T Node, long Cost)>> neighbors) where T : notnull
    {
        var distances = new Dictionary<T, long>();
        Dijkstra(start, neighbors, _ => false, distances);
        return distances;
    }

    // Cheapest total cost to a goal, -1 if no goal is reachable
    public static long Dijkstra<T>(T start, Func<T, IEnumerable<(T Node, long Cost)>> neighbors, Func<T, bool> isGoal) where T : notnull
    {
        return Dijkstra(start, neighbors, isGoal, new Dictionary<T, long>());
    }

    private static long Dijkstra<T>(T start, Func<T, IEnumerable<(T Node, long Cost)>> neighbors, Func<T, bool> isGoal, Dictionary<T, long> distances) where T : notnull
    {
        var queue = new PriorityQueue<T, long>();
        distances[start] = 0;
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out T? current, out long distance))
        {
            if (distance > distances[current])
            {
                continue;
            }

            if (isGoal(current))
            {
                return distance;
            }

            foreach (var (next, cost) in neighbors(current))
            {
                if (cost < 0)
                {
                    throw new ArgumentException($"Dijkstra needs non-negative costs, got {cost}.");
                }

                long nextDistance = distance + cost;
                if (!distances.TryGetValue(next, out long known) || nextDistance < known)
                {
                    distances[next] = nextDistance;
                    queue.Enqueue(next, nextDistance);
                }
            }
        }

        return -1;
    }

    // Gets its memoized self as first argument
    // var fib = Algorithms.Memoize<int, long>((self, n) => n < 2 ? n : self(n - 1) + self(n - 2));
    public static Func<TIn, TOut> Memoize<TIn, TOut>(Func<Func<TIn, TOut>, TIn, TOut> function) where TIn : notnull
    {
        var cache = new Dictionary<TIn, TOut>();
        Func<TIn, TOut> memoized = null!;
        memoized = input => cache.TryGetValue(input, out TOut? cached) ? cached : cache[input] = function(memoized, input);
        return memoized;
    }

    // Runs `step` `times` times, jumping over cycles
    public static T Repeat<T, TKey>(T state, Func<T, T> step, long times, Func<T, TKey> key) where TKey : notnull
    {
        ArgumentOutOfRangeException.ThrowIfNegative(times);

        var seen = new Dictionary<TKey, long>();
        var history = new List<T>();

        for (long i = 0; i < times; i++)
        {
            if (seen.TryGetValue(key(state), out long cycleStart))
            {
                return history[(int)(cycleStart + (times - cycleStart) % (i - cycleStart))];
            }

            seen[key(state)] = i;
            history.Add(state);
            state = step(state);
        }

        return state;
    }

    public static long BinarySearch(long low, long high, Func<long, bool> condition)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(low, high);

        while (low < high)
        {
            long mid = low + (high - low) / 2;
            if (condition(mid))
            {
                high = mid;
            }
            else
            {
                low = mid + 1;
            }
        }

        return low;
    }
}
