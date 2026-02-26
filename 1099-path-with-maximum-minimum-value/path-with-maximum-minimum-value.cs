public class Solution
{
    public int MaximumMinimumPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        
        // Max heap using negative priorities
        var pq = new PriorityQueue<(int row, int col), int>();
        var visited = new bool[m, n];
        var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
        
        pq.Enqueue((0, 0), -grid[0][0]);
        
        while (pq.Count > 0)
        {
            pq.TryDequeue(out var cell, out var negScore);
            var (row, col) = cell;
            var score = -negScore;
            
            if (visited[row, col])
                continue;
                
            visited[row, col] = true;
            
            // Early termination - critical optimization
            if (row == m - 1 && col == n - 1)
                return score;
            
            foreach (var (dr, dc) in directions)
            {
                var newRow = row + dr;
                var newCol = col + dc;
                
                if (newRow >= 0 && newRow < m && 
                    newCol >= 0 && newCol < n && 
                    !visited[newRow, newCol])
                {
                    var newScore = Math.Min(score, grid[newRow][newCol]);
                    pq.Enqueue((newRow, newCol), -newScore);
                }
            }
        }
        
        return -1;
    }
}