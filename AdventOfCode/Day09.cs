using System.Collections;
using System.Numerics;

namespace AdventOfCode;


internal class Day09 : BaseDay
{
    private readonly string _input;
    private readonly CircuitBoard _board;

    public Day09()
    {
        _input = File.ReadAllText(InputFilePath);
        if(false)
        {
            _input =
            """"
            ...#..
            ......
            F...F.
            L..7..
            ......
            ...#..
            """";
        }
        if (false)
        {
            _input =
            """"
            ..........
            .|.F..|...
            ..|....-..
            ...L.F-..J
            L...#...-.
            .....-...|
            ..7#L..|..
            |.........
            ..||..-.-.
            ..........
            """";
        }

        _board = new CircuitBoard(_input);
    }

    public override ValueTask<string> Solve_1()
    {
        _board.Fix();
        return new ValueTask<string>(_board.GetCost().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        _board.Fix(true);
        return new ValueTask<string>(_board.GetCost().ToString());
    }

    private static long GetTracePositionCostFactor(Vector2DInt position)
    {
        return 1L + position.X * 1000 + position.Y;
    }
    private static long GetTracePrintTime(char traceType) => traceType switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => throw new NotImplementedException()
    };


    private class CircuitBoard
    {
        private static readonly (Vector2DInt offset, Direction flag, char[] connectedTraces)[] _data =
                [(Vector2DInt.Up ,Direction.Up, ['|', 'F', '7'])
                , (Vector2DInt.Down ,Direction.Down, ['|', 'L', 'J'])
                , (Vector2DInt.Right ,Direction.Right, ['-', 'J', '7'])
                , (Vector2DInt.Left ,Direction.Left, ['-', 'F', 'L'])];

        private readonly char[][] _grid;
        private readonly DisjointSet<Vector2DInt> _segments;
        private readonly Queue<Vector2DInt> _queue;

        public CircuitBoard(string input)
        {
            _grid = [.. input.Split(Environment.NewLine).Select(l => l.ToArray())];

            _segments = new();
            _queue = new();

            for (int y = 0; y < _grid.Length; y++)
            {
                for (int x = 0; x < _grid[y].Length; x++)
                {
                    if (TraceAt((x, y)) is '#')
                        continue;

                    if (TraceAt((x, y)) is '.')
                        _queue.Enqueue((x, y));

                    _segments.MakeSet((x, y));
                }
            }

            for (int y = 0; y < _grid.Length; y++)
            {
                for (int x = 0; x < _grid[y].Length; x++)
                {
                    if (TraceAt((x, y)) is '#' or '.')
                        continue;

                    SetTraceAt((x, y), TraceAt((x, y)));
                }
            }
        }

        public long SegmentCount()
        {
            return _segments.Select(_segments.FindSet).Distinct().LongCount();
        }

        public void Fix(bool preventMultiSegments = false)
        {
            do
            {
                if (_queue.TryDequeue(out var position))
                {

                    UpdateTile(position, false);
                }


                if (_queue.Count is 0
                    && preventMultiSegments)
                {
                    for (int y = 0; y < _grid.Length; y++)
                    {
                        for (int x = 0; x < _grid[y].Length; x++)
                        {
                            UpdateTile((x, y), true);
                        }
                    }
                }
            } while (_queue.Count > 0);
        }

        private void UpdateTile(Vector2DInt position, bool preventMultiSegments)
        {
            if (TraceAt(position) is not '.')
                return;

            Direction connectedFlag = 0;
            Direction openFlag = 0;

            foreach (var (offset, flag, connectedTraces) in _data)
            {
                var adjacent = position + offset;
                if (!IsValidPositon(adjacent))
                    continue;

                if (TraceAt(adjacent) is '#')
                    continue;

                if (TraceAt(adjacent) is '.')
                {
                    if (!preventMultiSegments || !InSameSegment(position, adjacent))
                        openFlag |= flag;

                    continue;
                }

                if (connectedTraces.Contains(TraceAt(adjacent)))
                {
                    openFlag |= flag;
                    connectedFlag |= flag;
                    continue;
                }
            }

            if (BitOperations.PopCount((nuint)connectedFlag) is 2)
            {
                SetTraceAt(position, GetTraceFromDirections(connectedFlag));
                return;
            }

            if (BitOperations.PopCount((nuint) openFlag) is 2)
            {
                SetTraceAt(position, GetTraceFromDirections(openFlag));
                return;
            }

            if(BitOperations.PopCount((nuint)openFlag) < 2)
            {
                _queue.Enqueue(position);
            }
        }
        private static char GetTraceFromDirections(Direction direction) => direction switch
        {
            Direction.Up | Direction.Down => '|',
            Direction.Left | Direction.Right => '-',
            Direction.Down | Direction.Right => 'F',
            Direction.Down | Direction.Left => '7',
            Direction.Up | Direction.Right => 'L',
            Direction.Up| Direction.Left => 'J',
            _ => throw new NotImplementedException(),
        };

