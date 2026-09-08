using static System.StringComparison;

public class Solution
{
    public string[] ShortestSubstrings(string[] arr)
    {
        var trie = new TrieNode();

        for (var i = 0; i < arr.Length; i++)
            AddAllSuffixes(trie, arr[i], i);

        var result = new string[arr.Length];

        for (var i = 0; i < arr.Length; i++)
        {
            var answer = "".AsSpan();
            var span = arr[i].AsSpan();

            for (; !span.IsEmpty; span = span[1..])
                answer = TryPrefixes(span, answer, i);

            result[i] = new string(answer);
        }

        return result;

        ReadOnlySpan<char> TryPrefixes(ReadOnlySpan<char> span, ReadOnlySpan<char> answer, int wordId)
        {
            var node = trie;

            for (var len = 1; len <= span.Length; len++)
            {
                if (!answer.IsEmpty && answer.Length < len)
                    break;

                var candidate = span[..len];
                var nextLetter = candidate[len - 1];
                node = node.Children[nextLetter - 'a'];

                var isUncommon = node.DistinctWordCount == 0 ||
                    (node.DistinctWordCount == 1 && node.LastWordId == wordId);

                if (isUncommon && ShortestOrSmallest(candidate, answer))
                    answer = candidate;
            }

            return answer;
        }
    }

    public void AddAllSuffixes(TrieNode trie, ReadOnlySpan<char> span, int wordId)
    {
        for (; !span.IsEmpty; span = span[1..])
            trie.Add(span, wordId);
    }

    bool ShortestOrSmallest(ReadOnlySpan<char> candidate, ReadOnlySpan<char> current) =>
        current.Length == 0 ||
        current.Length > candidate.Length ||
        current.Length == candidate.Length && candidate.CompareTo(current, Ordinal) < 0;
}

public class TrieNode
{
    public int DistinctWordCount;
    public int LastWordId = -1;

    public LowercaseEnglishLetters Children;

    public void Add(ReadOnlySpan<char> word, int wordId)
    {
        var node = this;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();

            if (node.LastWordId != wordId)
            {
                node.DistinctWordCount += 1;
                node.LastWordId = wordId;
            }
        }
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}