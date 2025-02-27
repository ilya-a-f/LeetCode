public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        var notFlipped = 0;
        var hasFlipped = 0;

        return nums.Max(num =>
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

            return hasFlipped;
        });
    }
}