public class Solution
{
    record struct State(int Points, int LeftArrows);

    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var length = aliceArrows.Length;
        var totalStates = 1 << length;
        var maxBobPoints = 0;
        var winningMask = 0;

        for (var mask = 0; mask < totalStates; mask++)
        {
            var (curBobPoints, leftArrows) = GetState(mask);

            if (maxBobPoints < curBobPoints && leftArrows >= 0)
            {
                maxBobPoints = curBobPoints;
                winningMask = mask;
            }
        }

        return BuildResult(winningMask);

        (int Points, int LeftArrows) GetState(int mask)
        {
            var bobArrows = numArrows;
            var points = 0;

            while (mask > 0)
            {
                var section = int.TrailingZeroCount(mask);
                bobArrows -= aliceArrows[section] + 1;
                points += section;
                mask ^= 1 << section;
            }

            return (points, bobArrows);
        }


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