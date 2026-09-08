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
            var length = 0;
            var lastNodeCreated = false;

            for (var i = 1; i <= word.Length; i++)
            {
                if (node.IsEnd == true)
                {
                    result -= length + 1;
                    node.IsEnd = false;
                }

                length += 1;
                var index = word[^i] - 'a';
                ref var child = ref node.Children[index];
                lastNodeCreated = child == null;
                node = child ??= new();
            }

            result += lastNodeCreated ? word.Length + 1 : 0;
            node.IsEnd = lastNodeCreated;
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