public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var result = 0;
        var current = 0;
        char? prev = null;

        foreach (var c in s)
        {
            if (prev + 1 == (prev = c))
                current += 1;
            else
                current = 1;

            result = Math.Max(result, current);
        }

        return result;
    }
}