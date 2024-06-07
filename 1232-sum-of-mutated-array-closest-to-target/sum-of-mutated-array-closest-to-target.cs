public class Solution
{
    public int FindBestValue(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (SumOfMutatedArray(mid) >= target)
                right = mid - 1;
            else
                left = mid + 1;
        }

        var diffL = Math.Abs(SumOfMutatedArray(left) - target);
        var diffR = Math.Abs(SumOfMutatedArray(right) - target);
        return diffL < diffR ? left : right;

        int SumOfMutatedArray(int value)
        {
            var sum = 0;

            foreach (var a in arr)
                sum += Math.Min(a, value);

            return sum;
        }
    }
}