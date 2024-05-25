public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var beg = 1;
        while (beg < arr.Length && arr[beg - 1] <= arr[beg])
            beg += 1;

        var end = arr.Length - 1;
        while (end > 0 && arr[end - 1] <= arr[end])
            end -= 1;

        if (end == 0 || beg == arr.Length)
            return 0;

        var index = end;
        var result = end;

        for (var i = 0; i < beg; i++)
        {
            index = FindIndex(arr, arr[i], index);
            result = Math.Min(result, index - i - 1);
        }

        return result;
    }

    public int FindIndex(int[] arr, int target, int from)
    {
        var left = from;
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