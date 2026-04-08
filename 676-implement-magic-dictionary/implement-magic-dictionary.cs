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
        return Search(searchWord, root, false);
    }

    private bool Search(ReadOnlySpan<char> word, Node node, bool foundDiff)
    {
        if (word.IsEmpty)
            return node.IsEnd && foundDiff;

        // exact match
        if (node.Children.TryGetValue(word[0], out var child)
            && Search(word[1..], child, foundDiff))
            return true;

        if (foundDiff)
            return false;

        // exactly one character different
        foreach (var (key, value) in node.Children)
        {
            if (Search(word[1..], value, foundDiff: true)
                && key != word[0])
                return true;
        }

        return false;
    }
}

public class Node
{
    public bool IsEnd { get; set; }  

    public Dictionary<char, Node> Children { get; } = new();  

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