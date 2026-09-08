public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var result = 0;
        var root = new TrieNode();

        foreach (var word in words)
        {
            var node = root;
            var lastNodeJustCreated = false;

            for (var i = 1; i <= word.Length; i++)
            {
                if (node.IsUniquePrefixEnd)
                {
                    result -= i;
                    node.IsUniquePrefixEnd = false;
                }

                var index = word[^i] - 'a';
                ref var child = ref node.Children[index];
                lastNodeJustCreated = child is null;
                node = child ??= new();
            }

            if (lastNodeJustCreated)
            {
                result += word.Length + 1;
                node.IsUniquePrefixEnd = true;
            }
        }

        return result;
    }
}

public class TrieNode
{
    public bool IsUniquePrefixEnd;

    public LowercaseEnglishLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}