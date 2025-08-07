public class Solution
{
    public bool CanReach(string s, int minJump, int maxJump)
    {
        if (s[^1] != '0')
            return false;

        var counter = 0;
        var dp = new int[s.Length];
        dp[0] = 1;
        dp[1] = -1;

        for (var i = 0; i < s.Length; i++)
        {
            counter += dp[i];

            if (s[i] != '0' || counter == 0)
                continue;

            if (i + minJump < dp.Length)
                dp[i + minJump] += 1;

            if (i + maxJump + 1 < dp.Length)
                dp[i + maxJump + 1] -= 1;
        }

        return counter > 0;
    }
}