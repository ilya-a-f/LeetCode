public class Solution
{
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

    public string LongestWord(string[] words)
    {
        var root = new Node() { IsEnd = true };
        var result = string.Empty;

        foreach (var word in words)
            root.Add(word);

        FindLongestWord(string.Empty, root);
        return result;

        void FindLongestWord(string current, Node node)
        {
            if (!node.IsEnd)
                return;

            if (result.Length < current.Length ||
                result.Length == current.Length &&
                result.CompareTo(current) > 0)
                result = current;

            foreach (var (c, child) in node.Children)
                FindLongestWord(current + c, child);
        }
    }
}