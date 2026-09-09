public class Solution
{
    public string BoldWords(string[] words, string s)
    {
        var result = new StringBuilder();
        var trie = new TrieNode();
        var isBoldOpen = false;
        var boldEnd = 0;

        foreach (var word in words)
            trie.Insert(word);

        for (var i = 0; i < s.Length; i++)
        {
            var length = trie.LongestMatchLength(s.AsSpan(i));
            boldEnd = Math.Max(boldEnd, i + length);
            ToggleBoldTagAtPosition(i);
            result.Append(s[i]);
        }

        ToggleBoldTagAtPosition(s.Length);
        return result.ToString();

        void ToggleBoldTagAtPosition(int i)
        {
            if (i < boldEnd && !isBoldOpen)
            {
                result.Append("<b>");
                isBoldOpen = true;
            }

            if (i == boldEnd && isBoldOpen)
            {
                result.Append("</b>");
                isBoldOpen = false;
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

    public int LongestMatchLength(ReadOnlySpan<char> span)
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