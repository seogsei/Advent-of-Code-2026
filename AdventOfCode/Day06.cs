namespace AdventOfCode;

internal class Day06 : BaseDay
{
    private readonly string _input;
    private readonly Dictionary<int, List<int>> _nodes;

    public Day06()
    {
        _input = File.ReadAllText(InputFilePath);

        _nodes = [];
        foreach (var (id, connections) in _input.Split(Environment.NewLine)
            .Select(s => s.Split('-'))
            .Select(p => (int.Parse(p[0]), p[1].Split(',').Select(int.Parse))))
        {
            _nodes.TryAdd(id, []);

            foreach (var connection in connections)
            {
                _nodes.TryAdd(connection, []);
                
                _nodes[id].Add(connection);
                _nodes[connection].Add(id);
            }
        }
    }

    public override ValueTask<string> Solve_1()
    {
        var corners = _nodes.Where(p => p.Value.Count == 2).Select(c => c.Key);

        var centerIndex = corners.Take(3)
                                 .SelectMany(c => FindDistancesFrom(c, _nodes))
                                 .GroupBy(p => p.Key, p => p.Value)
                                 .First(p => p.Distinct().Count() is 1).Key;

        return new(centerIndex.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        (int x, int y)[] cornerCoords = [(0, 0), (40, 0), (0, 40), (40, 40)];

        int[] ids = [1, 2, 3];
        (int x, int y)[] realCoords = [(47, 30), (29, 59), (56, 35)];

        var corners = _nodes.Where(p => p.Value.Count == 2).Select(c => c.Key);

        var distancesFromOrigin = FindDistancesFrom(corners.First(), _nodes);
        var gridPlane = corners.OrderBy(c => distancesFromOrigin[c])
            .Skip(1).Take(2)
            .Select(c => FindDistancesFrom(c, _nodes))
            .Prepend(distancesFromOrigin)
            .Zip(cornerCoords).Select(o => (coordinates: o.Second, distances: o.First));

        var gridCoords = ids.Select(GetGridCoords).ToArray();

        var (a, b, h) = ComputeTransformationMatrix(gridCoords, [.. realCoords.Select(o => o.x)]);
        var (c, d, v) = ComputeTransformationMatrix(gridCoords, [.. realCoords.Select(o => o.y)]);

        (int x, int y) = GetGridCoords(2026);

        var target = (x * a + y * b + h, x * c + y * d + v);
        return new(target.ToString());

        (int, int) GetGridCoords(int i)
        {
            return gridPlane.Select(c => GetDiamond(c.coordinates, c.distances[i]))
                        .Aggregate((first, second) => first.Intersect(second)).First();
        }
    }

    private static Dictionary<int, int> FindDistancesFrom(int root, Dictionary<int, List<int>> nodes)
    {
        Dictionary<int, int> distances = [];
        Queue<int> queue = new();
        
        distances.Add(root, 0);
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            int nextDistance = distances[i] + 1;
            foreach (var node in nodes[i])
            {
                if (distances.TryAdd(node, nextDistance))
                {
                    queue.Enqueue(node);
                }
            }
        }

        return distances;
    }

    private static IEnumerable<(int,int)> GetDiamond((int x, int y) origin, int size)
    {
        if(size is 0)
        {
            yield return origin;
            yield break;
        }

        for (int i = 0; i < size; i++)
        {
            int j = size - i;
            yield return (origin.x + i, origin.y + j);
            yield return (origin.x + j, origin.y - i);
            yield return (origin.x - i, origin.y - j);
            yield return (origin.x - j, origin.y + i);
        }
    }

    private static (int, int, int) ComputeTransformationMatrix((int x, int y)[] locations, int[] outputs)
    {
        (int x1, int y1) = locations[0];
        (int x2, int y2) = locations[1];
        (int x3, int y3) = locations[2];

        var o1 = outputs[0];
        var o2 = outputs[1];
        var o3 = outputs[2];

        var det = x3 * (y2 - y1) + x2 * (y1 - y3) + x1 * (y3 - y2);
        var i = ((y3 - y2) * o1 + (y1 - y3) * o2 + (y2 - y1) * o3) / det;
        var j = ((x2 - x3) * o1 + (x3 - x1) * o2 + (x1 - x2) * o3) / det;
        var k = ((x3 * y2 - x2 * y3) * o1 + (x1 * y3 - x3 * y1) * o2 + (x2 * y1 - x1 * y2) * o3) / det;

        return (i, j, k);
    }
}
