public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;
        var length = 0;
        char? p = null;

        foreach (var c in s)
        {
            length = p + 1 == c ? length + 1 : 1;
            result = Math.Max(result, length);
            p = c;
        }

        return result;
    }
}