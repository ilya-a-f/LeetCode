public class Solution
{
    public long ValidSubstringCount(string word1, string word2)
    {
        var result = 0L;
        var (haveChars, needChars) = (0, 0);
        Span<int> chars = stackalloc int['z' + 1];

        foreach (var c in word2)
            if (chars[c]++ == 0)
                needChars += 1;

        for (int beg = 0, end = 0; beg < word1.Length; beg++)
        {
            // expand window
            for (; haveChars < needChars && end < word1.Length; end++)
            {
                if (--chars[word1[end]] == 0)
                    haveChars += 1;
            }

            // build result
            if (haveChars == needChars)
            {
                result += word1.Length - end + 1;
            }

            // shrink window
            {
                if (chars[word1[beg]]++ == 0)
                    haveChars -= 1;
            }
        }

        return result;
    }
}