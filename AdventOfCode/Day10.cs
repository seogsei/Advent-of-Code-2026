using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode;

internal class Day10 : BaseDay
{
    private readonly string _input;
    private readonly Grid[] _regions;

    public Day10()
    {
        _input = File.ReadAllText(InputFilePath);
        _regions = [.._input.Split(Environment.NewLine + Environment.NewLine)
            .Select(r => r.Split(Environment.NewLine))
            .Select(r => new Grid(r))];
    }

    public override ValueTask<string> Solve_1()
    {
        return new(_regions.Aggregate(1L, (total, grid) => total * Solve(grid)).ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new(_regions.Aggregate(1L, (total, grid) => total * MultiSolve(grid)).ToString());
    }

    private static long Solve(Grid grid)
    {
        long sum = 0;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.GetCharacter(x, y) is '@')
                    sum += BFS(grid, (x, y));
            }
        }
        return sum;
    }

    private static long MultiSolve(Grid grid)
    {
        List<(int x, int y)> robots = [];
        List<(int x, int y)> shelters = [];

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.GetCharacter(x, y) is '@')
                    robots.Add((x, y));
                if (grid.GetCharacter(x, y) is 'S')
                    shelters.Add((x, y));
            }
        }

        return BFS(grid, [.. robots], [.. shelters]);
    }

    private static long BFS(Grid grid, (int x, int y) start)
    {
        Dictionary<(int x, int y), long> distance = [];
        distance.Add(start, 0L);

        Queue<(int x, int y)> queue = [];
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var currentDistance = distance[current];

            foreach (var adjacent in grid.GetAdjacent(current.x, current.y)
                .Where(adj => grid.GetCharacter(adj.x, adj.y) is '.' or 'S'))
            {
                if (distance.ContainsKey(adjacent))
                {
                    continue;
                }

                if (grid.GetCharacter(adjacent.x, adjacent.y) is 'S')
                {
                    return currentDistance + 1;
                }

                distance.Add(adjacent, currentDistance + 1);

                queue.Enqueue(adjacent);
            }
        }

        return -1;
    }

    private static long BFS(Grid grid, (int x, int y)[] robots, (int x, int y)[] shelters)
    {
        var distances = shelters.Select(s => GenerateHeuristicMap(grid, s)).ToArray();

        Dictionary<IEnumerable<(int x, int y)>, int> nodes = [with(comparer: new SequenceComparer<IEnumerable<(int x, int y)>, (int x, int y)>())];
        nodes.Add(robots, 0);

        PriorityQueue<IEnumerable<(int x, int y)>, int> queue = new();
        queue.Enqueue(robots, Heuristic(robots, distances));

        (int x, int y)[] directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var currentLength = nodes[current];

            foreach (var dir in directions)
            {
                var newPostions = current.Select(r => grid.Translate(r, dir)).ToArray();

                if (nodes.ContainsKey(newPostions))
                {
                    continue;
                }

                int nextLength = currentLength + 1;
                if (newPostions.SequenceEqual(shelters))
                {
                    return nextLength;
                }

                if (nodes.TryGetValue(newPostions, out int length) && length <= nextLength)
                    continue;

                nodes.Add(newPostions, nextLength);
                queue.Enqueue(newPostions, 2 * nextLength + Heuristic(newPostions, distances));
            }
        }

        return -1;
    }

    private static int Heuristic((int x, int y)[] robots, Dictionary<(int, int), int>[] distanceMaps)
    {
        return robots.Zip(distanceMaps).Max(o => o.Second[o.First]);
    }

    private static Dictionary<(int x, int y), int> GenerateHeuristicMap(Grid grid, (int x, int y) start)
    {
        Dictionary<(int x, int y), int> distances = [];
        distances.Add(start, 0);

        Queue<(int x, int y)> queue = [];
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var currentDistance = distances[current];

            foreach (var adjacent in grid.GetAdjacent(current.x, current.y)
                .Where(adj => grid.GetCharacter(adj.x, adj.y) is not '#'))
            {
                if (distances.ContainsKey(adjacent))
                {
                    continue;
                }

                distances.Add(adjacent, currentDistance + 1);

                queue.Enqueue(adjacent);
            }
        }

        return distances;
    }

    private class Grid(string[] input)
    {
        private readonly string[] _grid = input;

        public int Height => _grid.Length;
        public int Width => _grid[0].Length;

        public (int x, int y) Translate((int x, int y) pos, (int x, int y) offset)
        {
            (int x, int y) = (pos.x + offset.x, pos.y + offset.y);
            if (IsValid(x, y) && GetCharacter(x, y) is not '#')
            {
                return (x, y);
            }
            return pos;
        }

        public char GetCharacter(int x, int y)
        {
            return _grid[y][x];
        }

        public bool IsValid(int x, int y)
        {
            return y >= 0 && y < _grid.Length
                && x >= 0 && x < _grid[y].Length;
        }

        public IEnumerable<(int x, int y)> GetAdjacent(int x, int y)
        {
            if (IsValid(x + 1, y)) yield return (x + 1, y);
            if (IsValid(x, y - 1)) yield return (x, y - 1);
            if (IsValid(x - 1, y)) yield return (x - 1, y);
            if (IsValid(x, y + 1)) yield return (x, y + 1);
        }
    }

    private class SequenceComparer<T1, T2>
        : IEqualityComparer<T1> where T1 : IEnumerable<T2> where T2 : IEquatable<T2>
    {

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        public bool Equals(T1? x, T1? y)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.SequenceEqual(y);
        }

        public int GetHashCode([DisallowNull] T1 obj)
        {
            var hash = new HashCode();
            foreach (var item in obj)
            {
                hash.Add(item);
            }
            return hash.ToHashCode();
        }
    }
}
