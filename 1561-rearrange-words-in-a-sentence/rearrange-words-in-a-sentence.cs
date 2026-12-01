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

        try
        {
            Span<Range> words = rented.AsSpan(0, wordCount);
            span.Split(words, ' ');
            words.Sort(Comparer);
            var index = 0;

            foreach (var range in words)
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
        }
    }

    static readonly IComparer<Range> Comparer =
        Comparer<Range>.Create((a, b) =>
            (a.End.Value - a.Start.Value) - (b.End.Value - b.Start.Value) != 0 ?
            (a.End.Value - a.Start.Value) - (b.End.Value - b.Start.Value) :
            a.Start.Value - b.Start.Value);
}