public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var result = 0;
        var root = new TrieNode();

        for (var i = 0; i <= t.Length - 1; i++)
        for (var j = i + 1; j <= t.Length; j++)
            root.Add(t.AsSpan(i..j));

        for (var i = 0; i <= s.Length - 1; i++)
        for (var j = i + 1; j <= s.Length; j++)
            CountSingleDiff(s.AsSpan(i..j), root);

        return result;

        void CountSingleDiff(ReadOnlySpan<char> span,
            TrieNode node, bool hasDiff = false)
        {
            if (span.IsEmpty)
            {
                result += hasDiff ? node.Count : 0;
                return;
            }

            var curr = node[span[0]];

            if (curr != null)
                CountSingleDiff(span[1..], curr, hasDiff);

            if (hasDiff)
                return;

            foreach (var next in node.Children)
            {
                if (next != null && next != curr)
                    CountSingleDiff(span[1..], next, true);
            }
        }
    }
}

public class TrieNode
{
    public int Count;

    public LowercaseEnglishLetters Children;

    public ref TrieNode this[char c] => ref Children[c - 'a'];

    public void Add(ReadOnlySpan<char> span)
    {
        var node = this;

        foreach (var c in span)
            node = node[c] ??= new();

        node.Count += 1;
    }

    const int Size = 'z' - 'a' + 1;
    [System.Runtime.CompilerServices.InlineArray(Size)]
    public struct LowercaseEnglishLetters { TrieNode _element; }
}