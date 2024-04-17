public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        Array.Sort(arr1);
        Array.Sort(arr2);

        var result = 0;
        foreach (var n in arr1)
            if (IsDistant(arr2, d, n))
                result += 1;

        return result;
    }

    public bool IsDistant(int[] arr, int d, int n)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= n)
                right = mid;
            else
                left = mid + 1;
        }

        var isCloseL = left != 0 && Math.Abs(n - arr[left - 1]) <= d;
        var isCloseR = left != arr.Length && Math.Abs(n - arr[left]) <= d;
        return !isCloseL && !isCloseR;
    }
}