public class Solution
{
    const int Modulo = 1_000_000_007;

    public int NumTilings(int n)
    {
        var dp = new (int Full, int Half)[n + 1];
        dp[0] = (Full: 1, Half: 0);

        for (var i = 1; i <= n; i++)
        {
            dp[i].Full += Full(i - 1);
            dp[i].Full %= Modulo;
            dp[i].Full += Full(i - 2);
            dp[i].Full %= Modulo;
            dp[i].Full += Half(i - 2) * 2 % Modulo;
            dp[i].Full %= Modulo;

            dp[i].Half += Full(i - 1);
            dp[i].Half %= Modulo;
            dp[i].Half += Half(i - 1);
            dp[i].Half %= Modulo;
        }

        return dp[n].Full;

        int Full(int index) => index >= 0 ? dp[index].Full : 0;
        int Half(int index) => index >= 0 ? dp[index].Half : 0;
    }
}