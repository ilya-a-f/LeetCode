public class Solution
{
    public string MaximumXor(string s, string t)
    {
        var n = s.Length;
        var count1 = t.Count('1');
        var buffer = s.ToCharArray();

        for (var i = 0; i < n; i++)
        {
            if (buffer[i] == '0' && count1 --> 0)
                buffer[i] =  '1';
        }

        for (var j = 1; j <= n; j++)
        {
            if (s[^j] == '1' && count1 --> 0)
                buffer[^j] = '0';
        }

        return new string(buffer);
    }
}