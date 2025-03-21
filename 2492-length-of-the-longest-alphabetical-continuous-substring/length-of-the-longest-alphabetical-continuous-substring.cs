public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            if (s[i] != s[j] + i - j)
                j = i;

            result = Math.Max(result, i - j + 1);
        }

        return result;
    }
}