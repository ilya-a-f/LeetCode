public class Solution
{
    public int MinimumEffortPath(int[][] heights)
    {
        var rows = heights.Length;
        var cols = heights[0].Length;

        var left = 0;
        var right = heights.Max(h => h.Max());

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckEffort(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckEffort(int maxEffort)
        {
            var stack = new Stack<int>([0]);
            var visited = new HashSet<int>([0]);

            while (stack.TryPop(out var cell))
            {
                var (row, col) = int.DivRem(cell, 1000);

                if (row == rows - 1 && col == cols - 1)
                    return true;

                foreach (var (r, c) in moves)
                {
                    if (row + r < 0 || row + r >= rows ||
                        col + c < 0 || col + c >= cols)
                        continue;

                    var currHeight = heights[row][col];
                    var nextHeight = heights[row + r][col + c];
                    var nextEffort = Math.Abs(nextHeight - currHeight);
                    var nextCell = 1000 * (row + r) + (col + c);

                    if (nextEffort <= maxEffort &&
                        visited.Add(nextCell))
                        stack.Push(nextCell);
                }
            }

            return false;
        }
    }

    static List<(int, int)> moves = [(-1, 0), (0, -1), (1, 0), (0, 1)];
}