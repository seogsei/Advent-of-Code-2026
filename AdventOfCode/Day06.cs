namespace AdventOfCode;

internal class Day06 : BaseDay
{
    private readonly string _input;
    private readonly Dictionary<int, List<int>> nodes;

    public Day06()
    {
        _input = File.ReadAllText(InputFilePath);
        nodes = [];
        var connections = _input.Split(Environment.NewLine)
            .Select(s => s.Split('-'))
            .Select<string[], (int id, IEnumerable<int> links)>(p => (int.Parse(p[0]), p[1].Split(',').Select(int.Parse)));

        foreach (var (id, links) in connections)
        {
            nodes.TryAdd(id, []);

            foreach (var link in links)
            {
                nodes[id].Add(link);

                if(!nodes.ContainsKey(link))
                    nodes.Add(link, []);

                nodes[link].Add(id);
            }
        }
    }

    public override ValueTask<string> Solve_1()
    {
        var corners = nodes.Where(p => p.Value.Count == 2);
        int cornerA = corners.First().Key;
        var distA = FindDistancesFrom(cornerA, nodes);
        var cornerB = corners.OrderBy(c => distA[c.Key]).Skip(1).First().Key;
        var distB = FindDistancesFrom(cornerB, nodes);

        var edgeSize = distA[cornerB];
        return new(distA.Where(pair => pair.Value == edgeSize).First(pair => distB[pair.Key] == edgeSize).Key.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var corners = nodes.Where(p => p.Value.Count == 2);
        var cornerA = corners.First().Key;
        var distanceFromCornerA = FindDistancesFrom(cornerA, nodes);
        var cornerB = corners.OrderBy(c => distanceFromCornerA[c.Key]).Skip(1).First().Key;
        var distanceFromCornerB = FindDistancesFrom(cornerB, nodes);
        var size = distanceFromCornerA[cornerB];

        var distFrom1 = FindDistancesFrom(1, nodes);
        var distFrom2 = FindDistancesFrom(2, nodes);
        var distFrom3 = FindDistancesFrom(3, nodes);

        var cornerACandidates = GetDiamond((47, 30), distFrom1[cornerA])
            .Intersect(GetDiamond((29, 59), distFrom2[cornerA]))
            .Intersect(GetDiamond((56, 35), distFrom3[cornerA]));

        var cornerBCandidates = GetDiamond((47, 30), distFrom1[cornerB])
            .Intersect(GetDiamond((29, 59), distFrom2[cornerB]))
            .Intersect(GetDiamond((56, 35), distFrom3[cornerB]));

        var cornerACoords = (0, 0);
        var cornerBCoords = (0, 0);

        foreach (var candidate in cornerACandidates)
        {
            var points = GetOrthagonalPoints(candidate, size);

            var intersect = GetOrthagonalPoints(candidate, size).Intersect(cornerBCandidates);
            if (intersect.Any())
            {
                cornerACoords = candidate;
                cornerBCoords = intersect.First();
            }
        }

        var targetCoordinates = GetDiamond(cornerACoords, distanceFromCornerA[2026])
            .Intersect(GetDiamond(cornerBCoords, distanceFromCornerB[2026]))
            .Intersect(GetDiamond((47, 30), distFrom1[2026])).First();

        return new(targetCoordinates.ToString());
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

    private static IEnumerable<(int, int)> GetOrthagonalPoints((int x, int y) origin, int distance)
    {
        if (distance is 0)
        {
            yield return origin;
            yield break;
        }

        int i = 0;
        int j = distance - i;
        yield return (origin.x + i, origin.y + j);
        yield return (origin.x + j, origin.y - i);
        yield return (origin.x - i, origin.y - j);
        yield return (origin.x - j, origin.y + i);
    }
}
