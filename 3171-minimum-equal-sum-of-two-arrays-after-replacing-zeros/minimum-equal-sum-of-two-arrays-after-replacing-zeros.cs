public class Solution
{
    public long MinSum(int[] nums1, int[] nums2)
    {
        var (sum1, zero1) = Process(nums1);
        var (sum2, zero2) = Process(nums2);

        return (sum1 - sum2) switch
        {
            < 0 when zero1 => sum2,
            > 0 when zero2 => sum1,
            0 => sum1,
            _ => -1,
        };

        (long sum, bool hasZero) Process(int[] nums)
        {
            var sum = 0L;
            var hasZero = false;

            foreach (var num in nums)
            {
                hasZero |= num == 0;

                if (num == 0)
                {
                    sum += 1;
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