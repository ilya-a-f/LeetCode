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
            var popCount = int.PopCount(mask);
            if (int.PopCount(mask) > n)
                continue;

            for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
            {
                var bike = int.TrailingZeroCount(tmp);
                var prevMask = mask ^ (1 << bike);
                var worker = popCount - 1;

                var distX = Math.Abs(workers[worker][0] - bikes[bike][0]);
                var distY = Math.Abs(workers[worker][1] - bikes[bike][1]);
                dp[mask] = Math.Min(dp[mask], dp[prevMask] + distX + distY);
            }

            if (popCount == n)
                result = Math.Min(dp[mask], result);
        }

        return result;
    }
}