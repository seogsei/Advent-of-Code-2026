namespace AdventOfCode;

public class Day01 : BaseDay
{
    private readonly string _input;

    public Day01()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var result = _input.Split(Environment.NewLine)
            .GroupBy(i => i)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1L, (acc, g) => acc * long.Parse(g.Key));

        return new(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var result = _input.Split(Environment.NewLine)
            .GroupBy(i => i)
            .OrderBy(g => g.Count())
            .Take(3)
            .Aggregate(1L, (acc, g) => acc * long.Parse(g.Key));

        return new(result.ToString());
    }
}
