public class Solution
{
    public int MinCost(string colors, int[] neededTime)
    {
        var count = 0;
        var result = 0;
        var sumTime = 0;
        var maxTime = 0;

        for (int i = 0; i < colors.Length; i++)
        {
            if (i == 0 || colors[i - 1] != colors[i])
            {
                if (count > 1)
                    result += sumTime - maxTime;

                sumTime = maxTime = 0;
                count = 0;
            }

            count += 1;
            sumTime += neededTime[i];
            maxTime = Math.Max(maxTime, neededTime[i]);
        }

        if (count > 1)
            result += sumTime - maxTime;

        return result;
    }
}