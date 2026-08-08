public class Solution
{
    public int[] MaximumBobPoints(int numArrows, int[] aliceArrows)
    {
        var length = aliceArrows.Length;
        var current = new int[length];
        var result = new int[length];
        var maxBobPoints = 0;
        Search(0, 0, numArrows);
        return result;

        void Search(int section, int bobPoints, int bobArrows)
        {
            if (section == length)
            {
                if (maxBobPoints < bobPoints)
                {
                    maxBobPoints = bobPoints;
                    current[0] = bobArrows;
                    current.CopyTo(result);
                }

                return;
            }

            Search(section + 1, bobPoints, bobArrows);

            if (bobArrows > aliceArrows[section])
            {
                current[section] = aliceArrows[section] + 1;
                var nextPoints = bobPoints + section;
                var nextArrows = bobArrows - current[section];
                Search(section + 1, nextPoints, nextArrows);
                current[section] = 0;
            }
        }
    }
}