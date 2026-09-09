public class Solution
{
    public string BoldWords(string[] words, string s)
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

    public LowercaseEnglishLetters Children;

    public void Insert(string word)
    {
        var node = this;

        foreach (var c in word)
            node = node.Children[c - 'a'] ??= new();

        node.IsWordEnd = true;
    }

    public int Find(ReadOnlySpan<char> span)
    {
        var length = 0;
        var node = this;

        for (var i = 0; i < span.Length; i++)
        {
            node = node.Children[span[i] - 'a'];
            if (node == null)
                break;

            if (node.IsWordEnd)
                length = i + 1;
        }

        return length;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}