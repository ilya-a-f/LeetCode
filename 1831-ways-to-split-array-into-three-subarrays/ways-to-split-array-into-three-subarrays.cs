public class Solution
{
    public int WaysToSplit(int[] nums)
    {
        var sum = 0;
        var sums = Array.ConvertAll(nums, num => sum += num);
        var result = 0L;

        for (var i = 0; i < sums.Length; i++)
        {
            var min = i + 1;
            var max = sums.Length - 1;
            var beg = BinarySearch(sums, min, max, 2 * sums[i]);
            var end = BinarySearch(sums, beg, max, (sums[^1] + sums[i]) / 2 + 1);
            result += end - beg;
        }

        return (int)(result % 1_000_000_007);
    }

    public int BinarySearch(int[] arr, int min, int max, int target)
    {
        while (min < max)
        {
            var mid = min + (max - min) / 2;

            if (arr[mid] < target)
                min = mid + 1;
            else
                max = mid;
        }

        return min;
    }
}