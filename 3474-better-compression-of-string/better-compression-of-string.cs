public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public string BetterCompression(string compressed)
    {
        var result = new StringBuilder();
        Span<int> freq = stackalloc int[Size];

        for (var i = 0; i < compressed.Length; i++)
        {
            var alpha = compressed[i] - 'a';
            var count = 0;

            while (i + 1 < compressed.Length &&
                char.IsDigit(compressed[i + 1]))
            {
                var d = compressed[++i] - '0';
                count = count * 10 + d;
            }
            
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