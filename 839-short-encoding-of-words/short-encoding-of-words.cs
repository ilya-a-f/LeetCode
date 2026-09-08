public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var result = 0;
        var trie = new TrieNode();

        foreach (var word in words)
            trie.AddBackwards(word);

        return trie.MinimumLengthEncoding();
    }
}

public class TrieNode
{
    public int Count { get; private set; }
    public bool IsEnd { get; private set; }
    public LowercaseEnglishLetters Children;

    public int MinimumLengthEncoding(int depth = 0)
    {
        if (this.Count == 0 && this.IsEnd)
            return depth + 1;
        
        var count = 0;

        foreach (var child in this.Children)
        {
            if (child != null)                
                count += child.MinimumLengthEncoding(depth + 1);
        }

        return count;
    }

    public void AddBackwards(string word)
    {
        var node = this;

        for (var i = 1; i <= word.Length; i++)
        {
            var index = word[^i] - 'a';
            ref var child = ref node.Children[index];
            node.Count += child == null ? 1 : 0;
            node = child ??= new();
        }

        node.IsEnd = true;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}