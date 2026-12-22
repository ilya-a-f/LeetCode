public class Solution
{
    public int MinCost(string colors, int[] neededTime)
    {
        var count = 0;
        var result = 0;
        var sumTime = 0;
        var maxTime = 0;

        for (int i = 0; i <= colors.Length; i++)
        {
            if (i == 0 || i == colors.Length ||
                colors[i - 1] != colors[i])
            {
                result += count > 1 ? sumTime - maxTime : 0;
                sumTime = maxTime = 0;
                count = 0;
            }

            if (i < colors.Length)
            {
                maxTime = Math.Max(maxTime, neededTime[i]);
                sumTime += neededTime[i];
                count += 1;
            }
        }

        return result;
    }
}