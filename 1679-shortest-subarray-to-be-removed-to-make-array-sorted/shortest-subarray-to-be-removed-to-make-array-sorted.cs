public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var suffix = GetIncreasingSuffix(arr);
        var prefix = GetIncreasingPrefix(arr);
        var result = suffix;

        for (var i = 0; i < prefix && i < suffix; i++)
        {
            var index = BinarySearch(arr, suffix, num => num >= arr[i]);
            result = Math.Min(result, index - i - 1);
        }

        return result;
    }

    public int BinarySearch(int[] arr, int start, Predicate<int> predicate)
    {
        var left = start;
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

    public int GetIncreasingSuffix(int[] arr)
    {
        for (var i = arr.Length - 1; i > 0; i--)
            if (arr[i - 1] > arr[i])
                return i;

        return 0;
    }

    public int GetIncreasingPrefix(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            if (arr[i - 1] > arr[i])
                return i;

        return arr.Length;
    }
}