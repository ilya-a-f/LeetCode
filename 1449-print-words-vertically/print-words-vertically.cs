public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var wordsCount = s.AsSpan().Count(' ') + 1;
        Span<Range> words = stackalloc Range[wordsCount];
        Span<char> buffer = stackalloc char[words.Length];
        s.AsSpan().Split(words, ' ');

        var maxLength = 0;
        var maxWidth = wordsCount;

        foreach (var word in words)
        {
            var length = word.End.Value - word.Start.Value;
            maxLength = Math.Max(length, maxLength);
        }

        var result = new List<string>(maxLength);

        for (var row = 0; row < maxLength; row++)
        {
            var maxCol = 0;

            for (var col = 0; col < maxWidth; col++)
            {
                var word = s.AsSpan(words[col]);

                if (row < word.Length)
                {
                    buffer[col] = word[row];
                    maxCol = Math.Max(col, maxCol);
                }
                else
                {
                    buffer[col] = ' ';
                }
            }

            maxWidth = maxCol + 1;
            var slice = buffer.Slice(0, maxCol + 1);
            result.Add(new string(slice));
        }

        return result;
    }
}