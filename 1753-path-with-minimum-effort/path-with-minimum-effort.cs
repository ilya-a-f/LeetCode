public class Solution
{
    public int MinimumEffortPath(int[][] heights)
    {
        var rows = heights.Length;
        var cols = heights[0].Length;

        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckEffort(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckEffort(int effort)
        {
            var queue = new Queue<int>();
            var visited = new HashSet<int>();
            queue.Enqueue(0);

            while (queue.TryDequeue(out var cell))
            {
                var (row, col) = int.DivRem(cell, 100);

                if (row == rows - 1 && col == cols - 1)
                    return true;

                if (!visited.Add(cell))
                    continue;
                
                foreach (var (dr, dc) in delta)
                {
                    if (row + dr >= 0 && row + dr < rows &&
                        col + dc >= 0 && col + dc < cols)
                    {
                        var height = heights[row][col];
                        var next = heights[row + dr][col + dc];
                        var nextCell = (row + dr) * 100 + col + dc;

                        if (Math.Abs(height - next) <= effort &&
                            !visited.Contains(nextCell))
                            queue.Enqueue(nextCell);
                    }
                }
            }

            return false;
        }
    }

    static readonly List<(int dr, int dc)> delta = [(-1, 0), (0, -1), (1, 0), (0, 1)];
}