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
            var span = arr[i].AsSpan();

            while (!span.IsEmpty)
            {
                trie.Add(span, i);
                span = span[1..];
            }
        }

        // build result
        for (var i = 0; i < n; i++)
        {
            var answer = "".AsSpan();
            var span = arr[i].AsSpan();

            while (!span.IsEmpty)
            {
                answer = TryPrefixes(trie, span, answer, i);
                if (answer.Length == 1 && answer[0] == 'a')
                    break;

                span = span[1..];
            }

            result[i] = new string(answer);
        }

        return result;
    }

    CharSpan TryPrefixes(TrieNode node, CharSpan span, CharSpan answer, int wordId)
    {
        for (var len = 1; len <= span.Length; len++)
        {
            if (!answer.IsEmpty && answer.Length < len)
                break;

            var candidate = span[..len];
            var nextLetter = candidate[len - 1];
            node = node.Children[nextLetter - 'a'];

            if (node.DistinctWordCount == 1)
            {
                if (ShortestOrSmallest(candidate, answer))
                    answer = candidate;

                break;
            }
        }

        return answer;
    }

    bool ShortestOrSmallest(CharSpan candidate, CharSpan current) =>
        current.Length == 0 ||
        current.Length > candidate.Length ||
        current.Length == candidate.Length &&
        candidate.CompareTo(current, Ordinal) < 0;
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