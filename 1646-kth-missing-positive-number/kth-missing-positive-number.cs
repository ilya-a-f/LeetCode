public class Solution
{
    public int FindKthPositive(int[] arr, int k)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] - mid - 1 < k)
                left = mid + 1;
            else
                right = mid;
        }

        return left + k;
    }
}