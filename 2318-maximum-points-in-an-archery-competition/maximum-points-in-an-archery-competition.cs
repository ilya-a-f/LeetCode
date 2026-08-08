public class Solution
{
    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var n = aliceArrows.Length;
        var current = new int[n];
        var result = new int[n];
        var maximumPoints = 0;
        Dfs(1, 0, numArrows);
        return result;

        void Dfs(int section, int currentPoints, int remainArrows)
        {
            if (section == n || remainArrows == 0)
            {
                if (maximumPoints < currentPoints)
                {
                    maximumPoints = currentPoints;
                    current[0] = remainArrows;
                    current.CopyTo(result);
                }

                return;
            }

            var possiblePoints = (section + n - 1) * (n - section) / 2;
            if (currentPoints + possiblePoints <= maximumPoints)
                return;

            if (remainArrows > aliceArrows[section])
            {
                current[section] = aliceArrows[section] + 1;
                var nextArrows = remainArrows - current[section];
                var nextPoints = currentPoints + section;
                Dfs(section + 1, nextPoints, nextArrows);
                current[section] = 0;
            }

            Dfs(section + 1, currentPoints, remainArrows);
        }
    }
}