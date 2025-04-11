public class Solution
{
    public bool HasSpecialSubstring(string s, int k)
    {
        var length = 0;
        char? prev = null;

        foreach (var c in s)
        {
            if (prev == c)
                length += 1;
            else if (length == k)
                return true;
            else
                length = 1;

            prev = c;
        }

        return length == k;
    }
}