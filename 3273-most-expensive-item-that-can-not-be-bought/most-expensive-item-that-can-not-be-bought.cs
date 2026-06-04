public class Solution
{
    public int MostExpensiveItem(int primeOne, int primeTwo)
    {
        var n = primeOne * primeTwo;
        var dp = new BitArray(n);
        var result = 0;

        dp[primeOne] = true;
        dp[primeTwo] = true;

        for (var i = 0; i < n; i++)
        {
            if (!dp[i])
                result = Math.Max(i, result);

            if (dp[i] && i + primeOne < n)
                dp[i + primeOne] = true;

            if (dp[i] && i + primeTwo < n)
                dp[i + primeTwo] = true;
        }

        return result;
    }
}