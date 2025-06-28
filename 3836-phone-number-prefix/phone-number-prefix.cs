public class Solution
{
    public class Node
    {
        public bool IsEnd = false;
        public bool HasChild => children.Any();
        public Dictionary<char, Node> children = new();
        public Node GetChild(char c) =>
            children.TryGetValue(c, out var value) ? value : children[c] = new();
    }

    public bool PhonePrefix(string[] numbers)
    {
        var trie = new Node();

        foreach (var number in numbers)
        {
            var node = trie;

            foreach (var c in number)
            {
                if (node.IsEnd)
                    return false;
                else
                    node = node.GetChild(c);
            }

            if (node.HasChild || node.IsEnd)
                return false;

            node.IsEnd = true;
        }

        return true;
    }
}