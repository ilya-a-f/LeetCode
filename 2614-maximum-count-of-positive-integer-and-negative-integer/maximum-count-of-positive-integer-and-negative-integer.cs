public class Solution
{
    public int MaximumCount(int[] nums)
    {
        var upperBound = nums.BinarySearch(num => num > 0);
        var lowerBound = nums.BinarySearch(num => num >= 0);
        return Math.Max(lowerBound, nums.Length - upperBound);
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this T[] arr, Predicate<T> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(arr[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}