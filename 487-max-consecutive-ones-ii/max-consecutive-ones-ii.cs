public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        var result = 0;
        var notFlipped = 0;
        var hasFlipped = 0;

        foreach (var num in nums)
        {
            if (num == 1)
            {
                hasFlipped += 1;
                notFlipped += 1;
            }
            else
            {
                hasFlipped = notFlipped + 1;
                notFlipped = 0;
            }

            result = Math.Max(result, hasFlipped);
            result = Math.Max(result, notFlipped);
        }

        return result;
    }
}