public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var result = 0;
        var trie = new TrieNode();
        Array.Sort(words, (a, b) => b.Length - a.Length);

        foreach (var word in words)
        {
            result += trie.AddBackwards(word);
        }

        return result;
    }
}

public class TrieNode
{
    public int Count { get; private set; }
    public bool IsEnd { get; private set; }
    public LowercaseEnglishLetters Children;

    public int AddBackwards(string word)
    {
        var added = 0;
        var node = this;

        for (var i = 1; i <= word.Length; i++)
        {
            var index = word[^i] - 'a';
            ref var child = ref node.Children[index];
            node.Count += child == null ? 1 : 0;
            added += child == null ? 1 : 0;
            node = child ??= new();
        }

        node.IsEnd = true;
        return added > 0 ? word.Length + 1 : 0;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}