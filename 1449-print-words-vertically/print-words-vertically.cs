public class Solution
{
    static int LengthOf(Range range) =>
        range.End.Value - range.Start.Value;

    public IList<string> PrintVertically(string s)
    {
        var maxWordLength = 0;
        var wordsCount = s.AsSpan().Count(' ') + 1;
        Span<Range> words = stackalloc Range[wordsCount];
        s.AsSpan().Split(words, ' ');

        foreach (var word in words)
            maxWordLength = Math.Max(LengthOf(word), maxWordLength);

        var result = new string[maxWordLength];

        for (var row = 0; row < maxWordLength; row++)
        {
            while (words.Length > 0 && LengthOf(words[^1]) <= row)
                words = words[..^1];

            result[row] = string.Create(words.Length, words, (buffer, words) =>
            {
                for (var col = 0; col < buffer.Length; col++)
                {
                    var word = s.AsSpan(words[col]);

                    if (row < word.Length)
                        buffer[col] = word[row];
                    else
                        buffer[col] = ' ';
                }
            });
        }

        return result;
    }
}