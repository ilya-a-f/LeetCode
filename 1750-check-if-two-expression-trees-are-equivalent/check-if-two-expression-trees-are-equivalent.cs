public class Solution
{
    public bool CheckEquivalence(Node root1, Node root2)
    {
        var dict = new Dictionary<char, int>();
        ForEachNode(root1, ProcessNode(+1));
        ForEachNode(root2, ProcessNode(-1));
        return dict.Count == 0;

        Action<Node> ProcessNode(int delta) => node =>
        {
            if (!char.IsLetter(node.val))
                return;

            var count = dict.GetValueOrDefault(node.val);

            if ((count += delta) != 0)
                dict[node.val] = count;
            else
                dict.Remove(node.val);
        };
    }

    public void ForEachNode(Node root, Action<Node> action)
    {
        if (root == null)
            return;

        var stack = new Stack<Node>();
        stack.Push(root);

        while (stack.Any())
        {
            var node = stack.Pop();
            action(node);

            if (node.left != null)
                stack.Push(node.left);

            if (node.right != null)
                stack.Push(node.right);
        }
    }
}