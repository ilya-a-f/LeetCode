public class Solution
{
    public class Node
    {
        public bool IsEnd = false;
        public Dictionary<char, Node> children = new();

        public Node GetChild(char c) =>
            children.TryGetValue(c, out var child) ?
                child : children[c] = new();
    }

    public bool PhonePrefix(string[] numbers)
    {
        var root = new Node();

        foreach (var number in numbers)
        {
            var node = root;

            foreach (var c in number)
            {
                if (node.IsEnd)
                    return false;
                else
                    node = node.GetChild(c);
            }

            if (node.IsEnd || node.children.Any())
                return false;
            else
                node.IsEnd = true;
        }

        return true;
    }
}