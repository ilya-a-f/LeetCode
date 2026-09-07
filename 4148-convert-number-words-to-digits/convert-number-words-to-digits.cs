public class Solution
{
    public string ConvertNumber(string s)
    {
        var trie = new TrieNode();
        var result = new StringBuilder();

        trie.Add("zero" , 0);
        trie.Add("one"  , 1);
        trie.Add("two"  , 2);
        trie.Add("three", 3);
        trie.Add("four" , 4);
        trie.Add("five" , 5);
        trie.Add("six"  , 6);
        trie.Add("seven", 7);
        trie.Add("eight", 8);
        trie.Add("nine" , 9);

        for (var i = 0; i < s.Length; i++)
        {
            if (trie.TryFind(s.AsSpan(i..), out var digit, out var length))
            {
                result.Append(digit);
                i += length;
            }
        }

        return result.ToString();
    }
}

public class TrieNode
{
    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct ArrayOfLetters { TrieNode _element; }

    ArrayOfLetters Children;

    int? Digit;

    public void Add(ReadOnlySpan<char> span, int digit)
    {
        var node = this;

        foreach (var c in span)
            node = node.Children[c - 'a'] ??= new();

        node.Digit = digit;
    }

    public bool TryFind(ReadOnlySpan<char> span, out int digit, out int length)
    {
        var node = this;
        length = 0;

        foreach (var c in span)
        {
            node = node.Children[c - 'a'];

            if (node == null || node.Digit.HasValue)
                break;
            else
                length += 1;
        }

        digit = node?.Digit ?? int.MinValue;
        return digit != int.MinValue;
    }
}