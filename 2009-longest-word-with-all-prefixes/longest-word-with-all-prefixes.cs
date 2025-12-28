public class Solution
{
    public class Node
    {
        public bool IsEnd { get; set; }

        public Dictionary<char, Node> Children { get; } = new();

        public void Add(ReadOnlySpan<char> word)
        {
            var node = this;

            while (!word.IsEmpty)
            {
                if (!node.Children.TryGetValue(word[0], out var child))
                    node.Children[word[0]] = child = new();
                
                word = word[1..];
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
        
        FindLongestWord(root, string.Empty);
        return result;

        void FindLongestWord(Node node, string current)
        {
            if (!node.IsEnd)
                return;

            if (result.Length < current.Length ||
                result.Length == current.Length &&
                result.CompareTo(current) > 0)
                result = current;

            foreach (var (chr, child) in node.Children)
                FindLongestWord(child, current + chr);
        }
    }
}