public class Solution
{
    const int Modulus = 1_000_000_007;

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        var n = s.Length;
        var digitSums = new int[n + 1];
        var digitCons = new int[n + 1];
        var digitNums = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var digit = s[i] - '0';
            digitSums[i + 1] = digitSums[i];
            digitCons[i + 1] = digitCons[i];
            digitNums[i + 1] = digitNums[i];

            if (digit == 0)
                continue;

            digitNums[i + 1] = digitNums[i + 1] + 1;
            digitCons[i + 1] = (int)((digitCons[i + 1] * 10L + digit) % Modulus);
            digitSums[i + 1] = (int)((digitSums[i + 1] + digit) % Modulus);
        }

        //Console.WriteLine(string.Join(",", digitCons));
        //Console.WriteLine(string.Join(",", digitSums));
        //Console.WriteLine(string.Join(",", digitNums));
        Console.WriteLine();

        var result = Array.ConvertAll(queries, query =>
        {
            var l = query[0];
            var r = query[1];

            //Console.WriteLine($"l={l} r={r}");
            var nums = digitNums[r + 1] - digitNums[l];
            //Console.WriteLine($"nums={nums}");
            var pow = (int)BigInteger.ModPow(10, nums, Modulus);
            //Console.WriteLine($"{digitCons[r + 1]} : {digitCons[l]} pow={pow}");
            var x = (int)((digitCons[r + 1] - 1L * digitCons[l] * pow % Modulus) % Modulus);
            x = (x + Modulus) % Modulus;
            var sum = digitSums[r + 1] - digitSums[l];
            //Console.WriteLine($"x={x} sum={sum}");
            var answer = (int)(1L * x * sum % Modulus);
            //Console.WriteLine($"answer={answer}\n");
            return answer;
        });

        return result;
    }
}