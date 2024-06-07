public class Solution
{
    public int FindBestValue(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (SumOfChanged(mid) >= target)
                right = mid - 1;
            else
                left = mid + 1;
        }

        var res1 = Math.Abs(SumOfChanged(left) - target);
        var res2 = Math.Abs(SumOfChanged(right) - target);
        return res1 < res2 ? left : right;

        int SumOfChanged(int value) => arr.Sum(a => Math.Min(a, value));
    }
}