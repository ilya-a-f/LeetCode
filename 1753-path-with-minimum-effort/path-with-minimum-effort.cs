public class Solution
{
    public int MinimumEffortPath(int[][] heights)
    {
        var rows = heights.Length;
        var cols = heights[0].Length;

        var left = 0;
        var right = heights.Max(row => row.Max());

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
            var stack = new Stack<int>([0]);
            var visited = new HashSet<int>([0]);

            while (stack.TryPop(out var cell))
            {
                var (row, col) = int.DivRem(cell, 1000);

                if (row == rows - 1 && col == cols - 1)
                    return true;
                
                foreach (var (dr, dc) in moves)
                {
                    if (row + dr < 0 || row + dr == rows ||
                        col + dc < 0 || col + dc == cols)
                        continue;

                    var nextCell = 1000 * (row + dr) + (col + dc);
                    var nextEffort = Math.Abs(
                        heights[row][col] -
                        heights[row + dr][col + dc]);
                        
                    if (nextEffort <= effort &&
                        visited.Add(nextCell))
                        stack.Push(nextCell);
                }
            }

            return false;
        }
    }

    List<(int dr, int dc)> moves = [(-1, 0), (0, -1), (1, 0), (0, 1)];
}