public class Solution
{
    const int MaxEdits = 2;

    public IList<string> TwoEditWords(string[] queries, string[] dictionary)
    {
        var root = new TrieNode();
        var result = new List<string>();

        foreach (var word in dictionary)
            root.Add(word);

        foreach (var query in queries)
        {
            if (TryFind(root, query, MaxEdits))
                result.Add(query);
        }

        return result;

        bool TryFind(TrieNode node, ReadOnlySpan<char> word, int edits)
        {
            if (word.IsEmpty)
                return node.IsEnd;

            int idx = word[0] - 'a';    // map char to direct array index

            // Try exact match (no edit consumed); O(1) array access vs O(1)-amortized dictionary lookup
            var exact = node.Children[idx];
            if (exact != null && TryFind(exact, word[1..], edits))
                return true;

            if (edits == 0)
                return false;

            // Try all 26 substitutions; iterating a fixed array avoids Dictionary enumerator allocation
            for (int i = 0; i < 26; i++)
            {
                if (i == idx) continue;             // skip exact char — already tried above
                var child = node.Children[i];
                if (child != null && TryFind(child, word[1..], edits - 1))
                    return true;
            }

            return false;
        }
    }
}

public class TrieNode
{
    public bool IsEnd { get; set; }

    // Fixed 26-slot array: O(1) guaranteed access, no hashing, no enumerator allocation
    public TrieNode[] Children { get; } = new TrieNode[26];

    public void Add(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            int idx = c - 'a';
            node.Children[idx] ??= new TrieNode();  // create child only when absent
            node = node.Children[idx];
        }

        node.IsEnd = true;
    }
}