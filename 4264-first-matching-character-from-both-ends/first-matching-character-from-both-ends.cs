public class Solution
{
    public int FirstMatchingIndex(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        for (; left <= right; left++, right--)
            if (s[left] == s[right])
                return left;

        return -1;
    }
}