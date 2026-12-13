using System.Text.RegularExpressions;

namespace AdventOfCode;

internal partial class Day08 : BaseDay
{
    private readonly string _input;

    public Day08()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        (string seed, long start, int length) = ParseInput(_input);
        var password = GetPassword(seed, start, length);

        return new(password);
    }

    public override ValueTask<string> Solve_2()
    {
        (string seed, long start, int length) = ParseInput(_input);
        var password = GetPassword(seed, start + 100000000000000L, length);

        return new(password);
    }

    private static (string seed, int start, int length) ParseInput(string input)
    {
        var matches = InputRegex.Match(input);
        var start = int.Parse(matches.Groups[2].Value);
        var seed = matches.Groups[1].Value;
        var length = int.Parse(matches.Groups[3].Value);

        return new(seed, start, length);
    }

    private static string GetPassword(string seed, long start, int length)
    {
        Span<char> pass = stackalloc char[length];

        for (var i = 0; i < length; i++)
        {
            pass[i] = GetCharacter(seed, start + i - 1);
        }

        return pass.ToString();
    }

    private static char GetCharacter(string seed, long position)
    {
        if (position < seed.Length)
        {
            return seed[(int)position];
        }

        position -= seed.Length;

        var row = (long)Math.Ceiling((Math.Sqrt(1 + 8 * (position + 1)) - 1) / 2);
        var column = (row * (row + 1) / 2) - position - 1;
        var previousPosition = row + column - 1;

        return GetCharacter(seed, previousPosition);
    }

    [GeneratedRegex(@"Seed: (\w+)\r\nPassword start: (\d+)\r\nPassword length: (\d+)")]
    private static partial Regex InputRegex { get; }
}
