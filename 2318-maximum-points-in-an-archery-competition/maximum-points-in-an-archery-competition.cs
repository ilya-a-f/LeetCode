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
            if (section == n || bobArrows == 0)
            {
                if (maximumBobPoints >= bobPoints)
                    return;

                maximumBobPoints = bobPoints;
                current.CopyTo(result);
                result[0] += bobArrows;
                return;
            }

            var maxAddPoints = (section + n - 1) * (n - section) / 2;
            if (bobPoints + maxAddPoints <= maximumBobPoints)
                return;

            if (bobArrows > aliceArrows[section])
            {
                current[section] = aliceArrows[section] + 1;
                var arrows = bobArrows - current[section];
                var points = bobPoints + section;
                Search(section + 1, points, arrows);
                current[section] = 0;
            }

            Search(section + 1, bobPoints, bobArrows);
        }
    }
}