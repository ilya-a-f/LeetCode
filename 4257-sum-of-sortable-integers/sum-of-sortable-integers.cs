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
        prefixMax[0]  = int.MinValue;
        prefixDec[0]  = 0;

        for (int i = 0, j = n - 1; i < n; i++, j--)
        {
            suffixMin[j] = Math.Min(suffixMin[j + 1], nums[j]);
            prefixMax[i + 1] = Math.Max(prefixMax[i], nums[i]);

            var dec = (i > 0 && nums[i - 1] > nums[i]) ? 1 : 0;
            prefixDec[i + 1] = prefixDec[i] + dec;
        }

        for (var k = 1; k * k <= n; k++)
        {
            var (div, rem) = int.DivRem(n, k);

            if (rem == 0 && IsSortable(k))
                result += k;

            if (rem == 0 && k != div && IsSortable(div))
                result += div;
        }

        return result;

        bool IsSortable(int k)
        {
            for (var i = 0; i < nums.Length; i += k)
            {
                var decs = prefixDec[i + k] - prefixDec[i + 1];

                if (nums[i] < nums[i + k - 1])
                    decs += 1;

                if (decs > 1 || prefixMax[i] > suffixMin[i])
                    return false;
            }

            return true;
        }
    }
}