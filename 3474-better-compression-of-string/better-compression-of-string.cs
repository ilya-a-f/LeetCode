public class Solution
{
    public string BetterCompression(string compressed)
    {
        var n = compressed.Length;
        var result = new StringBuilder();
        const int Alphabet = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[Alphabet];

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
                result.Append((char)('a' + i));
                result.Append(freq[i]);
            }
        }

        return result.ToString();
    }
}