public class Solution
{
    public IList<string> PartitionString(string s)
    {
        var result = new List<string>();
        var buffer = new StringBuilder();
        var trie = new TrieNode();
        var node = trie;

        foreach (var c in s)
        {
            buffer.Append(c);

            ref var child = ref node.Children[c - 'a'];

            if (child != null)
            {
                node = child;
                continue;
            }
            
            result.Add(buffer.ToString());
            buffer.Clear();
            child = new();
            node = trie;
        }

        return result;
    }
}

public class TrieNode
{
    public LowercaseEnglishLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }

}