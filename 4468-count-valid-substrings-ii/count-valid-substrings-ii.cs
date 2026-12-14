public class Solution
{
    public long CountValidSubstrings(string s)
    {
        var start   = -1;
        var indexA  = -1;
        var indexAB = -1;
        var result  = 0L;

        for (var end = 0; end < s.Length; end++)
        {
            if (s[end] == 'a')
                indexA = end;

            if (s[end] == 'b' && indexA != -1)
                indexAB = indexA;

            if (s[end] == 'c')
                start = indexAB;

            result += end - start;
        }

        return result;
    }
}