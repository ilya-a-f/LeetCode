public class Solution
{
    const int Modulus = 1_000_000_007;

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        var n = s.Length;
        var digitNums = new int[n + 1];
        var digitSums = new int[n + 1];
        var digitCons = new int[n + 1];

        var pow10 = new long[n + 1];
        pow10[0] = 1;
        for (var i = 1; i <= n; i++)
            pow10[i] = pow10[i - 1] * 10 % Modulus;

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
            var x = (int)((digitCons[r + 1] - digitCons[l] *  pow10[nums]) % Modulus);
            x = (x + Modulus) % Modulus;
            var sum = digitSums[r + 1] - digitSums[l];
            result[i] = (int)(1L * x * sum % Modulus);
        }

        return result;
    }
}