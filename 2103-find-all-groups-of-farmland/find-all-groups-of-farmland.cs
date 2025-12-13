public class Solution
{
    public int[][] FindFarmland(int[][] land)
    {
        var m = land.Length;
        var n = land[0].Length;
        var visited = new bool[m, n];
        var result = new List<int[]>();

        for (var r1 = 0; r1 < m; r1++)
        for (var c1 = 0; c1 < n; c1++)
        {
            if (land[r1][c1] == 1 && !visited[r1, c1])
            {
                var (r2, c2) = (r1, c1);
                for (; r2 + 1 < m && land[r2 + 1][c2] == 1; r2++);
                for (; c2 + 1 < n && land[r2][c2 + 1] == 1; c2++);
                result.Add([r1, c1, r2, c2]);

                for (var i = r1; i <= r2; i++)
                for (var j = c1; j <= c2; j++)
                    visited[i, j] = true;
            }
        }

        return result.ToArray();
    }
}