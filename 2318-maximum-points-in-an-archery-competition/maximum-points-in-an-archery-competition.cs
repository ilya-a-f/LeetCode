public class Solution
{
    record struct State(int Points, int LeftArrows);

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
            var section = int.TrailingZeroCount(mask);
            var needArrows = aliceArrows[section] + 1;
            var prevState = dp[mask ^ 1 << section];

            if (prevState.LeftArrows >= needArrows)
            {
                var curBobPoints = prevState.Points + section;
                var leftArrows = prevState.LeftArrows - needArrows;
                dp[mask] = new (curBobPoints, leftArrows);

                if (maxBobPoints < curBobPoints)
                {
                    maxBobPoints = curBobPoints;
                    winningMask = mask;
                }
            }
        }

        return BuildResult(winningMask);

        int[] BuildResult(int winningMask)
        {
            var bobArrows = numArrows;
            var result = new int[length];

            while (winningMask > 0)
            {
                var section = int.TrailingZeroCount(winningMask);
                result[section] = aliceArrows[section] + 1;
                bobArrows -= result[section];
                winningMask ^= 1 << section;
            }

            result[0] += bobArrows;
            return result;
        }
    }
}