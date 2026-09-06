public class Solution
{
    public int CountRotations(string s, int k)
    {
        var count = 0;

        for (var i = 0; i < s.Length; i++)
            count += GetScore(s[i..] + s[..i]) == k ? 1 : 0;

        return count;

        int GetScore(string s)
        {
            var score = 0;

            for (var i = 1; i < s.Length; i++)
                score += s[i] == s[i - 1] ? 1 : 0;

            return score;
        }
    }
}