        private static Vector2DInt[] GetTraceOffsets(char traceType) => traceType switch
        {
            '|' => [Vector2DInt.Up, Vector2DInt.Down],
            '-' => [Vector2DInt.Left, Vector2DInt.Right],
            'F' => [Vector2DInt.Down, Vector2DInt.Right],
            '7' => [Vector2DInt.Down, Vector2DInt.Left],
            'L' => [Vector2DInt.Up, Vector2DInt.Right],
            'J' => [Vector2DInt.Up, Vector2DInt.Left],
            _ => throw new NotImplementedException()
        };

        private char TraceAt(Vector2DInt position)
        {
            return _grid[position.Y][position.X];
        }

        private bool InSameSegment(Vector2DInt a, Vector2DInt b)
        {
            return _segments.FindSet(a) == _segments.FindSet(b);
        }

        private void SetTraceAt(Vector2DInt position, char traceType)
        {
            _grid[position.Y][position.X] = traceType;
            
            foreach (var offset in GetTraceOffsets(traceType))
            {
                _segments.Union(position, position + offset);
            }

            foreach(var adjacent in GetAdjacentTiles(position))
            {
                if (TraceAt(adjacent) is '.')
                    _queue.Enqueue(adjacent);
            }
        }

        private IEnumerable<Vector2DInt> GetAdjacentTiles(Vector2DInt position)
        {
            foreach (var offset in new Vector2DInt[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) 
            {
                Vector2DInt adjacent = position + offset;
                if (IsValidPositon(adjacent))
                    yield return adjacent;
            }
        }

        private bool IsValidPositon(Vector2DInt position)
        {
            return position.Y >= 0 && position.Y < _grid.Length
                && position.X >= 0 && position.X < _grid[position.Y].Length;
        }

        public long GetCost()
        {
            long sum = 0;
            for (int y = 0; y < _grid.Length; y++)
            {
                for (int x = 0; x < _grid[y].Length; x++)
                {
                    if (TraceAt((x, y)) is '#' or '.')
                        continue;

                    sum += GetTracePositionCostFactor((x,y)) * GetTracePrintTime(TraceAt((x, y)));
                }
            }
            return sum;
        }

        internal void Print()
        {
            foreach (var row in _grid)
            {
                Console.WriteLine(string.Join(string.Empty, row));
            }
        }

        [Flags]
        private enum Direction
        {
            Up = 1,
            Down = 2,
            Left = 4,
            Right = 8,
        }
    }

    private record struct Vector2DInt(int X, int Y)
        : IAdditionOperators<Vector2DInt, Vector2DInt, Vector2DInt>
    {
        public static readonly Vector2DInt Up = (0, -1);
        public static readonly Vector2DInt Down = (0, 1);
        public static readonly Vector2DInt Left = (-1, 0);
        public static readonly Vector2DInt Right = (1, 0);

        public readonly bool Equals(Vector2DInt @int)
        {
            return X == @int.X &&
                   Y == @int.Y;
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public static Vector2DInt operator +(Vector2DInt left, Vector2DInt right)
        {
            return (left.X + right.X, left.Y + right.Y);
        }

        public static implicit operator (int x, int y)(Vector2DInt value)
        {
            return (value.X, value.Y);
        }

        public static implicit operator Vector2DInt((int x, int y) value)
        {
            return new Vector2DInt(value.x, value.y);
        }
    }

    class Node<T>
    {
        public T Data { get; set; }
        public Node<T> Parent { get; set; }
        public int Rank { get; set; }

        public Node(T data)
        {
            Data = data;
            Parent = this;
            Rank = 0;
        }
    }

    public class DisjointSet<T> : IEnumerable<T>
    {
        private readonly Dictionary<T, Node<T>> _nodes;

        public int Count => _nodes.Count;

        public DisjointSet()
        {
            _nodes = [];
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _nodes.Keys.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _nodes.Keys.GetEnumerator();
        }

        public bool ContainsData(T data)
        {
            return _nodes.ContainsKey(data);
        }

        public bool MakeSet(T data)
        {
            if (ContainsData(data))
                return false;

            _nodes.Add(data, new Node<T>(data));
            return true;
        }

        public bool Union(T dataA, T dataB)
        {
            var nodeA = _nodes[dataA];
            var nodeB = _nodes[dataB];

            var rootA = FindSet(nodeA);
            var rootB = FindSet(nodeB);

            if (rootA == rootB)
                return false;

            if (rootA.Rank < rootB.Rank)
                (rootA, rootB) = (rootB, rootA);

            rootB.Parent = rootA;
            if (rootA.Rank == rootB.Rank)
                rootA.Rank++;
 
            return true;
        }

        public T FindSet(T data)
        {
            return FindSet(_nodes[data]).Data;
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }

        public void Clear()
        {
            _nodes.Clear();
        }

        static Node<T> FindSet(Node<T> node)
        {
            while(node.Parent != node)
                (node, node.Parent) = (node.Parent, node.Parent.Parent);
           
            return node;
        }
    }
}
