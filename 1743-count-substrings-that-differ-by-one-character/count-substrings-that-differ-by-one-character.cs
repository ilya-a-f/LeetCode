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

        bool CountSingleDiff(
            ReadOnlySpan<char> span,
            TrieNode node, bool hasDiff = false)
        {
            if (span.IsEmpty)
            {
                if (hasDiff && node != null)
                    result += node.Count;

                return hasDiff;
            }
            
            var next = node[span[0]];

            if (next != null && CountSingleDiff(span[1..], next, hasDiff))
                return true;

            if (hasDiff)
                return false;
            
            foreach (var c in node.Children)
            {
                if (c != null && c != next)
                    CountSingleDiff(span[1..], c, true);
            }

            return false;
        }
    }
}

public class TrieNode
{
    public int Count;
    public LowercaseEnglishLetters Children;

    public void Add(ReadOnlySpan<char> span)
    {
        var node = this;

        foreach (var c in span)
            node = node[c] ??= new();
        
        node.Count += 1;
    }

    public TrieNode this[char c]
    {
        get => Children[c - 'a'];
        set => Children[c - 'a'] = value;
    }

    const int Size = 'z' - 'a' + 1;
    [System.Runtime.CompilerServices.InlineArray(Size)]
    public struct LowercaseEnglishLetters { TrieNode _element; }
}