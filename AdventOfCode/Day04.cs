using Spectre.Console;

namespace AdventOfCode
{
    internal class Day04 : BaseDay
    {
        private readonly string _input;

        public Day04()
        {
            _input = File.ReadAllText(InputFilePath);
        }

        public override ValueTask<string> Solve_1()
        {
            return new(_input.Split(Environment.NewLine).Select(FindInstruction).Sum(i => i.Length).ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            return new(FindInstruction(_input.Replace(Environment.NewLine, string.Empty)).Length.ToString());
        }

        private static string FindInstruction(string input)
        {
            for (int i = 1; i <= input.Length; i++)
            {
                var instruction = input[..i];

                if (MatchString(input, instruction))
                {
                    return instruction;
                }
            }

            return null;
        }

        private static bool MatchString(string input, string instruction)
        {
            for (int i = 0; i < instruction.Length; i++)
            {
                var c = instruction[i];
                for (int j = i; j < input.Length; j += instruction.Length)
                {
                    if (input[j] is '?' || input[j] == c)
                    {
                        continue;
                    }
                    if (c is '?')
                    {
                        c = input[j];
                        continue;
                    }

                    return false;
                }
            }

            return true;
        }
    }
}
