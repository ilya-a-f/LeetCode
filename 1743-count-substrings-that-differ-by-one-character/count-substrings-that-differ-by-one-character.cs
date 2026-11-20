public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        if (t.Length < s.Length)
            return CountSubstrings(t, s);

        var result = 0;
        var root = new TrieNode();

        for (var start = 0; start < t.Length; start++)
            InsertSuffix(t.AsSpan(start..), root);

        for (var start = 0; start < s.Length; start++)
            CountMatches(s.AsSpan(start..), root);

        return result;

        void InsertSuffix(ReadOnlySpan<char> suffix, TrieNode node)
        {
            foreach (var c in suffix)
            {
                node = node[c] ??= new();
                node.Occurrences += 1;
            }
        }

        void CountMatches(ReadOnlySpan<char> remaining,
            TrieNode node, bool hasMismatch = false)
        {
            if (hasMismatch)
                result += node.Occurrences;

            if (remaining.IsEmpty)
                return;

            var matchChild = node[remaining[0]];

            if (matchChild != null)
                CountMatches(remaining[1..], matchChild, hasMismatch);

            if (hasMismatch)
                return;

            foreach (var mismatchChild in node.Children)
            {
                if (mismatchChild != null &&
                    mismatchChild != matchChild)
                    CountMatches(remaining[1..], mismatchChild, true);
            }
        }
    }
}

public class TrieNode
{
    public int Occurrences;

    public ArrayOfLowerEnglishLetters Children;

    public ref TrieNode this[char c] => ref Children[c - 'a'];

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct ArrayOfLowerEnglishLetters { TrieNode _element; }
}