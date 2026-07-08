public class Solution
{
    const int Modulus = 1_000_000_007;
    static int[] Pow10 = InitPow10(100_000);

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        var n = s.Length;
        var nums = new int[n + 1];
        var sums = new int[n + 1];
        var cons = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var digit = s[i] - '0';
            nums[i + 1] = nums[i];
            sums[i + 1] = sums[i];
            cons[i + 1] = cons[i];

            if (digit != 0)
            {
                nums[i + 1] += 1;
                sums[i + 1] += digit;

                var next = cons[i + 1] * 10L + digit;
                cons[i + 1] = (int)(next % Modulus);
            }
        }

        var result = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            var l = queries[i][0];
            var r = queries[i][1];

            var num = nums[r + 1] - nums[l];
            var sum = sums[r + 1] - sums[l];
            var con = cons[r + 1] - cons[l] * 1L * Pow10[num];
            var x = (con % Modulus + Modulus) % Modulus;
            result[i] = (int)(x * sum % Modulus);
        }

        return result;
    }

    static int[] InitPow10(int maxN)
    {
        var pow10 = new int[maxN + 1];
        pow10[0] = 1;

        for (var i = 1; i <= maxN; i++)
        {
            var next = pow10[i - 1] * 10L;
            pow10[i] = (int)(next % Modulus);
        }

        return pow10;
    }
}