public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var result = 0;
        var trie = new TrieNode();
        var stack = new Stack<(TrieNode, int)>();
        stack.Push((trie, 0));

        trie.Children = new TrieNode.LowercaseEnglishLetters();

        foreach (var word in words)
            trie.AddBackwards(word);

        while (stack.Count > 0)
        {
            var (node, depth) = stack.Pop();

            if (node.Count == 0)
            {
                result += node.IsEnd ? depth + 1 : 0;
                continue;
            }

            foreach (var child in node.Children)
            {
                if (child != null)
                    stack.Push((child, depth + 1));
            }
        }

        return result;
    }
}

public class TrieNode
{
    public int Count { get; private set; }
    public bool IsEnd { get; private set; }
    public LowercaseEnglishLetters Children;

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