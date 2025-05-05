public class Solution
{
    const int Modulo = 1_000_000_007;
    record struct Entry(int Full, int Half);

    public int NumTilings(int n)
    {
        var dp = new Entry[n + 1];
        dp[0] = new Entry(1, 0);

        for (var i = 1; i <= n; i++)
        {
            dp[i].Full += dp.ElementAtOrDefault(i - 1).Full;
            dp[i].Full += dp.ElementAtOrDefault(i - 2).Full;
            dp[i].Full %= Modulo;
            dp[i].Full += dp.ElementAtOrDefault(i - 2).Half * 2 % Modulo;
            dp[i].Full %= Modulo;

            dp[i].Half += dp.ElementAtOrDefault(i - 1).Full;
            dp[i].Half %= Modulo;
            dp[i].Half += dp.ElementAtOrDefault(i - 1).Half;
            dp[i].Half %= Modulo;
        }

        return dp[n].Full;
    }
}