public class Solution
{
    static readonly IComparer<Range> Comparer =
        Comparer<Range>.Create((a, b) =>
            (a.End.Value - a.Start.Value) - (b.End.Value - b.Start.Value) != 0 ?
            (a.End.Value - a.Start.Value) - (b.End.Value - b.Start.Value) :
            a.Start.Value - b.Start.Value);

    public string ArrangeWords(string text)
    {
        var wordCount = text.AsSpan().Count(' ') + 1;

        Span<Range> words = stackalloc Range[wordCount];
        text.AsSpan().Split(words, ' ');
        words.Sort(Comparer);

        return string.Create(text.Length, words, CreateResult);

        void CreateResult(Span<char> result, Span<Range> words)
        {
            var index = 0;

            foreach (var range in words)
            {
                var word = text[range];
                word.CopyTo(result[index..]);

                if (char.IsUpper(result[index]))
                    result[index] = char.ToLower(result[index]);

                index += word.Length;

                if (index < result.Length)
                    result[index++] = ' ';
            }

            result[0] = char.ToUpper(result[0]);
        }
    }
}