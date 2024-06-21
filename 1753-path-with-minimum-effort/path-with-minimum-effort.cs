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
            var queue = new Queue<(int x, int y)>();
            var visited = new HashSet<(int, int)>();
            queue.Enqueue((0, 0));

            while (queue.TryDequeue(out var cell))
            {
                var (row, col) = cell;

                if (row == rows - 1 && col == cols - 1)
                    return true;

                if (!visited.Add(cell))
                    continue;
                
                foreach (var (dr, dc) in new[] { (-1, 0), (0, -1), (1, 0), (0, 1) })
                {
                    if (row + dr >= 0 && row + dr < rows &&
                        col + dc >= 0 && col + dc < cols)
                    {
                        var height = heights[row][col];
                        var next = heights[row + dr][col + dc];

                        if (Math.Abs(height - next) <= effort &&
                            !visited.Contains((row + dr, col + dc)))
                            queue.Enqueue((row + dr, col + dc));
                    }
                }
            }

            return false;
        }
    }
}