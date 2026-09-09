public class Solution
{
    public IList<string> PartitionString(string s)
    {
        var trie = new TrieNode() { IsEnd = true };
        var result = new List<string>();
        var node = trie;
        var start = 0;
        
        for (var i = 0; i < s.Length; i++)
        {
            var letter = s[i];
            node = node.Children[letter - 'a'] ??= new();
            (start, node) = TryAddSegment(node, i, start);
        }

        TryAddSegment(node, s.Length, start);
        return result;

        (int, TrieNode) TryAddSegment(TrieNode node, int i, int start)
        {
            if (node.IsEnd)
                return (start, node);

            var end = Math.Min(i + 1, s.Length);
            result.Add(s[start..end]);
            node.IsEnd = true;
            return (end, trie);
        }
    }
}

public class TrieNode
{
    public bool IsEnd;

    public LowercaseEnglishLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}