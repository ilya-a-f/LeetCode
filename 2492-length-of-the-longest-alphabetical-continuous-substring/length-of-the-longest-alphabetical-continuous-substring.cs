public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 1;
        var length = 0;
        char? prev = null;

        foreach (var curr in s)
        {
            length = (curr - prev == 1) ? length + 1 : 1;
            result = Math.Max(result, length);
            prev = curr;
        }

        return result;
    }
}