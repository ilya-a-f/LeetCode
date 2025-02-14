public class Solution
{
    public long CountPairs(int[] nums1, int[] nums2)
    {
        var result = 0L;
        var n = nums1.Length;
        var diff = new int[n];

        for (var i = 0; i < n; i++)
            diff[i] = nums1[i] - nums2[i];

        Array.Sort(diff);

        for (var i = 0; i < n; i++)
            result += n - diff.UpperBound(-diff[i], from: i + 1);

        return result;
    }
}

public static class Extensions
{
    public static int UpperBound(this IList<int> list, int target, int from = 0)
    {
        var left = from;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] <= target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}