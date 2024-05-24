public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var right = arr.Length - 1;

        while (right > 0 && arr[right - 1] <= arr[right])
            right -= 1;

        var result = right;

        //Console.WriteLine(right);

        for (var i = 0; i < right && (i == 0 || arr[i - 1] <= arr[i]); i++)
        {
            var index = BinarySearch(arr, right, num => num >= arr[i]);
            //Console.WriteLine($"i={i} index={index} length={index - i}");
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