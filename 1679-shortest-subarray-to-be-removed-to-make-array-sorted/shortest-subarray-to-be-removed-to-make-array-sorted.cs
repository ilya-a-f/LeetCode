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

        //Console.WriteLine($"left={left} right={right}");

        var result = right;
        for (var i = 0; i < left && i < right; i++)
        {
            var index = BinarySearch(arr, right, num => num >= arr[i]);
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
}