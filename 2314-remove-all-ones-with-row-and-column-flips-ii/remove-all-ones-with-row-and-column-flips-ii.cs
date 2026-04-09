public class Solution
{
    public int RemoveOnes(int[][] grid)
    {
        var initial = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 1)
                initial |= 1 << i * n + j;
        }

        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(initial);
        visited.Add(initial);

        for (var operation = 0; queue.Count > 0; operation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var peek = queue.Peek();
            if (peek == 0)
                return operation;

            while (peek != 0)
            {
                var bit = int.TrailingZeroCount(peek & -peek);
                peek = peek & (peek - 1);

                var next = queue.Peek();
                var (r, c) = int.DivRem(bit, n);

                for (var i = 0; i < m; i++)
                    next &= ~(1 << i * n + c);

                for (var j = 0; j < n; j++)
                    next &= ~(1 << r * n + j);

                if (visited.Add(next))
                    queue.Enqueue(next);
            }

            queue.Dequeue();
        }

        throw new Exception("Unreachable code");
    }
}