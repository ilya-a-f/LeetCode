public class Solution
{
    public string MaximumXor(string s, string t) =>
        string.Create(s.Length, (s, t), MaximumXor);
    
    public void MaximumXor(Span<char> span, (string, string) strings)
    {
        var (s, t) = strings;
        var count0 = t.Count('0');
        var count1 = t.Length - count0;

        for (var i = 0; i < span.Length; i++)
        {
            if (s[i] == '0' && count1 --> 0 ||
                s[i] == '1' && count0 --> 0)
                span[i] = '1';
            else
                span[i] = '0';
        }
    }
}