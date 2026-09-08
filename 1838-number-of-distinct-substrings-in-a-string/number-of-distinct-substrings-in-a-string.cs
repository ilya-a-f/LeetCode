public class Solution
{
    public int CountDistinct(string s)
    {
        var trie = new TrieNode();

        for (var i = 0; i < s.Length; i++)
            trie.Add(s.AsSpan(i));
        
        return trie.Count;
    }
}

public class TrieNode
{
    public int Count { get; set; }

    LowercaseEnglishLetters Children;

    public void Add(ReadOnlySpan<char> span)
    {
        var node = this;

        foreach (var c in span)
        {
            if (node.Children[c - 'a'] == null)
            {
                node.Children[c - 'a'] = new();
                Count += 1;
            }

            node = node.Children[c - 'a'];
        }
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct LowercaseEnglishLetters { TrieNode _element; }
}