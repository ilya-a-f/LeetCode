public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        var str = s.AsSpan();
        var maxWordLength = 0;
        var wordsCount = str.Count(' ') + 1;
        Span<Range> words = stackalloc Range[wordsCount];
        str.Split(words, ' ');

        foreach (var word in words)
            maxWordLength = Math.Max(LengthOf(word), maxWordLength);

        var result = new string[maxWordLength];

        for (var row = 0; row < maxWordLength; row++)
        {
            // Trailing words are trimmed once and never revisited (amortized O(words) in total)
            while (words.Length > 0 && LengthOf(words[^1]) <= row)
                words = words.Slice(0, words.Length - 1);

            result[row] = string.Create(words.Length,
                new State(row, str, words),
                CreateHorizontalRow);
        }

        return result;

        static int LengthOf(Range range) => range.End.Value - range.Start.Value;

        static void CreateHorizontalRow(Span<char> buffer, State state)
        {
            for (var col = 0; col < buffer.Length; col++)
            {
                var range = state.Words[col];
                // Index directly instead of slicing the word span on every cell
                var index = range.Start.Value + state.Row;

                buffer[col] = index < range.End.Value ? state.Str[index] : ' ';
            }
        }
    }
}

readonly ref struct State
{
    public readonly int Row;
    public readonly ReadOnlySpan<char> Str;
    public readonly ReadOnlySpan<Range> Words;

    public State(int row, ReadOnlySpan<char> str, ReadOnlySpan<Range> words)
    {
        Words = words;
        Row = row;
        Str = str;
    }
}