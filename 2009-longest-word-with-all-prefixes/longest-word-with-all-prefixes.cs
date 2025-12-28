public class Solution
{
    public class Node
    {
        public bool IsEnd { get; set; }

        public SortedDictionary<char, Node> Children { get; } = new();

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

            if (IsLongerAndSmaller(buffer, result))
                result = buffer.ToString();

            foreach (var (c, child) in node.Children)
            {
                buffer.Append(c);
                FindLongestWord(child);
                buffer.Length -= 1;
            }
        }
    }

    static bool IsLongerAndSmaller(StringBuilder buffer, string result)
    {
        if (buffer.Length > result.Length)
            return true;

        if (buffer.Length < result.Length)
            return false;

        var i = 0;
        while (i < result.Length && buffer[i] == result[i])
            i++;

        return i < result.Length && buffer[i] < result[i];
    }
}