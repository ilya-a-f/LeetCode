public class Solution
{
    public long MinSum(int[] nums1, int[] nums2)
    {
        Process(nums1, out var sum1, out var zero1);
        Process(nums2, out var sum2, out var zero2);

        return (sum1 - sum2) switch
        {
            < 0 when zero1 => sum2,
            > 0 when zero2 => sum1,
            0 => sum1,
            _ => -1,
        };

        (long sum, bool hasZero) Process(int[] nums, out long sum, out bool hasZero)
        {
            sum = 0L;
            hasZero = false;

            foreach (var num in nums)
            {
                if (num == 0)
                {
                    sum += 1;
                    hasZero = true;
                }
                else
                {
                    sum += num;
                }
            }

            return (sum, hasZero);
        }
    }
}