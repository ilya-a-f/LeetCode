public class Solution
{
    public int MinCost(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        const int MAXV = 1024; // grid values are 0..1023 (10 bits), so every XOR result also fits in [0, 1023]
        var costs = new bool[n][]; // replaced HashSet<int> with fixed-size bool bitmaps to remove hashing/boxing overhead

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            var curr = grid[r][c];
            var top  = r > 0 ? costs[c]     : null; // previous row's reachable-value bitmap, captured before overwrite
            var left = c > 0 ? costs[c - 1] : null; // current row's left-neighbor bitmap (already updated this row)
            var cell = new bool[MAXV];               // reachable XOR values for (r, c), O(1) indexed instead of hashed

            if (r == 0 && c == 0)
            {
                cell[curr] = true;
            }
            else
            {
                if (left != null)
                    for (var v = 0; v < MAXV; v++)
                        if (left[v]) cell[v ^ curr] = true; // O(1) array write instead of HashSet.Add (no hash/bucket lookup)

                if (top != null)
                    for (var v = 0; v < MAXV; v++)
                        if (top[v]) cell[v ^ curr] = true; // same propagation from top, cache-friendly sequential scan
            }

            costs[c] = cell;
        }

        var last = costs[n - 1];
        for (var v = 0; v < MAXV; v++)
            if (last[v])
                return v; // ascending scan guarantees first true bit is the minimum reachable XOR

        return -1; // unreachable for valid input (m,n >= 1)
    }
}