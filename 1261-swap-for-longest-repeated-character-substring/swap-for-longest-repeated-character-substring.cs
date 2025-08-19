public class Solution
{
    public int MaxRepOpt1(string text)
    {
        var freq = new int['z' + 1];
        foreach (var c in text)
            freq[c] += 1;
        
        var result = 0;
        var prev = (chr: '\0', cnt: 0);
        var prevprev = (chr: '\0', cnt: 0);

        foreach (var curr in RLE(text))
        {
            {
                var count = curr.cnt;
                if (freq[curr.chr] > count)
                    count += 1;

                result = Math.Max(result, count);
            }

            if (prevprev.chr != '\0' && prev.cnt == 1 && prevprev.chr == curr.chr)
            {
                var count = prevprev.cnt + curr.cnt;
                if (freq[curr.chr] > count)
                    count += 1;

                result = Math.Max(result, count);
            }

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