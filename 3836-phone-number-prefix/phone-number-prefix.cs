public class Solution
{
    public class Node
    {
        public bool IsEnd { get; set; }

        public Dictionary<char, Node> Children { get; } = new();

        public Node GetOrAddChild(char c) =>
            Children.TryGetValue(c, out var child) ?
                child : Children[c] = new();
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

                node = node.GetOrAddChild(c);
            }

            if (node.IsEnd || node.Children.Any())
                return false;

            node.IsEnd = true;
        }

        return true;
    }
}