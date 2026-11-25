public class Solution
{
    public string MaximumXor(string s, string t) =>
        string.Create(s.Length, (s, t), MaximumXor);

    public void MaximumXor(Span<char> result, (string, string) input)
    {
        var (s, t) = input;
        var count0 = t.Count('0');
        var count1 = t.Length - count0;

        for (var i = 0; i < result.Length; i++)
        {
            if (s[i] == '0' && count1 --> 0 ||
                s[i] == '1' && count0 --> 0)
                result[i] = '1';
            else
                result[i] = '0';
        }
    }
}