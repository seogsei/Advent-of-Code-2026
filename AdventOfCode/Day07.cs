using System.Numerics;

namespace AdventOfCode;

internal class Day07 : BaseDay
{
    private readonly string _input;
    private readonly string[] _constraints;

    public Day07()
    {
        _input = File.ReadAllText(InputFilePath);
        _constraints = _input.Split(Environment.NewLine);
    }

    public override ValueTask<string> Solve_1()
    {
        var matrix = CreateMatrix("SHOVEL", _constraints);
        SolveMatrix(matrix);
        return new(Out(matrix[0][^1]));
    }

    public override ValueTask<string> Solve_2()
    {
        var matrix = CreateMatrix("X", _constraints);
        SolveMatrix(matrix);
        return new(Out(matrix[0][^1]));
    }

    private static Complex[][] CreateMatrix(string variable, string[] equations)
    {
        List<string> variables = [..equations.SelectMany(GetVariables).Prepend(variable).Distinct()];
        return [.. equations.Select(e => CreateEquation(variables, e))];
    }

    private static IEnumerable<string> GetVariables(string line)
    {
        var split = line.Split(' ');
        yield return split[0];

        if (split[2] is "between")
        {
            yield return split[3];
            yield return split[5];
        }
        else if (split[3] is "from")
        {
            yield return split[4];
        }
    }
    private static Complex[] CreateEquation(List<string> variables, string line)
    {
        var arr = new Complex[variables.Count + 1];

        var split = line.Split(' ', StringSplitOptions.TrimEntries);
        if (split[2] is "between")
        {
            arr[variables.IndexOf(split[0])] = 2;
            arr[variables.IndexOf(split[3])] = -1;
            arr[variables.IndexOf(split[5])] = -1;
        }
        else if (split[3] is "from")
        {
            arr[variables.IndexOf(split[0])] = 1;
            arr[variables.IndexOf(split[4])] = -1;

            var nums = split[2].Split(',', 2);
            arr[^1] = new(int.Parse(nums[0]), int.Parse(nums[1]));
        }
        else if (split[2] is "at")
        {
            arr[variables.IndexOf(split[0])] = 1;

            var nums = split[3].Split(',', 2);
            arr[^1] = new(int.Parse(nums[0]), int.Parse(nums[1]));
        }

        return arr;
    }

    private static void SolveMatrix(Complex[][] matrix)
    {
        // Perform Gauss-Jordan elimination.
        // The last column contains the right-hand side of the equations.
        for (int row = 0, col = 0;
            row < matrix.Length && col < matrix[row].Length - 1;)
        {
            // find row to pivot
            var found = false;
            for (var j = row; !found && j < matrix.Length; j++)
            {
                if (!matrix[j][col].Equals(default))
                {
                    found = true;
                    //Swap rows
                    (matrix[row], matrix[j]) = (matrix[j], matrix[row]);
                }
            }

            if (!found)
            {
                // we cannot eliminate in this column
                col++;
                continue;
            }

            MultiplyRow(matrix[row], 1 / matrix[row][col]);

            for (var j = 0; j < matrix.Length; j++)
            {
                if (row != j)
                {
                    AddRow(matrix, row, j, -matrix[j][col]);
                }
            }

            col++;
            row++;
        }
    }

    private static void MultiplyRow(Complex[] row, Complex d)
    {
        for (int i = 0; i < row.Length; i++) 
        {
            row[i] *= d;
        }
    }

    private static void AddRow(Complex[][] matrix, int source, int destination, Complex d)
    {
        if (d == Complex.Zero)
            return;

        for (var i = 0; i < matrix[destination].Length; i++)
        {
            matrix[destination][i] += d * matrix[source][i];
        }
    }

    private static string Out(Complex complex)
    {
        return complex.Real.ToString() + ',' + complex.Imaginary.ToString();
    }
}
