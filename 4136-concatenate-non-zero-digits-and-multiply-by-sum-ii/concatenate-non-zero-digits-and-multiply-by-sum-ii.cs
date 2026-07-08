public class Solution
{
    const int Modulus = 1_000_000_007;
    static readonly int MaxN = 100001;
    static readonly int[] pow10 = new int[MaxN];

    static Solution()
    {
        pow10[0] = 1;

        for (var i = 1; i < MaxN; i++)
        {
            pow10[i] = (int)(10L * pow10[i - 1] % Modulus);
        }
    }

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        var n = s.Length;
        var digitNums = new int[n + 1];
        var digitSums = new int[n + 1];
        var digitCons = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var digit = s[i] - '0';
            digitNums[i + 1] = digitNums[i];
            digitSums[i + 1] = digitSums[i];
            digitCons[i + 1] = digitCons[i];

            if (digit == 0)
                continue;

            digitNums[i + 1] = digitNums[i + 1] + 1;
            digitSums[i + 1] = digitSums[i + 1] + digit;
            digitCons[i + 1] = (int)((digitCons[i + 1] * 10L + digit) % Modulus);
        }

        var result = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            var l = queries[i][0];
            var r = queries[i][1];

            var nums = digitNums[r + 1] - digitNums[l];
            var pow = (long)pow10[nums];
            var x = (digitCons[r + 1] - digitCons[l] * pow + Modulus) % Modulus;
            x = (x + Modulus) % Modulus;
            var sum = digitSums[r + 1] - digitSums[l];
            result[i] = (int)(1L * x * sum % Modulus);
        }

        return result;
    }
}