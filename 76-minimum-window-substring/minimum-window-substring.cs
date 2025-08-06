public class Solution
{
    public string MinWindow(string s, string t)
    {
        var needChars = 0;
        var resultStart = 0;
        var resultLength = int.MaxValue;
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
                if (resultLength > end - beg + 1)
                {
                    resultLength = end - beg + 1;
                    resultStart = beg;
                }

                // shrink window
                if (chars[s[beg]]++ == 0)
                    needChars += 1;
            }
        }

        return resultLength == int.MaxValue ? string.Empty : s.Substring(resultStart, resultLength);
    }
}