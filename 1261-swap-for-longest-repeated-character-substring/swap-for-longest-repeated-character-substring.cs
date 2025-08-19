public class Solution
{
    public int MaxRepOpt1(string text)
    {
        var result = 0;
        Span<int> freq = stackalloc int['z' + 1];
        foreach (var c in text)
            freq[c] += 1;

        var prev     = (chr: '\0', cnt: 0);
        var prevprev = (chr: '\0', cnt: 0);

        foreach (var curr in RLE(text))
        {
            var count = curr.cnt;
            if (prev.cnt == 1 && prevprev.chr == curr.chr)
                count += prevprev.cnt;

            if (freq[curr.chr] > count)
                count += 1;

            result = Math.Max(result, count);
            (prevprev, prev) = (prev, curr);
        }

        return result;

        IEnumerable<(char chr, int cnt)> RLE(string text)
        {
            var start = 0;

            for (var i = 0; i < text.Length; i++)
            {
                if (i + 1 == text.Length || text[i] != text[i + 1])
                {
                    yield return (text[i], i - start + 1);
                    start = i + 1;
                }
            }
        }
    }
}