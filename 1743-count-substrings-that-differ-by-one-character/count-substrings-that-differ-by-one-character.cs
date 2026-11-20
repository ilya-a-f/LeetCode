public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var result = 0;
        var root = new TrieNode();

        for (var i = 0; i < t.Length; i++)
            Insert(t.AsSpan(i..), root);

        for (var j = 0; j < s.Length; j++)
            Count(s.AsSpan(j..), root);

        return result;

        void Insert(ReadOnlySpan<char> span, TrieNode node)
        {
            foreach (var c in span)
            {
                node = node[c] ??= new();
                node.Count += 1;
            }
        }

        void Count(ReadOnlySpan<char> span,
            TrieNode node, bool hasDiff = false)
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

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _element; }
}