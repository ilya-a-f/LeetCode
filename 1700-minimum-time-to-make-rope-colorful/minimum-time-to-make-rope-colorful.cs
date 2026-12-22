public class Solution
{
    public int MinCost(string colors, int[] neededTime)
    {
        int result = 0, maxTime = 0, sumTime = 0;

        for (var i = 0; i <= colors.Length; i++)
        {
            if (ColorOf(i) != ColorOf(i - 1))
            {
                result += sumTime - maxTime;
                maxTime = sumTime = 0;
            }

            if (i < colors.Length)
            {
                maxTime = Math.Max(maxTime, neededTime[i]);
                sumTime += neededTime[i];
            }
        }

        return result;

        char ColorOf(int i) =>
            i >= 0 && i < colors.Length ? colors[i] : '\0';
    }
}