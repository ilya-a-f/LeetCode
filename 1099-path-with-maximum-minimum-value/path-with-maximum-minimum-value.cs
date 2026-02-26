public class Solution
{
    public int MaximumMinimumPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        
        var left = 0;
        var right = Math.Min(grid[0][0], grid[m - 1][n - 1]);
        
        while (left < right)
        {
            var mid = left + (right - left + 1) / 2;
            
            if (CanReach(mid))
                left = mid;
            else
                right = mid - 1;
        }
        
        return left;
        
        bool CanReach(int threshold)
        {
            if (grid[0][0] < threshold || grid[m - 1][n - 1] < threshold)
                return false;
            
            Span<bool> visited = stackalloc bool[m * n];
            Span<int> queue = stackalloc int[m * n];
            
            int head = 0, tail = 0;
            queue[tail++] = 0;
            visited[0] = true;
            
            while (head < tail)
            {
                var idx = queue[head++];
                var row = idx / n;
                var col = idx % n;
                
                if (idx == m * n - 1)
                    return true;
                
                // Check 4 directions
                if (row > 0)
                {
                    var newIdx = idx - n;
                    if (!visited[newIdx] && grid[row - 1][col] >= threshold)
                    {
                        visited[newIdx] = true;
                        queue[tail++] = newIdx;
                    }
                }
                
                if (row < m - 1)
                {
                    var newIdx = idx + n;
                    if (!visited[newIdx] && grid[row + 1][col] >= threshold)
                    {
                        visited[newIdx] = true;
                        queue[tail++] = newIdx;
                    }
                }
                
                if (col > 0)
                {
                    var newIdx = idx - 1;
                    if (!visited[newIdx] && grid[row][col - 1] >= threshold)
                    {
                        visited[newIdx] = true;
                        queue[tail++] = newIdx;
                    }
                }
                
                if (col < n - 1)
                {
                    var newIdx = idx + 1;
                    if (!visited[newIdx] && grid[row][col + 1] >= threshold)
                    {
                        visited[newIdx] = true;
                        queue[tail++] = newIdx;
                    }
                }
            }
            
            return false;
        }
    }
}