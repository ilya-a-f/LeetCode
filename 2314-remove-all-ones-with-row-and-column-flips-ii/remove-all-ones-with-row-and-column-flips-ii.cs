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
                initial |= 1 << (i * n + j);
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
            
            for (var bit = 0; bit < m * n; bit++)
            {
                if ((state & (1 << bit)) == 0)
                    continue;
                
                var next = state;
                var (r, c) = int.DivRem(bit, n);

                for (var i = 0; i < m; i++)
                {
                    var mask = 1 << (i * n + c);
                    if ((next & mask) != 0)
                        next ^= mask;
                }

                for (var j = 0; j < n; j++)
                {
                    var mask = 1 << (r * n + j);
                    if ((next & mask) != 0)
                        next ^= mask;
                }

                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }
        
        return int.MinValue;
    }
}