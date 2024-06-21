public class Solution
{
    const int modulo = 1_000_000_007;

    public int MinAbsoluteSumDiff(int[] nums1, int[] nums2)
    {
        var sum = 0L;
        for (var i = 0; i < nums1.Length; i++)
            sum += Math.Abs(nums1[i] - nums2[i]);

        var result = sum;

        Array.Sort(nums1, nums2);

        var sorted = nums1.Order().ToList();

        for (var i = 0; i < nums2.Length; i++)
        {
            var diff = sum - Math.Abs(nums1[i] - nums2[i]);

            var index = sorted.FindIndex(nums2[i]);

            //Console.WriteLine($"i={i} diff={diff} index={index}");

            if (index > 0)
            {
                var sum1 = Math.Abs(sorted[index - 1] - nums2[i]);
                result = Math.Min(result, diff + sum1);
            }

            if (index < sorted.Count)
            {
                var sum1 = Math.Abs(sorted[index] - nums2[i]);
                result = Math.Min(result, diff + sum1);
            }
        }

        return (int)(result % modulo);
    }
}

public static class Extensions
{
    public static int FindIndex(this IList<int> list, int target)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}