public class Solution
{
    public string MinWindow(string s, string t)
    {
        var needChars = 0;
        string result = null;
        Span<int> chars = stackalloc int['z' + 1];

        foreach (var c in t)
        {
            if (chars[c]++ == 0)
                needChars += 1;
        }

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            // expand window
            if (--chars[s[end]] == 0)
                needChars -= 1;

            for (; needChars == 0; beg++)
            {
                if (result == null || result.Length > end - beg)
                    result = s[beg..(end + 1)];

                // shrink window
                if (chars[s[beg]]++ == 0)
                    needChars += 1;
            }
        }

        return result ?? string.Empty;
    }
}