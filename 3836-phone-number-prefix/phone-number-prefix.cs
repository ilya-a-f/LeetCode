public class Solution
{
    public class Node
    {
        public bool IsEnd = false;
        public Dictionary<char, Node> children = new();

        public Node GetChild(char c) =>
            children[c] = children.GetValueOrDefault(c) ?? new();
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

            if (node.children.Any() || node.IsEnd)
                return false;

            node.IsEnd = true;
        }

        return true;
    }
}