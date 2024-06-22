public class Solution
{
    public int WaysToSplit(int[] nums)
    {
        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);

        //Console.WriteLine(string.Join(",", sums));

        var result = 0L;

        for (var i = 0; i < sums.Length; i++)
        {
            var lSum = sums[i];
            var jBeg = sums.BinarySearch(i + 1, mSum => mSum - lSum >= lSum);
            var jEnd = sums.BinarySearch(i + 1, mSum => mSum - lSum > sums[^1] - mSum);

            //if (jBeg < sums.Length)
            {
                result += Math.Max(0, jEnd - jBeg);
                //result %= 1_000_000_007;
            }
            //Console.WriteLine($"i={i} lSum={lSum} jBeg={jBeg} jEnd={jEnd} result={result}");
        }

        return (int)(result % 1_000_000_007);
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(
        this IList<T> list, int startFrom, Predicate<T> predicate)
    {
        var left = startFrom;
        var right = list.Count - 1;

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