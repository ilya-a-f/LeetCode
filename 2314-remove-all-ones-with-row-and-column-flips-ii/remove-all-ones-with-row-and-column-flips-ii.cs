public class Solution
{
    public int RemoveOnes(int[][] grid)
    {
        var initial = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var rowMasks = new int[m];
        var colMasks = new int[n];

        rowMasks[0] = (1 << n) - 1;
        for (var row = 1; row < m; row++)
            rowMasks[row] = rowMasks[row - 1] << n;
            
        colMasks[0] = 1;
        for (var row = 0; row < m - 1; row++)
            colMasks[0] |= colMasks[0] << n;
        
        for (var col = 1; col < n; col++)
            colMasks[col] = colMasks[col - 1] << 1;
        
        /*
        foreach (var rowMask in rowMasks)
            Console.WriteLine(Convert.ToString(rowMask, 2));
        
        foreach (var colMask in colMasks)
            Console.WriteLine(Convert.ToString(colMask, 2));
        */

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
            var state = queue.Dequeue();
            if (state == 0)
                return operation;

            for (var mask = state; mask != 0; mask = mask & (mask - 1))
            {
                var zeros = int.TrailingZeroCount(mask & -mask);
                var (r, c) = int.DivRem(zeros, n);
                var next = state;
                next &= ~rowMasks[r];
                next &= ~colMasks[c];

                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        throw new Exception("Unreachable code");
    }
}