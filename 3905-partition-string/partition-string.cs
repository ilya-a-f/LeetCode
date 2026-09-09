public class Solution
{
    public class TrieNode
    {
        public readonly Dictionary<char, TrieNode> Children = [];
    }

    public IList<string> PartitionString(string s)
    {
        var result = new List<string>();
        var buffer = new StringBuilder();
        var trie = new TrieNode();
        var node = trie;

        foreach (var c in s)
        {
            buffer.Append(c);

            if (!node.Children.TryGetValue(c, out var next))
            {
                node.Children[c] = next = new();
                result.Add(buffer.ToString());
                buffer.Clear();
                next = trie;
            }

            node = next;
        }

        return result;
    }
}