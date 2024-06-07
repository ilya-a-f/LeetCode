public class Solution
{
    public int FindBestValue(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (Check(mid))
                right = mid;
            else
                left = mid + 1;
        }

        var res1 = Math.Abs(arr.Sum(a => Math.Min(a, left)) - target);
        var res2 = Math.Abs(arr.Sum(a => Math.Min(a, left - 1)) - target);
        return res1 < res2 ? left : left - 1;

        bool Check(int value)
        {
            return arr.Sum(a => Math.Min(a, value)) >= target;
        }
    }
}