namespace AdventOfCode
{
    internal partial class Day05 : BaseDay
    {
        private readonly string _input;
        private readonly Func<int, int>[] _buttons;
        
        public Day05()
        {
            _input = File.ReadAllText(InputFilePath);
            _buttons = [.. _input.Split(' ').Select(s => s.Trim('[', ']')).Select(Parse)];
        }

        public override ValueTask<string> Solve_1()
        {
            var set = new HashSet<int>();
            for (var a = 0; a < _buttons.Length; a++)
                for (var b = 0; b < _buttons.Length; b++)
                    for (var c = 0; c < _buttons.Length; c++)
                    {
                        set.Add(_buttons[c](_buttons[b](_buttons[a](0))));
                    }

            return new(set.Sum().ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var set = new HashSet<int>();
            Foo(0, set, _buttons);
            return new(set.Sum().ToString());
        }

        private static void Foo(int display, HashSet<int> set, IEnumerable<Func<int, int>>buttons)
        {
            foreach(var button in buttons)
            {
                var result = button(display);
                if (set.Add(result))
                    Foo(result, set, buttons);
            }
        }

        private static Func<int,int> Parse(string label)
        {
            if (label is "oct") return Oct;
            if (label is "bksp") return Backspace;
            if (label[0] is '*') return display => Mul(display, int.Parse(label[1..]));
            if (label[0] is '/') return display => Div(display, int.Parse(label[1..]));
            if (label.Contains("->"))
            {
                var parts = label.Split("->");
                return display => Replace(display, parts[0], parts[1]);
            }
            return display => Apppend(display, label);
        }

        private static int Apppend(int display, string value)
        {
            if (display is 0)
                return int.Parse(value);

            var result = int.Parse(display.ToString() + value);
            return result < 10000 ? result : display;
        }
        private static int Mul(int display, int value)
        {
            var result = display * value;
            return result < 10000 ? result : display;
        }

        private static int Div(int display, int value)
        {
            return display / (value);
        }

        private static int Replace(int display, string from, string to)
        {
            return int.Parse(display.ToString().Replace(from, to));
        }

        private static int Oct(int display)
        {
            var result = int.Parse(Convert.ToString(display, 8));
            return result < 10000 ? result : display;
        }

        private static int Backspace(int display) => display / 10;
    }
}
