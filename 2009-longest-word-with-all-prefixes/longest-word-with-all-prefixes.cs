public class Solution
{
    const char From = 'a';
    const char To   = 'z';

    public class Node
    {
        public bool IsEnd { get; set; }

        public string Word { get; set; }

        public Node[] Children { get; } = new Node[To - From + 1];

        public void Add(string word)
        {
            var node = this;

            foreach (var c in word)
            {
                node.Children[c - 'a'] ??= new();
                node = node.Children[c - 'a'];
            }

            node.IsEnd = true;
            node.Word = word;
        }
    }

    public string LongestWord(string[] words)
    {
        var root = new Node() { IsEnd = true, Word = "" };
        var result = string.Empty;

        foreach (var word in words)
            root.Add(word);

        FindLongestWord(root);
        return result;

        void FindLongestWord(Node node)
        {
            if (!node.IsEnd)
                return;

            if (result.Length < node.Word.Length)
                result = node.Word;

            for (var c = From; c <= To; c++)
            {
                var child = node.Children[c - 'a'];
                if (child != null)
                    FindLongestWord(child);
            }
        }
    }
}