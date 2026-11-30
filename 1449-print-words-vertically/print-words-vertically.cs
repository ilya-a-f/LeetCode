public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var wordsCount = s.AsSpan().Count(' ') + 1;
        Span<Range> words = stackalloc Range[wordsCount];
        s.AsSpan().Split(words, ' ');
        var maxWordLength = 0;

        foreach (var word in words)
            maxWordLength = Math.Max(Length(word), maxWordLength);

        var result = new string[maxWordLength];
        var curRowLength = wordsCount;

        for (var row = 0; row < maxWordLength; row++)
        {
            while (words.Length > 0 && Length(words[^1]) <= row)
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

        int Length(Range range) => range.End.Value - range.Start.Value;
    }
}