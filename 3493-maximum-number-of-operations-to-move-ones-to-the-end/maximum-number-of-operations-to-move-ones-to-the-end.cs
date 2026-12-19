public class Solution
{
    public int MaxOperations(string s)
    {
        var ones = 0;
        var added = false;
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            switch (s[i])
            {
                case '1':
                    ones += 1;
                    added = false;
                    break;

                case '0' when !added:
                    result += ones;
                    added = true;
                    break;
            }
        }

        return result;
    }
}