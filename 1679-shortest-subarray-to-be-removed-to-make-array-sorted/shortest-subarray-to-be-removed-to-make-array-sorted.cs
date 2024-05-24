public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var right = arr.Length - 1;
        while (right > 0 && arr[right - 1] <= arr[right])
            right -= 1;

        if (right == 0)
            return 0;

        var result = right;

        var left = 1;
        while (left < arr.Length && arr[left - 1] <= arr[left])
            left += 1;

        var min = Enumerable.Range(0, left).Min(i => FindIndex(arr, right, arr[i]) - i - 1);
        return Math.Min(min, right);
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