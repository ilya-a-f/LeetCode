public class Solution
{
    public class TrieNode
    {
        public readonly Dictionary<char, TrieNode> Children = [];
    }

    public IList<string> PartitionString(string s)
    {
        var segment = new StringBuilder();
        var result = new List<string>();
        var trie = new TrieNode();
        var node = trie;

        foreach (var c in s)
        {
            segment.Append(c);

            if (!node.Children.TryGetValue(c, out var next))
            {
                node.Children[c] = next = new();
                result.Add(segment.ToString());
                segment.Clear();
                next = trie;
            }

            node = next;
        }

        return result;
    }
}