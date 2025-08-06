public class Solution
{
    public string MinWindow(string s, string t)
    {
        var needChars = 0;
        var resultBeg = 0;
        var resultEnd = int.MaxValue;
        Span<int> chars = stackalloc int['z' + 1];

        foreach (var c in t)
        {
            if (chars[c]++ == 0)
                needChars += 1;
        }

        for (int beg = 0, end = 0; beg < s.Length; beg++)
        {
            for (; needChars > 0 && end < s.Length; end++)
            {
                // expand window
                if (--chars[s[end]] == 0)
                    needChars -= 1;
            }

            if (needChars == 0 && end - beg < resultEnd - resultBeg)
                (resultEnd, resultBeg) = (end, beg);

            // shrink window
            if (chars[s[beg]]++ == 0)
                needChars += 1;
        }

        return resultEnd == int.MaxValue ? string.Empty : s[resultBeg..resultEnd];
    }
}