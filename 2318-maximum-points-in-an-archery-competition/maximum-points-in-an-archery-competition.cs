public class Solution
{
    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var maxBobPoints = 0;
        var n = aliceArrows.Length;
        var current = new int[n];
        var result = new int[n];
        Search(1, 0, numArrows);
        return result;

        void Search(int section, int bobPoints, int bobArrows)
        {
            if (section == n || bobArrows == 0)
            {
                if (maxBobPoints >= bobPoints)
                    return;

                maxBobPoints = bobPoints;
                current.CopyTo(result);
                result[0] += bobArrows;
                return;
            }

            var maxAddPoints = (section + n - 1) * (n - section) / 2;
            if (bobPoints + maxAddPoints <= maxBobPoints)
                return;

            if (bobArrows > aliceArrows[section])
            {
                current[section] = aliceArrows[section] + 1;
                var nextPoints = bobPoints + section;
                var nextArrows = bobArrows - current[section];
                Search(section + 1, nextPoints, nextArrows);
                current[section] = 0;
            }

            Search(section + 1, bobPoints, bobArrows);
        }
    }
}