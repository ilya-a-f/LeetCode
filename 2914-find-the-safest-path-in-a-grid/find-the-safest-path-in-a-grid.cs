public class Solution
{
    public int MaximumSafenessFactor(IList<IList<int>> grid)
    {
        var left = 0;
        var n = grid.Count;
        var right = grid.Count + grid.Count;
        var distances = CalcDistances(grid);

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            if (CheckSafenessFactor(mid, distances, n))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;
    }

    public bool CheckSafenessFactor(int factor, Dictionary<Cell, int> distances, int n)
    {
        var visited = new HashSet<Cell>();
        var queue = new Queue<Cell>();
        queue.Enqueue(Cell.Start());
        var finish = Cell.Finish(n);

        while (queue.TryDequeue(out var cell))
        {
            if (distances.TryGetValue(cell, out var d) && d >= factor)
            {
                if (cell == finish)
                    return true;
                
                foreach (var next in cell.Next)
                    if (visited.Add(next))
                        queue.Enqueue(next);
            }
        }

        return false;
    }

    public Dictionary<Cell, int> CalcDistances(IList<IList<int>> grid)
    {
        var distances = new Dictionary<Cell, int>();
        var queue = new Queue<Cell>();

        for (var i = 0; i < grid.Count; i++)
        for (var j = 0; j < grid.Count; j++)
        {
            var cell = new Cell(i, j);
            distances[cell] = int.MaxValue;

            if (grid[i][j] == 1)
                queue.Enqueue(cell);
        }

        var count = 0;
        var distance = -1;
        while ((count = queue.Count) > 0)
        {
            distance += 1;
            for (var n = 0; n < count; n++)
            {
                var cell = queue.Dequeue();
                if (distances.TryGetValue(cell, out var d) && distance < d)
                {
                    distances[cell] = distance;
                    foreach (var next in cell.Next)
                        queue.Enqueue(next);
                }
            }
        }

        return distances;
    }

    public record struct Cell(int num)
    {
        public Cell(int x, int y) : this(x << 16 | y) { }
        public int GetX() => num >> 16;
        public int GetY() => num & 0xFFFF;
        public void Deconstruct(out int x, out int y) => (x, y) = (GetX(), GetY());
        public static Cell Start() => new Cell(0, 0);
        public static Cell Finish(int n) => new Cell(n - 1, n - 1);
        public Cell Up => new Cell(GetX(), GetY() - 1);
        public Cell Down => new Cell(GetX(), GetY() + 1);
        public Cell Left => new Cell(GetX() - 1, GetY());
        public Cell Right => new Cell(GetX() + 1, GetY());
        public Cell[] Next => [Up, Down, Left, Right];
    }
}