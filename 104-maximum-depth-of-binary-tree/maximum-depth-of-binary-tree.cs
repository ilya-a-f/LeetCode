public class Solution
{
    public int MaxDepth(TreeNode root)
    {
        var maxDepth = 0;
        var stack = new Stack<(TreeNode node, int depth)>();

        if (root != null)
            stack.Push((root, 1));

        while (stack.Any())
        {
            var (node, depth) = stack.Pop();
            maxDepth = Math.Max(maxDepth, depth);

            if (node.right != null)
                stack.Push((node.right, depth + 1));

            if (node.left != null)
                stack.Push((node.left, depth + 1));
        }

        return maxDepth;
    }
}