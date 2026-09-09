public class Solution
{
    public string AddBoldTag(string s, string[] words)
    {
        var trie = new TrieNode();
        var result = new StringBuilder();
        var inBlock = new bool[s.Length];
        var blockEnd = 0;
        var isBlock = false;

        foreach (var word in words)
            trie.Insert(word);

        for (var i = 0; i < s.Length; i++)
        {
            var len = trie.Find(s[i..]);
            blockEnd = Math.Max(blockEnd, i + len);

            if (len > 0 && !isBlock)
            {
                result.Append("<b>");
                isBlock = true;
            }

            if (blockEnd == i && isBlock)
            {
                result.Append("</b>");
                isBlock = false;
            }

            result.Append(s[i]);
        }

        if (isBlock)
        {
            result.Append("</b>");
            isBlock = false;
        }

        return result.ToString();
    }
}

public class TrieNode
{
    public bool IsWordEnd;

    public Dictionary<char, TrieNode> Children = [];

    public void Insert(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            if (!node.Children.TryGetValue(c, out var next))
                node.Children[c] = next = new();
            
            node = next;
        }

        node.IsWordEnd = true;
    }

    public int Find(ReadOnlySpan<char> span)
    {
        var length = 0;
        var node = this;

        for (var i = 0; i < span.Length; i++)
        {
            if (!node.Children.TryGetValue(span[i], out node))
                break;

            if (node.IsWordEnd)
                length = i + 1;
        }

        return length;
    }
}