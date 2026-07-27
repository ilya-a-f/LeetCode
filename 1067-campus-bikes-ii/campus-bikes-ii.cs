public class Solution
{
    public int AssignBikes(int[][] workers, int[][] bikes)
    {
        var m = bikes.Length;
        var n = workers.Length;
        var totalMasks = 1 << m;
        var result = int.MaxValue;
        var dp = new int[totalMasks];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var worker = int.PopCount(mask) - 1;
            if (worker >= n)
                continue;

            for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
            {
                var bike = int.TrailingZeroCount(tmp);
                var prev = mask ^ (1 << bike);
                var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                dp[mask] = Math.Min(dp[mask], dp[prev] + distX + distY);
            }

            if (int.PopCount(mask) == n)
                result = Math.Min(dp[mask], result);
        }

        return result;
    }
}