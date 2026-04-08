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

        var exactly = node.Children.GetValueOrDefault(word[0]);
        var option1 = exactly != null && Search(word[1..], exactly, foundDiff);
        var option2 = false;

        if (!foundDiff)
        {
            foreach (var (key, value) in node.Children)
            {
                if (key == word[0])
                    continue;

                option2 |= Search(word[1..], value, true);
            }
        }

        return option1 || option2;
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