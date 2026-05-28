public class Solution
{
    internal record Node
    {
        public int Index = int.MaxValue;
        public int Length = int.MaxValue;
        public Dictionary<char, Node> Children = new();
    }

    public int[] StringIndices(string[] wordsContainer, string[] wordsQuery)
    {
        var root = new Node();

        foreach (var (index, word) in wordsContainer.Index())
            AddReversed(root, index, word);

        return Array.ConvertAll(wordsQuery, query => FindAnswer(root, query));
    }

    internal static void AddReversed(Node node, int index, string word)
    {
        UpdateNodeProperties(node, word.Length, index);

        for (var i = 1; i <= word.Length; i++)
        {
            if (!node.Children.TryGetValue(word[^i], out var child))
                node.Children[word[^i]] = child = new();

            UpdateNodeProperties(child, word.Length, index);
            node = child;
        }
    }

    internal static void UpdateNodeProperties(Node node, int length, int index)
    {
        if (node.Length > length || node.Length == length && node.Index > index)
        {
            node.Length = length;
            node.Index = index;
        }
    }

    internal static int FindAnswer(Node node, string query)
    {
        var answer = node.Index;

        for (var i = 1; i <= query.Length; i++)
        {
            if (!node.Children.TryGetValue(query[^i], out var child))
                break;

            answer = child.Index;
            node = child;
        }

        return answer;
    }
}