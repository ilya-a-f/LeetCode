public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefixDec = new int[n + 1];
        var prefixMax = new int[n + 1];
        var prefixMin = new int[n + 1];

        prefixDec[0] = 0;
        prefixMax[0] = int.MinValue;
        prefixMin[^1] = int.MaxValue;

        for (var i = 0; i < n; i++)
        {

            var prev = i != 0 ? nums[i - 1] : 0;
            var j = n - i - 1;

            prefixDec[i + 1] = prefixDec[i] + (nums[i] < prev ? 1 : 0);
            prefixMax[i + 1] = Math.Max(prefixMax[i], nums[i]);
            prefixMin[j] = Math.Min(prefixMin[j + 1], nums[j]);
        }

        for (var k = 1; k * k <= n; k++)
        {
            var kk = n / k;
            result += IsSortable(k) ? k : 0;
            result += kk != k && IsSortable(kk) ? kk : 0;
        }

        return result;

        bool IsSortable(int k)
        {
            var (div, rem) = int.DivRem(n, k);
            if (rem != 0)
                return false;

            for (var i = 0; i < div; i++)
            {
                var start = i * k;
                var end = (i + 1) * k;

                if (prefixMin[start] < prefixMax[start])
                    return false;

                var steps = prefixDec[end] - prefixDec[start + 1];
                steps += nums[start] < nums[end - 1] ? 1 : 0;

                if (steps > 1)
                    return false;
            }

            return true;
        }
    }
}