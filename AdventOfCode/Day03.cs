namespace AdventOfCode;

internal class Day03 : BaseDay
{
    private readonly string _input;

    public Day03()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var grid = _input.Split(Environment.NewLine);

        ulong counter = 0;
        for (int y = 0; y < grid.Length - 1; y++)
        {
            for (int x = 0; x < grid.Length - 1; x++)
            {
                if (grid[y][x] != '#')
                {
                    continue;
                }

                for (int size = 1; size < Math.Min(grid.Length - x, grid.Length - y); size++)
                {
                    if (grid[y][x + size] == '#' && grid[y + size][x + size] == '#' && grid[y + size][x] == '#')
                    {
                        counter++;
                    }
                }
            }
        }

        return new(counter.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var grid = _input.Split(Environment.NewLine);

        ulong counter = 0;
        for (int y = 0; y < grid.Length - 1; y++)
        {
            for (int x = 0; x < grid.Length - 1 ; x++)
            {
                if (grid[y][x] != '#')
                {
                    continue;
                }

                for (int sizeX = 1; sizeX < Math.Min(grid.Length - x, grid.Length - y); sizeX++) 
                { 
                    for (int sizeY = 0; sizeY < Math.Min(x + 1, grid.Length - sizeX - y); sizeY++)
                    {
                        if (grid[y + sizeY][x + sizeX] == '#' && grid[y + sizeX + sizeY][x + sizeX - sizeY] == '#' && grid[y + sizeX][x - sizeY] == '#')
                        {
                            counter++;
                        }
                    }
                }
            }
        }
       
        return new(counter.ToString());
    }
}
