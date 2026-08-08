public class Solution
{
    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var n = aliceArrows.Length;
        var maximumBobPoints = 0;
        var current = new int[n];
        var result = new int[n];
        Search(1, 0, numArrows);
        return result;

        void Search(int section, int bobPoints, int bobArrows)
        {
            var additionalPoints = (section + n - 1) * (n - section) / 2;
            if (bobPoints + additionalPoints <= maximumBobPoints)
                return;

            if (section == n || bobArrows == 0)
            {
                if (maximumBobPoints >= bobPoints)
                    return;

                maximumBobPoints = bobPoints;
                current[0] = bobArrows;
                current.CopyTo(result);
                return;
            }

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