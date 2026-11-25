public class Solution
{
    public string MaximumXor(string s, string t)
    {
        var n = s.Length;
        var count0 = t.Count('0');
        var count1 = n - count0;

        return string.Create(n, (count0, count1), (span, pair) =>
        {
            var (count0, count1) = pair;

            for (var i = 0; i < n; i++)
            {
                if (s[i] == '0' && count1 --> 0 ||
                    s[i] == '1' && count0 --> 0)
                    span[i] = '1';
                else
                    span[i] = '0';
            }
        });
    }
}