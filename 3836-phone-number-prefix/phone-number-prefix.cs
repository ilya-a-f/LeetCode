public class Node
{
    public bool IsEnd = false;
    public bool HasChild = false;
    public Node[] children = new Node[10];
}

public class Solution
{
    public bool PhonePrefix(string[] numbers)
    {
        var trie = new Node();

        foreach (var number in numbers)
        {
            ref var node = ref trie;

            foreach (var c in number)
            {
                node.HasChild = true;
                node = ref node.children[c - '0'];
                node ??= new();
                if (node.IsEnd)
                    break;
            }

            if (node.HasChild || node.IsEnd)
                return false;

            node.IsEnd = true;
        }

        return true;
    }
}