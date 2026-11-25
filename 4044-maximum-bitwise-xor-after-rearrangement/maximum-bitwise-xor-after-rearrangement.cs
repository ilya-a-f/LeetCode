public class Solution
{
    public string MaximumXor(string s, string t)
    {
        var n = s.Length;
        var count1 = t.Count('1');
        var count0 = t.Count('0');
        var buffer = new char[n];

        for (var i = 0; i < n; i++)
        {
            if (s[i] == '0' && count1 > 0)
            {
                buffer[i] = '1';
                count1 -= 1;
                continue;
            }

            if (s[i] == '1' && count0 > 0)
            {
                buffer[i] = '1';
                count0 -= 1;
                continue;
            }

            buffer[i] = '0';
        }

        return new string(buffer);
    }
}