public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 1;
        var length = 0;
        char? prev = null;

        foreach (var curr in s)
        {
            if (curr - prev == 1)
                result = Math.Max(result, ++length);
            else
                length = 1;

            prev = curr;
        }

        return result;
    }
}