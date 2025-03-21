public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;

        for (int i = 0, start = 0; i < s.Length; i++)
        {
            if (s[i] != s[start] + i - start)
                start = i;
            
            result = Math.Max(result, i - start + 1);
        }

        return result;
    }
}