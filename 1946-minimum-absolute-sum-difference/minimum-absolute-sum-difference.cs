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

        for (var i = 0; i < nums2.Length; i++)
        {
            var index = nums1.FindIndex(nums2[i]);

            if (index > 0)
            {
                var newSum = sum;
                newSum -= Math.Abs(nums1[i] - nums2[i]);
                newSum += Math.Abs(nums1[index - 1] - nums2[i]);
                result = Math.Min(result, newSum);
            }

            if (index < nums1.Length)
            {
                var newSum = sum;
                newSum -= Math.Abs(nums1[i] - nums2[i]);
                newSum += Math.Abs(nums1[index] - nums2[i]);
                result = Math.Min(result, newSum);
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