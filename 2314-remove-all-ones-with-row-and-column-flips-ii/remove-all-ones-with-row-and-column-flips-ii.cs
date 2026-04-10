public class Solution
{
    public int RemoveOnes(int[][] grid)
    {
        var initial = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var masks = new int[m * n];
        var rowMasks = CalcRowMasks();
        var colMasks = CalcColMasks();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            var index = i * n + j;
            initial |= grid[i][j] << index;
            masks[index] = rowMasks[i] | colMasks[j];
        }

        var visited = new BitArray(1 << m * n);
        var queue = new Queue<int>(m * n);
        visited[initial] = true;
        queue.Enqueue(initial);

        for (var operation = 0; queue.Count > 0; operation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var state = queue.Dequeue();
            if (state == 0)
                return operation;

            for (var mask = state; mask != 0; mask = mask & (mask - 1))
            {
                var z = int.TrailingZeroCount(mask);
                var next = state & ~masks[z];

                if (visited[next] == false)
                {
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        throw new Exception("Unreachable code");

        int[] CalcRowMasks()
        {
            var rowMask = 0;
            for (var col = 0; col < n; col++)
                rowMask |= 1 << col;

            var rowMasks = new int[m];
            for (var row = 0; row < m; row++)
                rowMasks[row] = rowMask << n * row;

            return rowMasks;
        }

        int[] CalcColMasks()
        {
            var colMask = 0;
            for (var row = 0; row < m; row++)
                colMask |= 1 << n * row;

            var colMasks = new int[n];
            for (var col = 0; col < n; col++)
                colMasks[col] = colMask << col;

            return colMasks;
        }
    }
}