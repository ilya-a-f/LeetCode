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
            var balance = 0;
            var lastNodeCreated = false;

            for (var i = 1; i <= word.Length; i++)
            {
                if (node.IsEnd)
                {
                    result -= i;
                    node.IsEnd = false;
                }

                var index = word[^i] - 'a';
                ref var child = ref node.Children[index];
                lastNodeCreated = child == null;
                node = child ??= new();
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

    public LowercaseEnglishLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}