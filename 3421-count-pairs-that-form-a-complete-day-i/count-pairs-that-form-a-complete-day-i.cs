public class Solution
{
    public int CountCompleteDayPairs(int[] hours)
    {
        var result = 0;
        var dict = new int[25];

        foreach (var hour in hours)
        {
            result += dict[(24 - hour % 24) % 24];
            dict[hour % 24] += 1;
        }

        return result;
    }
}