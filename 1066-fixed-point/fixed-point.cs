public class Solution
{
    public int FixedPoint(int[] arr)
    {
        var left = 0;
        var right = arr.Length;
        var result = -1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] == mid)
                result = right = mid;
            else if (arr[mid] < mid)
                left = mid + 1;
            else // arr[mid] > mid
                right = mid;
        }

        return result;
    }
}