public class Solution
{
    public IList<int> FindClosestElements(int[] arr, int k, int x)
    {
        var left = 0;
        var right = arr.Length - k;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (Math.Abs(arr[mid + k] - x) >= Math.Abs(arr[mid] - x) && arr[mid + k] >= x)
                right = mid;
            else
                left = mid + 1;
        }

        return arr[left..(left + k)];
    }
}