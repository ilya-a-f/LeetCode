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

            for (var i = 0; i < word.Length; i++)
            for (var j = i + 1; j <= word.Length; j++)
            {
                var prefix = word.AsSpan(i..j);
                if (!answer.IsEmpty && prefix.Length > answer.Length)
                    break;

                answer = TryPrefix(prefix, answer);
            }

            return new string(answer);
        }

        ReadOnlySpan<char> TryPrefix(ReadOnlySpan<char> prefix, ReadOnlySpan<char> answer)
        {
            var node = trie;

            foreach (var c in prefix)
            {
                node = node.Children[c - 'a'];
                if (node.PrefixEndCount != 0)
                    continue;

                if (answer.IsEmpty || ShortestOrSmallest(prefix, answer))
                    answer = prefix;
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