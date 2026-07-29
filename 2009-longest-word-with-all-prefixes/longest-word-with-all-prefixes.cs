public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public  class Node
    {
        public ArrayOfSizeNodes Children;

        public string Word { get; private set; }

        [System.Runtime.CompilerServices.InlineArray(Size)]
        public struct ArrayOfSizeNodes { public Node _elem; }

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
        var root = new Node();
        root.Add(string.Empty);

        foreach (var word in words)
            root.Add(word);

        var stack = new Stack<Node>();
        var result = string.Empty;
        stack.Push(root);

        while (stack.TryPop(out var node))
        {
            if (result.Length <= node.Word.Length)
                result = node.Word;

            foreach (var child in node.Children)
            {
                if (child?.Word != null)
                    stack.Push(child);
            }
        }

        return result;
    }
}