public class Solution
{
    public long CountValidSubstrings(string s)
    {
        var result = 0L;
        var indexA = -1;
        var indexAB = -1;
        var indexABC = -1;

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == 'a')
                indexA = i;

            if (s[i] == 'b')
                indexAB = indexA;

            if (s[i] == 'c')
                indexABC = indexAB;

            result += i - indexABC;
        }

        return result;
    }
}