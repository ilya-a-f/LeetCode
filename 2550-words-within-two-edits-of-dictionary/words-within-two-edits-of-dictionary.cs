public class Solution
{
    const int MaxEdits = 2;

    public IList<string> TwoEditWords(string[] queries, string[] dictionary)
    {
        var root = new TrieNode();
        var result = new List<string>();

        foreach (var word in dictionary)
        {
            root.Add(word);
        }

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

            if (node.Children.TryGetValue(word[0], out var child)
                && TryFind(child, word[1..], edits))
                return true;

            if (edits == 0)
                return false;

            foreach (var (key, value) in node.Children)
            {
                if (key == word[0])
                    continue;

                if (TryFind(value, word[1..], edits - 1))
                    return true;
            }

            return false;
        }
    }
}

public class TrieNode
{
    public bool IsEnd { get; set; }

    public Dictionary<char, TrieNode> Children { get; } = new();

    public void Add(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            if (!node.Children.TryGetValue(c, out var child))
                node.Children[c] = child = new();

            node = child;
        }

        node.IsEnd = true;
    }
}