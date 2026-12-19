public class Solution
{
    public int MaxOperations(string s)
    {
        var ones = 0;
        var zero = false;
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '1')
            {
                ones += 1;
                zero = false;
            }

            if (s[i] == '0' && !zero)
            {
                result += ones;
                zero = true;
            }
        }

        return result;
    }
}