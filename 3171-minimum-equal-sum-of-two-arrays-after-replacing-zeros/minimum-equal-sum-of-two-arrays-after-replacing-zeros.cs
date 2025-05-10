public class Solution
{
    public long MinSum(int[] nums1, int[] nums2)
    {
        var (sum1, zero1) = Process(nums1);
        var (sum2, zero2) = Process(nums2);

        if (sum1 < sum2)
            return zero1 ? sum2 : -1;

        if (sum1 > sum2)
            return zero2 ? sum1 : -1;

        return sum1;

        (long sum, bool zero) Process(int[] nums)
        {
            var sum = 0L;
            var zero = false;

            foreach (var num in nums)
            {
                if (num == 0)
                {
                    sum += 1;
                    zero = true;
                }
                else
                {
                    sum += num;
                }
            }

            return (sum, zero);
        }
    }
}