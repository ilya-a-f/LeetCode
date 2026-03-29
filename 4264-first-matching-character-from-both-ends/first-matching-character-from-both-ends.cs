public class Solution
{
    public int FirstMatchingIndex(string s)
    {
        var n = s.Length;

        for (var i = 0; i < (n + 1) / 2; i++)
        {
            if (s[i] == s[n - i - 1])
                return i;
        }

        return -1;
    }
}