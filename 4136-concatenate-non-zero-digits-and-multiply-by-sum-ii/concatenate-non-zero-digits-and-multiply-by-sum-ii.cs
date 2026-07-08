public class Solution
{
    const int Modulus = 1_000_000_007;

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        var n = s.Length;
        var digitNums = new int[n + 1];
        var digitSums = new int[n + 1];
        var digitCons = new long[n + 1];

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
            var pow = ModPow(10, nums);
            var x = (int)((digitCons[r + 1] - 1L * digitCons[l] * pow) % Modulus);
            x = (x + Modulus) % Modulus;
            var sum = digitSums[r + 1] - digitSums[l];
            result[i] = (int)(1L * x * sum % Modulus);
        }

        return result;
    }

    public static int ModPow(long value, int power)
    {
        var result = 1L;

        while (power > 0)
        {
            if((power & 1) == 1)
            {
                result *= value;
                result %= Modulus;
            }

            power >>= 1;
            value *= value;
            value %= Modulus;
        }

        return (int)result;
    }
}