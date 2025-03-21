public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;
        var length = 0;
        char? prev = null;

        foreach (var curr in s)
        {
            length = (curr == ++prev) ? length + 1 : 1;
            result = Math.Max(result, length);
            prev = curr;
        }

        return result;
    }
}