public class Solution
{
    public int MaxOperations(string s)
    {
        var ones = 0;
        var zero = false;
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            switch (s[i])
            {
                case '1':
                    ones += 1;
                    zero = false;
                    break;

                case '0' when !zero:
                    result += ones;
                    zero = true;
                    break;
            }
        }

        return result;
    }
}