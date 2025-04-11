public class Solution
{
    public bool HasSpecialSubstring(string s, int k)
    {
        var length = 0;
        char? prev = null;

        foreach (var c in s)
        {
            if (c == prev)
                length += 1;
            else if (length != k)
                length = 1;
            else
                return true;

            prev = c;
        }

        return length == k;
    }
}