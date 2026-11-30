public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var wordsCount = s.AsSpan().Count(' ') + 1;
        Span<char> buffer = stackalloc char[wordsCount];
        Span<Range> words = stackalloc Range[wordsCount];
        s.AsSpan().Split(words, ' ');
        var maxWordLength = 0;

        foreach (var word in words)
        {
            var length = word.End.Value - word.Start.Value;
            maxWordLength = Math.Max(length, maxWordLength);
        }

        var result = new string[maxWordLength];
        var curRowLength = wordsCount;

        for (var row = 0; row < maxWordLength; row++)
        {
            var maxCol = 0;

            for (var col = 0; col < wordsCount; col++)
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

            wordsCount = maxCol + 1;
            var slice = buffer.Slice(0, maxCol + 1);
            result[row] = new string(slice);
        }

        return result;
    }
}