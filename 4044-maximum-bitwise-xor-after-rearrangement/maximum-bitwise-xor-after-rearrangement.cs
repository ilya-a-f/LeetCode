public class Solution
{
    public string MaximumXor(string s, string t)
    {
        var n = s.Length;
        var result = new char[n];
        var count0 = t.Count('0');
        var count1 = t.Count('1');

        for (var i = 0; i < n; i++)
        {
            if (s[i] == '0' && count1 --> 0 ||
                s[i] == '1' && count0 --> 0)
                result[i] = '1';
            else
                result[i] = '0';
        }

        return new string(result);
    }
}