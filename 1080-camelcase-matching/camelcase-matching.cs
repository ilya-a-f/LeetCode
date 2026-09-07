public class Solution
{
    public IList<bool> CamelMatch(string[] queries, string pattern)
    {
        var trie = new TrieNode();
        trie.Add(pattern);

        return Array.ConvertAll(queries, trie.TryFind);
    }
}

public class TrieNode
{
    bool IsEnd;
    Dictionary<char, TrieNode> Children = [];

    public void Add(string s)
    {
        var node = this;

        foreach (var c in s)
        {
            if (!node.Children.TryGetValue(c, out var child))
                node.Children[c] = child = new();

            node = child;
        }

        node.IsEnd = true;
    }

    public bool TryFind(string s)
    {
        var node = this;

        foreach (var c in s)
        {
            var next = node.Children.GetValueOrDefault(c);
            if (next == null && char.IsLower(c))
                next = node;
            
            node = next;
            if (node == null)
                break;
        }

        return node?.IsEnd == true;
    }
}