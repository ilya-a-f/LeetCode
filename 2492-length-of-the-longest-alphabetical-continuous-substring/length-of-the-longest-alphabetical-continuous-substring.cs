public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;
        var current = 0;
        char? prev = null;

        foreach (var c in s)
        {
            current = c == prev + 1 ? current + 1 : 1;
            result = Math.Max(result, current);
            prev = c;
        }

        return result;
    }
}