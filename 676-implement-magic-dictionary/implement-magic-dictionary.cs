public class MagicDictionary
{
    Node root = new();

    public MagicDictionary() { }

    public void BuildDict(string[] dictionary)
    {
        foreach (var word in dictionary)
            root.Add(word);
    }

    public bool Search(string searchWord)
    {
        return Dfs(searchWord, root, false);

        static bool Dfs(ReadOnlySpan<char> word, Node node, bool foundDiff)
        {
            if (word.IsEmpty)
                return node.IsEnd && foundDiff;

            // exact match
            if (node.Children.TryGetValue(word[0], out var child)
                && Dfs(word[1..], child, foundDiff))
                return true;

            if (foundDiff)
                return false;

            // exactly one character different
            foreach (var (key, value) in node.Children)
            {
                if (key != word[0] && Dfs(word[1..], value, true))
                    return true;
            }

            return false;
        }
    }
}

public class Node
{
    public bool IsEnd { get; set; }  

    public Dictionary<char, Node> Children { get; } = new(4);  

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