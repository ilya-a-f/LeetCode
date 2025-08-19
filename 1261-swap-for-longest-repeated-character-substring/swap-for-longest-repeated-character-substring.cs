public class Solution
{
    record struct Record(char Char, int Count);

    public int MaxRepOpt1(string text)
    {
        var freq = new int['z' + 1];
        foreach (var c in text)
            freq[c] += 1;

        var result = 0;
        var prev = new Record();
        var prevprev = new Record();

        foreach (var curr in RLE(text))
        {
            var count = curr.Count;
            if (curr.Char == prevprev.Char && prev.Count == 1)
                count += prevprev.Count;

            if (count < freq[curr.Char])
                count += 1;

            result = Math.Max(result, count);
            (prevprev, prev) = (prev, curr);
        }

        return result;

        IEnumerable<Record> RLE(string text)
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
}