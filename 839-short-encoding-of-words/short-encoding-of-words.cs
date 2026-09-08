public class Solution
{
    public int MinimumLengthEncoding(string[] words)
    {
        var resultLength = 0;
        var root = new TrieNode();

        foreach (var word in words)
        {
            var node = root;
            var isUniqueSuffix = false;

            for (var suffix = 1; suffix <= word.Length; suffix++)
            {
                if (node.IsWordEnd)
                {
                    resultLength -= suffix;
                    node.IsWordEnd = false;
                }

                var letter = word[^suffix] - 'a';
                ref var child = ref node.Children[letter];
                isUniqueSuffix = child is null;
                node = child ??= new();
            }

            if (isUniqueSuffix)
            {
                resultLength += word.Length + 1;
                node.IsWordEnd = true;
            }
        }

        return resultLength;
    }
}

public class TrieNode
{
    public bool IsWordEnd;

    public LowercaseEnglishLetters Children;

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}