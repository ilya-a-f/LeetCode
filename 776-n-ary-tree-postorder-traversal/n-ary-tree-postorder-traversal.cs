public class Solution
{
    public IList<int> Postorder(Node root)
    {
        if (root == null)
            return [];

        var stack = new Stack<(Node, int)>();
        var result = new List<int>();
        stack.Push((root, 0));

        while (stack.TryPop(out var next))
        {
            var (node, n) = next;

            if (n < node.children.Count)
            {
                stack.Push((node, n + 1));
                stack.Push((node.children[n], 0));
            }
            else
            {
                result.Add(node.val);
            }
        }

        return result;
    }
}