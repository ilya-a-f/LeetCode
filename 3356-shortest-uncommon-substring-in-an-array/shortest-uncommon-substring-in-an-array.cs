using static System.StringComparison;

public class Solution
{
    public string[] ShortestSubstrings(string[] arr)
    {
        var trie = new TrieNode();
        foreach (var word in arr)
            trie.AddAllSuffixes(word);

        return Array.ConvertAll(arr, word =>
        {
            trie.RemoveAllSuffixes(word);
            var answer = GetAnswer(word);
            trie.AddAllSuffixes(word);
            return answer;
        });

        string GetAnswer(ReadOnlySpan<char> span)
        {
            var answer = "".AsSpan();

            while (!span.IsEmpty)
            {
                answer = TryPrefix(span, answer);
                span = span.Slice(1);
            }

            return new string(answer);

        }

        ReadOnlySpan<char> TryPrefix(ReadOnlySpan<char> span, ReadOnlySpan<char> answer)
        {
            var node = trie;

            for (var len = 1; len <= span.Length; len++)
            {
                if (!answer.IsEmpty && len > answer.Length)
                    break;

                var candidate = span[..len];
                var lastLetter = candidate[len - 1];
                node = node.Children[lastLetter - 'a'];

                if (node.PrefixEndCount == 0 &&
                    ShortestOrSmallest(candidate, answer))
                    answer = candidate;
            }

            return answer;
        }
    }

    bool ShortestOrSmallest(ReadOnlySpan<char> candidate, ReadOnlySpan<char> current) =>
        current.Length == 0 ||
        current.Length > candidate.Length ||
        current.Length == candidate.Length && candidate.CompareTo(current, Ordinal) < 0;
}

public class TrieNode
{
    public int PrefixEndCount;

    public LowercaseEnglishLetters Children;

    public void AddAllSuffixes(ReadOnlySpan<char> span)
    {
        while (!span.IsEmpty)
        {
            this.Add(span);
            span = span[1..];
        }
    }

    public void RemoveAllSuffixes(ReadOnlySpan<char> span)
    {
        while (!span.IsEmpty)
        {
            this.Remove(span);
            span = span[1..];
        }
    }

    public void Add(ReadOnlySpan<char> word)
    {
        var node = this;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();
            node.PrefixEndCount += 1;
        }
    }

    public void Remove(ReadOnlySpan<char> word)
    {
        var node = this;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'];
            node.PrefixEndCount -= 1;
        }
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}