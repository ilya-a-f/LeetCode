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
            switch (s[i])
            {
                case 'a':
                    indexA = i;
                    break;

                case 'b':
                    indexAB = indexA;
                    break;

                case 'c':
                    indexABC = indexAB;
                    break;
            }

            result += i - indexABC;
        }

        return result;
    }
}