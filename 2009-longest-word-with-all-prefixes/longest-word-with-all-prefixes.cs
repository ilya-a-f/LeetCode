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
        var buffer = new StringBuilder();
        var result = string.Empty;

        foreach (var word in words)
            root.Add(word);
        
        FindLongestWord(root);        
        return result;

        void FindLongestWord(Node node)
        {
            if (!node.IsEnd)
                return;

            if (result.Length < buffer.Length ||
                result.Length == buffer.Length &&
                result.CompareTo(buffer.ToString()) > 0)
                result = buffer.ToString();

            foreach (var (chr, child) in node.Children)
            {
                buffer.Append(chr);
                FindLongestWord(child);
                buffer.Length -= 1;
            }
        }
    }
}