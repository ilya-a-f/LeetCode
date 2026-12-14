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
            switch (s[end])
            {
                case 'a':
                    indexA = end;
                    break;

                case 'b':
                    indexAB = indexA;
                    break;

                case 'c':
                    start = indexAB;
                    break;
            }

            result += end - start;
        }

        return result;
    }
}