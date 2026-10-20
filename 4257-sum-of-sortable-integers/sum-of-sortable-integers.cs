public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefixDec = new int[n];
        var prefixMax = new int[n];
        var suffixMin = new int[n];

        suffixMin[^1] = nums[^1];
        prefixMax[0]  = nums[0];

        for (int i = 1, j = n - 2; i < n; i++, j--)
        {
            suffixMin[j] = Math.Min(suffixMin[j + 1], nums[j]);
            prefixMax[i] = Math.Max(prefixMax[i - 1], nums[i]);

            var decrease = nums[i] < nums[i - 1] ? 1 : 0;
            prefixDec[i] = prefixDec[i - 1] + decrease;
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
                var decs = prefixDec[i + k - 1] - prefixDec[i];

                if (nums[i] < nums[i + k - 1])
                    decs += 1;

                if (decs > 1 || i > 0 && prefixMax[i - 1] > suffixMin[i])
                    return false;
            }

            return true;
        }
    }
}