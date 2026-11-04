public class Solution
{
    public bool RemoveOnes(int[][] grid)
    {
        int n = grid[0].Length;
        int[] row0 = grid[0];                 // cache reference row to avoid repeated indexing
        foreach (var row in grid)
        {
            bool same = true, complement = true; // track both possibilities simultaneously
            for (int j = 0; j < n; j++)
            {
                if ((row[j] ^ row0[j]) != 0) same = false;       // differs from row0 at j
                else complement = false;                         // matches row0, so not a full complement
                if (!same && !complement) return false;          // early exit: row fits neither pattern
            }
        }
        return true;
    }
}