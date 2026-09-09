public class Solution
{
    public IList<string> PartitionString(string s)
    {
        var result = new List<string>();
        var trie = new TrieNode();
        var node = trie;
        var start = 0; // track segment start index instead of rebuilding via StringBuilder

        for (var i = 0; i < s.Length; i++)
        {
            var idx = s[i] - 'a'; // map lowercase letter to array index (0-25)

            if (node.Children[idx] == null)
            {
                node.Children[idx] = new TrieNode();
                result.Add(s.Substring(start, i - start + 1)); // slice directly from s, avoids StringBuilder alloc/copy
                start = i + 1;
                node = trie;
            }
            else
            {
                node = node.Children[idx];
            }
        }

        return result;
    }
}

public class TrieNode
{
    public TrieNode[] Children = new TrieNode[26]; // fixed-size array replaces Dictionary<char,TrieNode> for direct O(1) indexing, less per-node overhead
}