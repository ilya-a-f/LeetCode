public class Solution
{
    public int MinAbsoluteSumDiff(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1, nums2);

        var bestDiff = 0L;
        var totalSum = 0L;

        foreach (var (num1, num2) in nums1.Zip(nums2))
        {
            var index = nums1.FindIndex(num2);
            var original = Math.Abs(num1 - num2);
            totalSum += original;

            if (index > 0)
            {
                var replaced = Math.Abs(nums1[index - 1] - num2);
                bestDiff = Math.Min(bestDiff, replaced - original);
            }

            if (index < nums1.Length)
            {
                var replaced = Math.Abs(nums1[index] - num2);
                bestDiff = Math.Min(bestDiff, replaced - original);
            }
        }

        return (int)((totalSum + bestDiff) % 1_000_000_007);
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