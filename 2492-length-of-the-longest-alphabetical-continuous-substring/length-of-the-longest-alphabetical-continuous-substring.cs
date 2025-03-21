public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;
        var length = 0;
        char? prev = null;

        foreach (var curr in s)
        {
            if (curr - prev == 1)
                length += 1;
            else
                length = 1;

            prev = curr;
            result = Math.Max(result, length);
        }

        return result;
    }
}