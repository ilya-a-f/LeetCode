public class Solution 
{
    public long NumberOfSubstrings(string s, int k)
    {
        var result = 0L;
        var haveAtLeastK = false;
        Span<int> chars = stackalloc int['z' + 1];

        for (int beg = 0, end = 0; beg < s.Length; beg++)
        {
            for (; !haveAtLeastK && end < s.Length; end++)
                if (++chars[s[end]] == k)
                    haveAtLeastK = true;

            if (haveAtLeastK)
                result += s.Length - end + 1;

            if (chars[s[beg]]-- == k)
                haveAtLeastK = false;
        }

        return result;        
    }
}