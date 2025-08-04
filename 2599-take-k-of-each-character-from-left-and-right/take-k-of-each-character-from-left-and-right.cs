public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var chars = new int[3];
        Array.Fill(chars, -k);
        var maxLength = 0;

        foreach (var c in s)
            chars[c - 'a'] += 1;
        
        if (AnyNegative())
            return -1;

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            chars[s[end] - 'a'] -= 1;

            while (AnyNegative())
                chars[s[beg++] - 'a'] += 1;

            maxLength = Math.Max(maxLength, end - beg + 1);
        }

        return s.Length - maxLength;

        bool AnyNegative() => chars[0] < 0 || chars[1] < 0 || chars[2] < 0;
    }
}