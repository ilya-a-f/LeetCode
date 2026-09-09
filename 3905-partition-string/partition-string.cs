public class Solution
{
    public IList<string> PartitionString(string s)
    {
        var result = new List<string>();
        var buffer = new StringBuilder();
        var trie = new TrieNode();
        var node = trie;
        var start = 0;

        foreach (var c in s)
        {
            buffer.Append(c);

            if (!node.Children.TryGetValue(c, out var child))
            {
                node.Children[c] = child = new();
                result.Add(buffer.ToString());
                buffer.Clear();
                child = trie;
            }

            node = child;
        }

        return result;
    }
}

public class TrieNode
{
    public Dictionary<char, TrieNode> Children = [];
}