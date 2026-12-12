using System.Numerics;

namespace AdventOfCode;

internal class Day11 : BaseDay
{
    private readonly string _input;
    private readonly string[] _lines;

    public Day11()
    {
        _input = File.ReadAllText(InputFilePath);
        _lines = _input.Split(Environment.NewLine);
    }

    public override ValueTask<string> Solve_1()
    {
        return new(_lines.Select(ParseLine)
            .Aggregate(2026L, (acc, op) => op.condition(acc) ? op.operation(acc) : acc)
            .ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new(_lines.Reverse()
            .Select(InverseTransformation)
            .Aggregate<Func<Range, IEnumerable<Range>>, IEnumerable<Range>>([new Range(2026, 2027)], static (res, op) => MergeRanges(res.SelectMany(op)))
            .Sum(r => r.Length)
            .ToString());
    }

    private (Func<long, bool> condition, Func<long, long> operation) ParseLine(string line)
    {
        var parts = line.Split(' ');

        Func<long, long> operation;
        if (parts[2] is "acc")
        {
            var value = long.Parse(parts[4]);
            operation = (acc) => acc + value;
        }
        else
        {
            var value = long.Parse(parts[2]);
            operation = (acc) => value - acc;
        }
        
        Func<long, bool> condition;
        if (parts.Length > 5)
        {
            var conditionValue = long.Parse(parts[8]);

            condition = parts[7] is ">" ? ((acc) => acc > conditionValue) : ((acc) => acc < conditionValue);
        }
        else
        {
            condition = (_) => true;
        }


        return (condition, operation);
    }

    private Func<Range, IEnumerable<Range>> InverseTransformation(string line)
    {
        var p = line.Split(' ');

        Func<Range, Range> op;
        if (p[2] is "acc")
        {
            op = ((r) =>
            {
                long value = long.Parse(p[4]);
                return new Range(r.Start - value, r.End - value);
            });
        }
        else
        {
            op = ((r) =>
            {
                long value = long.Parse(p[2]);
                return new Range(value - r.End + 1, value - r.Start + 1);
            });
        }

        if (p.Length < 6)
        {
            return (r) => [op(r)];
        }
        else
        {
            var conditionValue = long.Parse(p[8]);

            Range guard;
            Range complement;
            if (p[7] is ">")
            {
                guard = new Range(conditionValue + 1, long.MaxValue);
                complement = new Range(long.MinValue, conditionValue + 1);
            }
            else
            {
                guard = new Range(long.MinValue, conditionValue);
                complement = new Range(conditionValue, long.MaxValue);
            }

            return (r) => [Range.Intersect(r, complement), Range.Intersect(op(r), guard)];
        }
    }

    private readonly struct Range(long start, long end)
    {
        //Inclusive
        public long Start { get; } = start;           
        public long End { get; } = end;

        public long Length => End - Start;

        public static Range Intersect(Range lhs, Range rhs)
        {
            var start = Math.Max(lhs.Start, rhs.Start);
            var end = Math.Min(lhs.End, rhs.End);
            return start < end ? new Range(start, end) : Zero;
        }

        public static Range Zero => default;

        public override string ToString()
        {
            return $"[{Start}, {End}): " + Length;
        }
    }

    private static IEnumerable<Range> MergeRanges(IEnumerable<Range> ranges)
    {
        Range[] sortedRanges = [.. ranges];
        sortedRanges.Sort((r, l) => r.Start.CompareTo(l.Start));

        var start = sortedRanges[0].Start;
        var end = sortedRanges[0].End;
        for(int i = 1; i < sortedRanges.Length; i++)
        {
            if (end < sortedRanges[i].Start)
            {
                if (end - start > 0)
                {
                    yield return new Range(start, end);
                }

                start = sortedRanges[i].Start;
                end = sortedRanges[i].End;
            }
            else
            {
                end = Math.Max(end, sortedRanges[i].End);
            }
        }

        yield return new Range(start, end);
    }
}
