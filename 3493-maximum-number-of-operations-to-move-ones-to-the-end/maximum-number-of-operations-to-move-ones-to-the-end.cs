public class Solution
{
    public int MaxOperations(string s)
    {
        var result = 0;
        var sum = 0;
        var zero = false;

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '1')
                sum += 1;
            
            if (s[i] == '0' && !zero)
                result += sum;

            zero = s[i] == '0';
        }

        return result;
    }
}