public class Solution
{
    public record struct Record(char Char, int Count);

    public int MaxRepOpt1(string text)
    {
        var result = 0;
        var pre = new Record();
        var prepre = new Record();
        var freq = new int['z' + 1];

        foreach (var c in text)
        {
            freq[c] += 1;
        }

        foreach (var cur in RLE(text))
        {
            var count = cur.Count;

            if (cur.Char == prepre.Char && pre.Count == 1)
                count += prepre.Count;

            if (count < freq[cur.Char])
                count += 1;

            result = Math.Max(result, count);
            (prepre, pre) = (pre, cur);
        }

        return result;
    }

    public IEnumerable<Record> RLE(string text)
    {
        var start = 0;

        for (var i = 0; i < text.Length; i++)
        {
            if (i + 1 == text.Length || text[i] != text[i + 1])
            {
                yield return new Record(text[i], i - start + 1);
                start = i + 1;
            }
        }
    }
}