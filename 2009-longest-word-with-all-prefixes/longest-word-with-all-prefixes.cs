public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public class Node
    {
        public string Word { get; set; }

        public Node[] Children { get; } = new Node[Size];

        public void Add(string word)
        {
            var node = this;

            foreach (var c in word)
            {
                node.Children[c - 'a'] ??= new();
                node = node.Children[c - 'a'];
            }

            node.Word = word;
        }
    }

    public string LongestWord(string[] words)
    {
        var root = new Node() { Word = string.Empty };
        var result = string.Empty;

        foreach (var word in words)
            root.Add(word);

        FindLongestWord(root);
        return result;

        void FindLongestWord(Node node)
        {
            if (node?.Word == null)
                return;

            if (result.Length < node.Word.Length)
                result = node.Word;

            foreach (var child in node.Children)
            {
                if (child != null)
                    FindLongestWord(child);
            }
        }
    }
}