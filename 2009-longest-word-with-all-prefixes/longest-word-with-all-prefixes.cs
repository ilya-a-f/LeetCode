public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public class Node
    {
        public string Word { get; set; }
        public Node[] Children { get; } = new Node[Size];
        public SortedSet<int> ActiveChildren { get; } = new SortedSet<int>(); // Track non-null children in sorted order

        public void Add(string word)
        {
            var node = this;

            foreach (var c in word)
            {
                int idx = c - 'a';
                if (node.Children[idx] == null)
                {
                    node.Children[idx] = new();
                    node.ActiveChildren.Add(idx); // O(log k) insertion maintaining sorted order
                }
                node = node.Children[idx];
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

            // Update result: lexicographically smallest among longest due to sorted iteration
            if (result.Length < node.Word.Length || 
                (result.Length == node.Word.Length && string.Compare(node.Word, result, StringComparison.Ordinal) < 0))
                result = node.Word;

            // Iterate only actual children (2-5 typical) instead of all 26 positions
            foreach (var childIdx in node.ActiveChildren)
            {
                FindLongestWord(node.Children[childIdx]);
            }
        }
    }
}