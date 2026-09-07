public class Solution
{
    public string ConvertNumber(string s)
    {
        var trie = new TrieNode();
        var result = new StringBuilder();
        var digits = new Dictionary<int, string>()
        {
            [0] = "zero",
            [1] = "one",
            [2] = "two",
            [3] = "three",
            [4] = "four",
            [5] = "five",
            [6] = "six",
            [7] = "seven",
            [8] = "eight",
            [9] = "nine",
        };

        foreach (var (digit, word) in digits)
            trie.Add(word, digit);

        for (var span = s.AsSpan(); !span.IsEmpty;)
        {
            if (trie.TryFind(span, out var digit))
            {
                var length = digits[digit].Length;
                span = span.Slice(length);
                result.Append(digit);
            }
            else
            {
                span = span.Slice(1);
            }
        }

        return result.ToString();
    }
}

public class TrieNode
{
    int? Digit;

    ArrayOfLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct ArrayOfLetters { TrieNode _element; }

    public void Add(ReadOnlySpan<char> span, int digit)
    {
        var node = this;

        foreach (var c in span)
            node = node.Children[c - 'a'] ??= new();

        node.Digit = digit;
    }

    public bool TryFind(ReadOnlySpan<char> span, out int digit)
    {
        var node = this;

        foreach (var c in span)
        {
            node = node.Children[c - 'a'];

            if (node == null || node.Digit != null)
                break;
        }

        digit = node?.Digit ?? int.MinValue;
        return digit != int.MinValue;
    }
}