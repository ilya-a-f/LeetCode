public class Solution
{
    public long ValidSubstringCount(string word1, string word2)
    {
        var needMatch = 0;
        var freq = new int['z' + 1];
        foreach (var c in word2)
        {
            if (freq[c]++ == 0)
                needMatch += 1;
        }
        
        var matched = 0;
        var result = 0L;
        var chars = new int['z' + 1];

        for (int beg = 0, end = 0; beg < word1.Length; beg++)
        {
            while (matched < needMatch && end < word1.Length)
            {
                var c = word1[end];
                if (++chars[c] == freq[c])
                    matched += 1;

                end += 1;
            }

            if (matched == needMatch)
            {
                result += word1.Length - end + 1;
            }

            var d = word1[beg];
            if (chars[d]-- == freq[d])
                matched -= 1;
        }

        return result;
    }
}