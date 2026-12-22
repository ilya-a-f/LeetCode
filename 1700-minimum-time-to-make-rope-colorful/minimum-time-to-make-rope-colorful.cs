public class Solution
{
    public int MinCost(string colors, int[] neededTime)
    {
        int result = 0;
        int maxTime = 0, sumTime = 0, count = 0;

        for (int i = 0; i <= colors.Length; i++)
        {
            if (Color(i) != Color(i - 1))
            {
                result += count > 1 ? (sumTime - maxTime) : 0;
                maxTime = sumTime= count = 0;
            }

            if (i < colors.Length)
            {
                maxTime = Math.Max(maxTime, neededTime[i]);
                sumTime += neededTime[i];
                count += 1;
            }
        }

        return result;

        char Color(int i) => i >= 0 && i < colors.Length ? colors[i] : '\0';
    }
}