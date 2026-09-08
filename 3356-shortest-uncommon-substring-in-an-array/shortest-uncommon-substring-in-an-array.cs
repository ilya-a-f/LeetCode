using static System.StringComparison;
using CharSpan = System.ReadOnlySpan<char>;

public class Solution
{
    public string[] ShortestSubstrings(string[] arr)
    {
        var n = arr.Length;
        var trie = new TrieNode();
        var result = new string[n];

        // fill trie
        for (var i = 0; i < n; i++)
        {
            var suffix = arr[i].AsSpan();

            while (!suffix.IsEmpty)
            {
                trie.Add(suffix, i);
                suffix = suffix[1..];
            }
        }

        // build result
        for (var i = 0; i < n; i++)
        {
            var answer = "".AsSpan();
            var suffix = arr[i].AsSpan();

            while (!suffix.IsEmpty)
            {
                answer = TryPrefixes(trie, suffix, answer, i);
                suffix = suffix[1..];
            }

            result[i] = new string(answer);
        }

        return result;
    }

    CharSpan TryPrefixes(TrieNode node, CharSpan suffix, CharSpan answer, int wordId)
    {
        for (var len = 1; len <= suffix.Length; len++)
        {
            if (!answer.IsEmpty && answer.Length < len)
                break;

            var prefix = suffix[..len];
            var nextLetter = prefix[len - 1];
            node = node.Children[nextLetter - 'a'];

            if (node.DistinctWordCount == 1)
            {
                answer = ShorterSmaller(answer, prefix);
                break;
            }
        }

        return answer;
    }

    CharSpan ShorterSmaller(CharSpan bestSoFar, CharSpan candidate) =>
        bestSoFar.Length == 0 ||
        bestSoFar.Length > candidate.Length ||
        bestSoFar.Length == candidate.Length &&
        candidate.CompareTo(bestSoFar, Ordinal) < 0 ? candidate : bestSoFar;
}

public class TrieNode
{
    public int LastWordId = -1;
    public int DistinctWordCount = 0;
    public LowercaseEnglishLetters Children;

    public void Add(CharSpan word, int wordId)
    {
        var node = this;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();

            if (node.LastWordId != wordId)
            {
                node.LastWordId = wordId;
                node.DistinctWordCount += 1;
            }
        }
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}