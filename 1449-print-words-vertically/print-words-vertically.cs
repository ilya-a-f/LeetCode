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

            var state = new State(words, s, row);
            result[row] = string.Create(words.Length, state, Create);
        }

        return result;

        static void Create(Span<char> buffer, State state)
        {
            for (var col = 0; col < buffer.Length; col++)
            {
                var word = state.Str[state.Words[col]];

                if (state.Row < word.Length)
                    buffer[col] = word[state.Row];
                else
                    buffer[col] = ' ';
            }
        }
    }
}

ref struct State
{
    public State(ReadOnlySpan<Range> words, string str, int row)
    {
        Words = words;
        Str = str;
        Row = row;
    }

    public ReadOnlySpan<Range> Words;
    public ReadOnlySpan<char> Str;
    public int Row;
}