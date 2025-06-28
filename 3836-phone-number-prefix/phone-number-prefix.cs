public class Node
{
    public bool End = false;
    public bool HasChild = false;
    public Node[] children = new Node[10];
}

public class Solution
{
    public bool PhonePrefix(string[] numbers)
    {
        var trie = new Node();

        foreach (var number in numbers)
            if (!Add(trie, number))
                return false;

        return true;
    }

    public bool Add(Node node, ReadOnlySpan<char> path)
    {
        if (node.End)
            return false;

        if (path.Length == 0)
        {
            node.End = true;
            return !node.HasChild;
        }

        var digit = path[0] - '0';
        node.children[digit] ??= new();
        node.HasChild = true;
        var next = node.children[digit];
        return Add(next, path[1..]);
    }
}