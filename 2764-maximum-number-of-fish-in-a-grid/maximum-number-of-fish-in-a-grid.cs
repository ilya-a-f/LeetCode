public class Solution
{
    public int FindMaxFish(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] > 0 && !visited[i, j])
            {
                var fish = GetFish(i, j);
                result = Math.Max(result, fish);
            }
        }

        return result;

        int GetFish(int r, int c)
        {
            if (r < 0 || r >= m ||
                c < 0 || c >= n ||
                grid[r][c] == 0 ||
                visited[r, c])
                return 0;

            visited[r, c] = true;
            var fish = grid[r][c];
            fish += GetFish(r - 1, c);
            fish += GetFish(r + 1, c);
            fish += GetFish(r, c - 1);
            fish += GetFish(r, c + 1);
            return fish;
        }
    }
}