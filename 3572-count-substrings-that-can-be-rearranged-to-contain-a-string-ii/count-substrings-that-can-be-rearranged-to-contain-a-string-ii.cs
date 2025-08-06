public class Solution
{
    public long ValidSubstringCount(string word1, string word2)
    {
        var result = 0L;
        var needChars = 0;
        Span<int> chars = stackalloc int['z' + 1];

        foreach (var c in word2)
        {
            if (chars[c]++ == 0)
                needChars += 1;
        }

        for (int beg = 0, end = 0; end < word1.Length; end++)
        {
            // expand window
            if (--chars[word1[end]] == 0)
                needChars -= 1;

            for (; needChars == 0; beg++)
            {
                result += word1.Length - end;

                // shrink window
                if (chars[word1[beg]]++ == 0)
                    needChars += 1;
            }
        }

        return result;
    }
}