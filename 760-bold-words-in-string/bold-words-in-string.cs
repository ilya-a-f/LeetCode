public class Solution
{
    public string BoldWords(string[] words, string s)
    {
        var trie = new TrieNode();
        var result = new StringBuilder();
        var inBlock = false;
        var blockEnd = 0;

        foreach (var word in words)
            trie.Insert(word);

        for (var i = 0; i < s.Length; i++)
        {
            var blockNext = i + trie.Find(s[i..]);
            blockEnd = Math.Max(blockEnd, blockNext);
            InsertBlockTags(i, blockEnd, ref inBlock);
            result.Append(s[i]);
        }

        InsertBlockTags(s.Length, blockEnd, ref inBlock);
        return result.ToString();

        void InsertBlockTags(int i, int blockEnd, ref bool InBlock)
        {
            if (i < blockEnd && !inBlock)
            {
                result.Append("<b>");
                inBlock = true;
            }

            if (i == blockEnd && inBlock)
            {
                result.Append("</b>");
                inBlock = false;
            }
        }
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