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
        // track comparison state (smaller / decided) OUTSIDE the loop so that
        // the first differing character permanently determines the lexicographic
        // relationship, instead of being recomputed (and lost) every iteration.
        var smaller = answer.IsEmpty;
        var decided = answer.IsEmpty;

        for (var len = 1; len <= suffix.Length; len++)
        {
            if (!answer.IsEmpty && answer.Length < len)
                break;

            var prefix = suffix[..len];
            var nextLetter = prefix[len - 1];
            node = node.Children[nextLetter - 'a'];

            // only update the comparison result while it is still "tied";
            // once decided, keep the previously determined outcome.
            if (!decided)
            {
                if (nextLetter < answer[len - 1])
                {
                    smaller = true;
                    decided = true;
                }
                else if (nextLetter > answer[len - 1])
                {
                    smaller = false;
                    decided = true;
                }
            }

            // FIX: only allow a lexicographic-based early break once the prefix
            // has reached the SAME length as the current answer. A strictly
            // shorter unique substring always wins regardless of characters,
            // so we must not bail out early while len < answer.Length.
            if (!answer.IsEmpty && decided && !smaller && len == answer.Length)
                break;

            if (node.DistinctWordCount == 1)
            {
                // FIX: a candidate strictly shorter than the current answer
                // always wins (length has priority over lexicographic order);
                // only fall back to the lexicographic "smaller" flag when the
                // lengths are equal.
                if (len < answer.Length || smaller)
                    answer = prefix;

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