using static System.StringComparison;
using SpanChar = System.ReadOnlySpan<char>;

public class Solution
{
    public string[] ShortestSubstrings(string[] arr)
    {
        var n = arr.Length;
        var trie = new TrieNode();
        var result = new string[n];

        for (var i = 0; i < n; i++)
            trie.AddSuffixes(arr[i], i);

        for (var i = 0; i < n; i++)
        {
            var answer = "".AsSpan();
            var suffix = arr[i].AsSpan();

            while (!suffix.IsEmpty)
            {
                answer = CheckPrefixes(trie, suffix, answer, i);
                suffix = suffix[1..];
            }

            result[i] = new string(answer);
        }

        return result;
    }

    SpanChar CheckPrefixes(TrieNode node, SpanChar suffix, SpanChar answer, int wordId)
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

    SpanChar ShorterSmaller(SpanChar bestSoFar, SpanChar candidate) =>
        bestSoFar.Length == 0 ||
        candidate.Length < bestSoFar.Length ||
        candidate.Length == bestSoFar.Length &&
        candidate.CompareTo(bestSoFar, Ordinal) < 0 ? candidate : bestSoFar;
}

public class TrieNode
{
    public int LastWordId = -1;
    public int DistinctWordCount = 0;
    public LowercaseEnglishLetters Children;

    public void AddSuffixes(SpanChar suffix, int wordId)
    {
        while (!suffix.IsEmpty)
        {
            Add(suffix, wordId);
            suffix = suffix[1..];
        }
    }

    public void Add(SpanChar span, int wordId)
    {
        var node = this;

        foreach (var c in span)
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