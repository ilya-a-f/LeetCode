public class Solution
{
    public class Node
    {
        public int Index { get; set; } = int.MaxValue;
        public int Length { get; set; } = int.MaxValue;
        public Dictionary<char, Node> Children { get; } = new();
    }

    public int[] StringIndices(string[] wordsContainer, string[] wordsQuery)
    {
        var root = new Node();

        for (var i = 0; i < wordsContainer.Length; i++)
            AddReversed(root, wordsContainer[i], i);

        return Array.ConvertAll(wordsQuery, query => FindAnswer(root, query));
    }

    public static void AddReversed(Node node, string word, int index)
    {
        UpdateNodeProperties(node, word.Length, index);

        for (var i = 1; i <= word.Length; i++)
        {
            var chr = word[^i];

            if (!node.Children.TryGetValue(chr, out var child))
                node.Children[chr] = child = new();

            UpdateNodeProperties(child, word.Length, index);
            node = child;
        }
    }

    public static void UpdateNodeProperties(Node node, int length, int index)
    {
        if (node.Length > length || node.Length == length && node.Index > index)
        {
            node.Length = length;
            node.Index = index;
        }
    }

    public static int FindAnswer(Node node, string query)
    {
        var answer = node.Index;

        for (var i = 1; i <= query.Length; i++)
        {
            var chr = query[^i];

            if (!node.Children.TryGetValue(chr, out var child))
                break;

            answer = child.Index;
            node = child;
        }

        return answer;
    }
}