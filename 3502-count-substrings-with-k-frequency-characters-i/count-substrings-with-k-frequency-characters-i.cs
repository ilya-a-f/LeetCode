public class Solution
{
    public int NumberOfSubstrings(string s, int k)
    {
        var result = 0;
        var charsAtLeastK = 0;
        Span<int> chars = stackalloc int['z' + 1];

        for (int beg = 0, end = 0; beg < s.Length; beg++)
        {
            for (; charsAtLeastK == 0 && end < s.Length; end++)
                if (++chars[s[end]] == k)
                    charsAtLeastK += 1;
            
            if (charsAtLeastK > 0)
                result += s.Length - end + 1;
            
            if (chars[s[beg]]-- == k)
                charsAtLeastK -= 1;
        }

        return result;
    }
}