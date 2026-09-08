public class Solution
{
    public int CountDistinct(string s)
    {
        var result = 0;
        var trie = new TrieNode();

        for (var i = 0; i < s.Length; i++)
            result += trie.Add(s.AsSpan(i));

        return result;
    }
}

public class TrieNode
{
    LowercaseEnglishLetters Children;

    public int Add(ReadOnlySpan<char> span)
    {
        var added = 0;
        var node = this;

        foreach (var c in span)
        {
            if (node.Children[c - 'a'] == null)
            {
                node.Children[c - 'a'] = new();
                added += 1;
            }

            node = node.Children[c - 'a'];
        }

        return added;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct LowercaseEnglishLetters { TrieNode _element; }
}