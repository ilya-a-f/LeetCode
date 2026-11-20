public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        if (t.Length < s.Length)
            return CountSubstrings(t, s);

        var result = 0;
        var root = new TrieNode();

        for (var i = 0; i < t.Length; i++)
            root.Insert(t.AsSpan(i..));

        for (var i = 0; i < s.Length; i++)
            Count(s.AsSpan(i..), root, false);

        return result;

        void Count(ReadOnlySpan<char> span,
            TrieNode node, bool hasDiff)
        {
            result += hasDiff ? node.Count : 0;

            if (span.IsEmpty)
                return;

            var curr = node[span[0]];

            if (curr != null)
                Count(span[1..], curr, hasDiff);

            if (hasDiff)
                return;

            foreach (var next in node.Children)
            {
                if (next != null && next != curr)
                    Count(span[1..], next, true);
            }
        }
    }
}

public class TrieNode
{
    public int Count;

    public LowercaseEnglishLetters Children;

    public ref TrieNode this[char c] => ref Children[c - 'a'];

    public void Insert(ReadOnlySpan<char> span)
    {
        var node = this;

        foreach (var c in span)
        {
            node = node[c] ??= new();
            node.Count += 1;
        }
    }

    const int Size = 'z' - 'a' + 1;
    [System.Runtime.CompilerServices.InlineArray(Size)]
    public struct LowercaseEnglishLetters { TrieNode _element; }
}