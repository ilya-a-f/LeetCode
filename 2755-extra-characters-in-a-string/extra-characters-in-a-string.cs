public class Solution
{
    public int MinExtraChar(string s, string[] dictionary)
    {
        var trie = new TrieNode();
        var cache = new Dictionary<int, int>();

        foreach (var word in dictionary)
            trie.Insert(word);

        return MinExtraChar(index: 0);

        int MinExtraChar(int index)
        {
            if (index == s.Length)
                return 0;

            if (cache.TryGetValue(index, out var result))
                return result;

            result = MinExtraChar(index + 1) + 1;
            var node = trie;

            for (var i = index; i < s.Length; i++)
            {
                node = node.Children.GetValueOrDefault(s[i]);
                if (node == null)
                    break;

                if (node.IsWordEnd)
                    result = Math.Min(result, MinExtraChar(i + 1));
            }

            return cache[index] = result;
        }
    }
}

public class TrieNode
{
    public bool IsWordEnd;

    public readonly Dictionary<char, TrieNode> Children = [];

    public void Insert(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            if (!node.Children.TryGetValue(c, out var child))
                node.Children[c] = child = new();
            
            node = child;
        }

        node.IsWordEnd = true;
    }
}