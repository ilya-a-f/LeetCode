public class Solution
{
    public long CountPairs(int[] nums1, int[] nums2)
    {
        var result = 0L;
        var n = nums1.Length;
        var diffs = nums1.Zip(nums2, (a, b) => a - b).Order().ToList();

        foreach (var (index, diff) in diffs.Index())
        {
            result += n - diffs.UpperBound(index + 1, -diff);
        }

        return result;
    }
}

public static class Extensions
{
    public static int UpperBound(this List<int> list, int index, int target)
    {
        var left = index;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] > target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}