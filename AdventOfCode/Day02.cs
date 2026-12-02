namespace AdventOfCode;

public class Day02 : BaseDay
{
    private readonly string _input;
    private const string path = "oygbvr";
    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var program = _input;
        return new(CalculateDistance(program).ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var program = _input.OrderByDescending(path.IndexOf);
        return new(CalculateDistance(program).ToString());
    }

    private static int CalculateDistance(IEnumerable<char> program)
    {
        int distance = 0;
        var currentField = 'r';
        foreach (var c in program)
        {
            if (currentField == c)
            {
                distance += 6;
                continue;
            }

            distance += (path.IndexOf(c) - path.IndexOf(currentField) + 6) % 6;
            currentField = c;
        }

        return distance;
    }
}
