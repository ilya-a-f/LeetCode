public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefixDec = new int[n + 1];
        var prefixMax = new int[n + 1];
        var suffixMin = new int[n + 1];

        suffixMin[^1] = int.MaxValue;
        prefixMax[0] = int.MinValue;
        prefixDec[0] = 0;

        for (int i = 0, j = n - 1; i < n; i++, j--)
        {
            prefixMax[i + 1] = Math.Max(prefixMax[i], nums[i]);
            suffixMin[j] = Math.Min(suffixMin[j + 1], nums[j]);

            var dec = i > 0 && nums[i - 1] > nums[i] ? 1 : 0;
            prefixDec[i + 1] = prefixDec[i] + dec;
        }

        for (var k = 1; k * k <= n; k++)
        {
            if (n % k == 0)
            {
                var kk = n / k;
                result += IsSortable(k) ? k : 0;
                result += kk != k && IsSortable(kk) ? kk : 0;
            }
        }

        return result;

        bool IsSortable(int k)
        {
            for (var i = 0; i < nums.Length; i += k)
            {
                var decs = prefixDec[i + k] - prefixDec[i + 1];
                decs += nums[i] < nums[i + k - 1] ? 1 : 0;

                if (prefixMax[i] > suffixMin[i] || decs > 1)
                    return false;
            }

            return true;
        }
    }
}