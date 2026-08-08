public class Solution
{
    record struct State(int Points, int Left);

    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var length = aliceArrows.Length;
        var totalStates = 1 << length;
        var dp = new State[totalStates];
        dp[0] = new (0, numArrows);
        var maxBobPoints = 0;
        var winningMask = 0;

        for (var mask = 1; mask < totalStates; mask++)
        {
            var lowest = int.TrailingZeroCount(mask);
            var needArrows = aliceArrows[lowest] + 1;
            var others = mask ^ 1 << lowest;

            if (dp[others].Left >= needArrows)
            {
                var left = dp[others].Left - needArrows;
                var points = dp[others].Points + lowest;
                dp[mask] = new (points, left);

                if (maxBobPoints >= points)
                    continue;

                maxBobPoints = points;
                winningMask = mask;
            }
        }

        return BuildResult(winningMask);

        int[] BuildResult(int winningMask)
        {
            var bobArrows = numArrows;
            var result = new int[length];

            while (winningMask > 0)
            {
                var i = int.TrailingZeroCount(winningMask);
                result[i] = aliceArrows[i] + 1;
                bobArrows -= result[i];
                winningMask ^= 1 << i;

                if (winningMask == 0)
                    result[i] += bobArrows;
            }

            return result;
        }
    }
}