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

        string GetAnswer(string word)
        {
            var answer = "".AsSpan();
            var span = word.AsSpan();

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

            for (var i = 1; i <= span.Length; i++)
            {
                var candidate = span[..i];
                if (!answer.IsEmpty && candidate.Length > answer.Length)
                    return answer;

                node = node.Children[span[i - 1] - 'a'];
                if (node.PrefixEndCount != 0)
                    continue;

                if (answer.IsEmpty || ShortestOrSmallest(candidate, answer))
                    answer = candidate;
            }

            return answer;
        }

        static bool ShortestOrSmallest(
            ReadOnlySpan<char> candidate,
            ReadOnlySpan<char> answer) =>
            candidate.Length < answer.Length ||
            candidate.Length == answer.Length &&
            candidate.CompareTo(answer, Ordinal) < 0;
    }
}

public class TrieNode
{
    public int PrefixEndCount;

    public LowercaseEnglishLetters Children;

    public void AddAllSuffixes(string word)
    {
        var span = word.AsSpan();

        while (!span.IsEmpty)
        {
            this.Add(span);
            span = span.Slice(1);
        }
    }

    public void RemoveAllSuffixes(string word)
    {
        var span = word.AsSpan();

        while (!span.IsEmpty)
        {
            this.Remove(span);
            span = span.Slice(1);
        }
    }

    public void Add(ReadOnlySpan<char> word)
    {
        var node = this;
        node.PrefixEndCount += 1;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();
            node.PrefixEndCount += 1;
        }
    }

    public void Remove(ReadOnlySpan<char> word)
    {
        var node = this;
        node.PrefixEndCount -= 1;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'];
            node.PrefixEndCount -= 1;
        }
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}