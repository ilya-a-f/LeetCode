public class Solution
{
    public int FindBestValue(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (SumOfChanged(mid) > target)
                right = mid - 1;
            else
                left = mid + 1;
        }

        var diff1 = Math.Abs(SumOfChanged(left) - target);
        var diff2 = Math.Abs(SumOfChanged(right) - target);
        return diff1 < diff2 ? left : right;

        int SumOfChanged(int value)
        {
            var sum = 0;

            foreach (var a in arr)
                sum += Math.Min(a, value);

            return sum;
        }
    }
}