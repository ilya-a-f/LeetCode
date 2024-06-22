public class Solution
{
    public int WaysToSplit(int[] nums)
    {
        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);

        var result = 0L;

        for (var i = 0; i < sums.Length; i++)
        {
            var from = i + 1;
            var to = sums.Length - 1;
            var jBeg = sums.BinarySearch(from, to, sum => sum - sums[i] >= sums[i]);
            var jEnd = sums.BinarySearch(from, to, sum => sum - sums[i] > sums[^1] - sum);
            result += Math.Max(0, jEnd - jBeg);
        }

        return (int)(result % 1_000_000_007);
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(
        this IList<T> list, int from, int to, Predicate<T> predicate)
    {
        var left = from;
        var right = to;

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