public class Solution
{
    public int RemoveOnes(int[][] grid)
    {
        var initial = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var rowMasks = CalcRowMasks();
        var colMasks = CalcColMasks();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            initial |= grid[i][j] << i * n + j;

        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(initial);
        visited.Add(initial);

        for (var operation = 0; queue.Count > 0; operation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var state = queue.Dequeue();
            if (state == 0)
                return operation;

            for (var mask = state; mask != 0; mask = mask & (mask - 1))
            {
                var z = int.TrailingZeroCount(mask & -mask);
                var next = state & ~rowMasks[z / n] & ~colMasks[z % n];

                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        throw new Exception("Unreachable code");

        int[] CalcRowMasks()
        {
            var rowMasks = new int[m];
            var rowMask = (1 << n) - 1;

            for (var row = 0; row < m; row++)
                rowMasks[row] = rowMask << n * row;

            return rowMasks;
        }

        int[] CalcColMasks()
        {
            var colMasks = new int[n];
            var colMask = 1;

            for (var row = 0; row < m - 1; row++)
                colMask |= colMask << n;

            for (var col = 0; col < n; col++)
                colMasks[col] = colMask << col;

            return colMasks;
        }
    }
}