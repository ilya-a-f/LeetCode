public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var result = 0;
        var trie = new TrieNode();

        foreach (var word in words)
            TryAddBackwards(trie, word);

        return result;

        void TryAddBackwards(TrieNode node, string word)
        {
            var lastNodeCreated = false;

            for (var i = 1; i <= word.Length; i++)
            {
                if (node.IsEnd)
                {
                    result -= i;
                    node.IsEnd = false;
                }

                if (!node.Children.TryGetValue(word[^i], out var child))
                {
                    node.Children[word[^i]] = child = new();
                    lastNodeCreated = true;
                }

                node = child;
            }

            if (lastNodeCreated)
            {
                result += word.Length + 1;
                node.IsEnd = true;
            }
        }
    }
}

public class TrieNode
{
    public bool IsEnd;

    public readonly Dictionary<char, TrieNode> Children = [];
}