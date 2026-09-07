public class Solution
{
    static readonly TrieNode Trie = new()
    {
        { "zero" , 0 },
        { "one"  , 1 },
        { "two"  , 2 },
        { "three", 3 },
        { "four" , 4 },
        { "five" , 5 },
        { "six"  , 6 },
        { "seven", 7 },
        { "eight", 8 },
        { "nine" , 9 },
    };

    public string ConvertNumber(string s)
    {
        var result = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if (Trie.TryFind(s.AsSpan(i..), out var digit, out var length))
            {
                result.Append(digit);
                i += length - 1;
            }
        }

        return result.ToString();
    }
}

public class TrieNode : IEnumerable
{
    int Length;
    int? Digit;
    ArrayOfLetters Children;

    public IEnumerator GetEnumerator() => throw new NotImplementedException();

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct ArrayOfLetters { TrieNode _element; }

    public void Add(ReadOnlySpan<char> span, int digit)
    {
        var node = this;

        foreach (var c in span)
            node = node.Children[c - 'a'] ??= new();

        node.Length = span.Length;
        node.Digit = digit;
    }

    public bool TryFind(ReadOnlySpan<char> span, out int digit, out int length)
    {
        var node = this;

        for (var i = 0; i < span.Length && node != null; i++)
        {
            node = node.Children[span[i] - 'a'];

            if (node?.Digit != null)
            {
                digit = node.Digit.Value;
                length = node.Length;
                return true;
            }
        }

        digit = int.MinValue;
        length = int.MinValue;
        return false;
    }
}