public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public string BetterCompression(string compressed)
    {
        var n = compressed.Length;
        var result = new StringBuilder();
        Span<int> freq = stackalloc int[Size];

        for (var i = 0; i < n;)
        {
            var alpha = compressed[i++] - 'a';
            var count = 0;

            while (i < n && char.IsDigit(compressed[i]))
                count = count * 10 + compressed[i++] - '0';

            freq[alpha] += count;
        }

        for (var i = 0; i < freq.Length; i++)
        {
            if (freq[i] != 0)
            {
                result.Append((char)(i + 'a'));
                result.Append(freq[i]);
            }
        }

        return result.ToString();
    }
}