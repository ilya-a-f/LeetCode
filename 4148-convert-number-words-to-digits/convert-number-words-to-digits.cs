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

        for (var i = 0; i < s.Length;)
        {
            if (Trie.TryFind(s.AsSpan(i..), out var digit, out var length))
            {
                result.Append(digit);
                i += length;
            }
            else
            {
                i += 1;
            }
        }

        return result.ToString();
    }
}

public class TrieNode : IEnumerable
{
    bool IsEnd;
    int Length, Digit;
    LowercaseEnglishLetters Children;

    public void Add(ReadOnlySpan<char> span, int digit)
    {
        var node = this;

        foreach (var c in span)
            node = node.Children[c - 'a'] ??= new();

        node.Length = span.Length;
        node.Digit = digit;
        node.IsEnd = true;
    }

    public bool TryFind(ReadOnlySpan<char> span, out int digit, out int length)
    {
        var node = this;

        for (var i = 0; i < span.Length && node != null; i++)
        {
            node = node.Children[span[i] - 'a'];

            if (node?.IsEnd == true)
            {
                digit = node.Digit;
                length = node.Length;
                return true;
            }
        }

        digit = int.MinValue;
        length = int.MinValue;
        return false;
    }

    IEnumerator IEnumerable.GetEnumerator() =>
        throw new NotImplementedException();

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct LowercaseEnglishLetters { TrieNode _element; }
}