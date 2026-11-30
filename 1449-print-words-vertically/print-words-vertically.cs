public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var wordCount = s.AsSpan().Count(' ') + 1;
        Span<Range> wordRanges = stackalloc Range[wordCount];
        Span<char> buffer = stackalloc char[wordRanges.Length];
        s.AsSpan().Split(wordRanges, ' ');

        var maxRow = 0;

        foreach (var wordRange in wordRanges)
        {
            var (_, length) = wordRange.GetOffsetAndLength(s.Length);
            maxRow = Math.Max(length, maxRow);
        }

        var result = new List<string>(maxRow);

        for (var row = 0; row < maxRow; row++)
        {
            var maxCol = 0;

            for (var col = 0; col < wordRanges.Length; col++)
            {
                buffer[col] = ' ';
                var word = s.AsSpan(wordRanges[col]);

                if (row < word.Length)
                {
                    buffer[col] = word[row];
                    maxCol = Math.Max(col, maxCol);
                }
            }

            var slice = buffer.Slice(0, maxCol + 1);
            result.Add(new string(slice));
        }

        return result;
    }
}