public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var left = 1;
        while (left < arr.Length && arr[left - 1] <= arr[left])
            left += 1;

        var right = arr.Length - 1;
        while (right > 0 && arr[right - 1] <= arr[right])
            right -= 1;

        if (left == arr.Length)
            return 0;

        var result = right;

        for (var i = 0; i < left; i++)
        {
            var index = FindIndex(arr, right, arr[i]);
            result = Math.Min(result, index - i - 1);
        }

        return result;
    }

    public int FindIndex(int[] arr, int start, int target)
    {
        var left = start;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}