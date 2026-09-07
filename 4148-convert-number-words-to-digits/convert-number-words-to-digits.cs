public class Solution
{
    static readonly TrieNode Trie;
    static readonly Dictionary<int, string> Digits;

    static Solution()
    {
        Trie = new();
        Digits = new()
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

        foreach (var (digit, word) in Digits)
            Trie.Add(word, digit);
    }

    public string ConvertNumber(string s)
    {
        var result = new StringBuilder();

        for (var span = s.AsSpan(); !span.IsEmpty;)
        {
            if (Trie.TryFind(span, out var digit))
            {
                var length = Digits[digit].Length;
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