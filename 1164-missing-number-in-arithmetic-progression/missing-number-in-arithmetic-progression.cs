public class Solution
{
    public int MissingNumber(int[] arr)
    {
        var left = 0;
        var right = arr.Length;
        var diff = (arr[^1] - arr[0]) / arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] == arr[0] + mid * diff)
                left = mid + 1;
            else
                right = mid;
        }

        return arr[0] + left * diff;
    }
}