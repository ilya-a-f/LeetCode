public class Solution
{
    public IList<string> PartitionString(string s)
    {
        var result = new List<string>();
        var trie = new TrieNode();
        var node = trie;
        var start = 0;

        for (var i = 0; i < s.Length; i++)
        {
            if (!node.Children.TryGetValue(s[i], out var child))
            {
                node.Children[s[i]] = child = new();
                result.Add(s[start..(i + 1)]);
                start = i + 1;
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