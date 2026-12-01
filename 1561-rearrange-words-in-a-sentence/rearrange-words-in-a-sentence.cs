using System.Buffers;

public class Solution
{
    public string ArrangeWords(string text) =>
        string.Create(text.Length, text, CreateResult);

    static void CreateResult(Span<char> result, string text)
    {
        var span = text.AsSpan();
        var wordCount = span.Count(' ') + 1;
        var rented = ArrayPool<Range>.Shared.Rent(wordCount);
        var sortedRented = ArrayPool<Range>.Shared.Rent(wordCount);       // OPT: output buffer for counting sort
        var countsRented = ArrayPool<int>.Shared.Rent(text.Length + 2);   // OPT: one bucket per possible word length

        try
        {
            Span<Range> words = rented.AsSpan(0, wordCount);
            Span<Range> sorted = sortedRented.AsSpan(0, wordCount);
            Span<int> counts = countsRented.AsSpan(0, text.Length + 2);
            counts.Clear();                                               // OPT: pooled arrays are not zeroed
            span.Split(words, ' ');

            // OPT: stable counting sort by word length replaces the comparison sort
            foreach (var range in words)
                counts[range.End.Value - range.Start.Value + 1]++;        // count words of each length (shifted by 1)

            for (var i = 1; i < counts.Length; i++)
                counts[i] += counts[i - 1];                               // counts[len] = first slot for words of length len

            foreach (var range in words)                                  // scanning in original order keeps ties stable
                sorted[counts[range.End.Value - range.Start.Value]++] = range;

            var index = 0;

            foreach (var range in sorted)
            {
                var word = span[range];
                word.CopyTo(result[index..]);

                if (char.IsUpper(result[index]))
                    result[index] = char.ToLower(result[index]);

                index += word.Length;

                if (index < result.Length)
                    result[index++] = ' ';
            }

            result[0] = char.ToUpper(result[0]);
        }
        finally
        {
            ArrayPool<Range>.Shared.Return(rented);
            ArrayPool<Range>.Shared.Return(sortedRented);
            ArrayPool<int>.Shared.Return(countsRented);
        }
    }
}