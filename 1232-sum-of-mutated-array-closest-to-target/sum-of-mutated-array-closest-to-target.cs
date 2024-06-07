public class Solution
{
    public int FindBestValue(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (SumOfChangedArray(mid) >= target)
                right = mid - 1;
            else
                left = mid + 1;
        }

        var diffL = Math.Abs(SumOfChangedArray(left) - target);
        var diffR = Math.Abs(SumOfChangedArray(right) - target);
        return diffL < diffR ? left : right;

        int SumOfChangedArray(int value)
        {
            var sum = 0;

            foreach (var a in arr)
                sum += Math.Min(a, value);

            return sum;
        }
    }
}