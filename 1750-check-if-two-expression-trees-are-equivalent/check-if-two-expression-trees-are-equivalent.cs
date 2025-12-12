public class Solution
{
    public bool CheckEquivalence(Node root1, Node root2)
    {
        var dict = new Dictionary<char, int>();

        Action<Node> ProcessNode(int delta)
        {
            return (Node node) =>
            {
                if (char.IsLetter(node.val))
                {
                    dict.TryAdd(node.val, 0);
                    dict[node.val] += delta;

                    if (dict[node.val] == 0)
                        dict.Remove(node.val);
                }
            };
        }

        ForEachNode(root1, ProcessNode(+1));
        ForEachNode(root2, ProcessNode(-1));
        return !dict.Any();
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