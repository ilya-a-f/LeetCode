public class Solution
{
    public IList<int> Postorder(Node root)
    {
        var result = new List<int>();
        var stack = new Stack<(Node, int)>();
        if (root != null) stack.Push((root, 0));

        while (stack.TryPop(out var next))
        {
            var (node, n) = next;

            if (node.children.Count == n)
            {
                result.Add(node.val);
            }
            else
            {
                stack.Push((node, n + 1));
                stack.Push((node.children[n], 0));
            }
        }

        return result;
    }
}