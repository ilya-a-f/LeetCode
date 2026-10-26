public class Solution
{
    public IList<int> GoodIndices(string s)
    {
        var result = new List<int>();
        var length = (int)Math.Log10(s.Length) + 1;
        Span<char> buffer = stackalloc char[length];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] - '0' == i % 10)
            {
                i.TryFormat(buffer, out var digits);
                var span = s.AsSpan(i - digits + 1, digits);

                if (span.SequenceEqual(buffer[..digits]))
                    result.Add(i);
            }
        }

        return result;
    }
}