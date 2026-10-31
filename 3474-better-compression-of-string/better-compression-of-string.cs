public class Solution
{
    public string BetterCompression(string compressed)
    {
        const int Size = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[Size];
        var result = new StringBuilder();
        var (alpha, count) = (0, 0);

        foreach (var c in compressed)
        {
            if (char.IsLetter(c))
            {
                if (count != 0)
                    freq[alpha] += count;

                alpha = c - 'a';
                count = 0;
            }

            if (char.IsDigit(c))
            {
                count *= 10;
                count += c - '0';
            }
        }

        freq[alpha] += count;

        for (var i = 0; i < Size; i++)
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