public class Solution
{
    public int WaysToSplit(int[] nums)
    {
        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);
        var result = 0L;

        for (var i = 0; i < sums.Length; i++)
        {
            var left = i + 1;
            var right = sums.Length - 1;
            var beg = sums.BinarySearch2(left, right, 2 * sums[i]);
            var end = sums.BinarySearch(left, right, s => s >= (sums[^1] + sums[i]) / 2 + 1);
            result += Math.Max(0, end - beg);
        }

        return (int)(result % 1_000_000_007);
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(
        this IList<T> list, int left, int right, Predicate<T> predicate)
    {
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

    public static int BinarySearch2(
        this IList<int> list, int left, int right, int target)
    {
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