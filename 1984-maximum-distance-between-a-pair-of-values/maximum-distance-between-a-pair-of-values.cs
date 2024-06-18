public class Solution
{
    public int MaxDistance(int[] nums1, int[] nums2)
    {
        var result = 0;

        for (var i = 0; i < nums1.Length; i++)
        {
            var index = nums2.BinarySearch(startFrom: i + 1, num2 => nums1[i] > num2);
            var j = index - 1;
            result = Math.Max(result, j - i);
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(
        this IList<T> list, int startFrom, Predicate<T> predicate)
    {
        var left = startFrom;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}