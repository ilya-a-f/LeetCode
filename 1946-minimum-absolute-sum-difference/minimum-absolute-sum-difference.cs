public class Solution
{
    public int MinAbsoluteSumDiff(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1, nums2);

        var bestDiff = 0L;
        var totalSum = 0L;

        for (var i = 0; i < nums2.Length; i++)
        {
            var index = Array.BinarySearch(nums1, nums2[i]);
            var upperBound = Math.Abs(index + 1);
            var original = Math.Abs(nums1[i] - nums2[i]);
            totalSum += original;

            if (upperBound < nums1.Length)
            {
                var replaced = Math.Abs(nums1[upperBound] - nums2[i]);
                bestDiff = Math.Min(bestDiff, replaced - original);
            }

            if (upperBound > 0)
            {
                var replaced = Math.Abs(nums1[upperBound - 1] - nums2[i]);
                bestDiff = Math.Min(bestDiff, replaced - original);
            }
        }

        return (int)((totalSum + bestDiff) % 1_000_000_007);
    }
}
/*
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
*/