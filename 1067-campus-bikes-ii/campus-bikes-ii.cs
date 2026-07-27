public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        var n = workers.Length;
        var m = bikes.Length;
        var totalMasks = 1 << n; // mask now represents assigned WORKERS (n <= m, so far fewer states)
        var dp = new int[totalMasks];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        // Precompute distances once, same as before
        var cost = new int[n][];
        for (var w = 0; w < n; w++)
        {
            cost[w] = new int[m];
            for (var b = 0; b < m; b++)
            {
                cost[w][b] = Math.Abs(workers[w][0] - bikes[b][0]) + Math.Abs(workers[w][1] - bikes[b][1]);
            }
        }

        // Outer loop: process bikes one at a time (0/1 knapsack style — each bike used at most once)
        for (var bike = 0; bike < m; bike++)
        {
            // Iterate masks high-to-low so dp[mask] read as source isn't corrupted by this same bike's updates
            for (var mask = totalMasks - 1; mask >= 0; mask--)
            {
                if (dp[mask] == int.MaxValue)
                    continue;

                // Try giving the current bike to any worker not yet assigned in mask
                for (var worker = 0; worker < n; worker++)
                {
                    if ((mask & (1 << worker)) != 0)
                        continue; // worker already has a bike

                    var newMask = mask | (1 << worker);
                    var newDist = dp[mask] + cost[worker][bike];
                    if (newDist < dp[newMask])
                        dp[newMask] = newDist;
                }
            }
        }

        return dp[totalMasks - 1]; // all n workers assigned
    }
}