public class Solution
{
    const int VowelsCount = 5;

    public int CountVowelStrings(int n)
    {
        var dp = new int[n + 1, VowelsCount];

        for (var i = 0; i < VowelsCount; i++)
            dp[1, i] = 1;

        for (var i = 1; i <= n; i++)
        for (var j = 0; j < VowelsCount; j++)
        for (var k = j; k < VowelsCount; k++)
        {
            dp[i, j] += dp[i - 1, k];
        }

        var result = 0;

        for (var i = 0; i < VowelsCount; i++)
            result += dp[n, i];

        return result;
    }
}