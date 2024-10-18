public class Solution
{
    public int MaxDepth(TreeNode root)
    {
        var stack = new Stack<(TreeNode node, int depth)>();
        stack.Push((root, 1));
        var maxDepth = 0;

        while (stack.TryPop(out var pop))
        {
            if (pop is var (node, depth) && node is not null)
            {
                maxDepth = Math.Max(maxDepth, depth);
                stack.Push((node.right, depth + 1));
                stack.Push((node.left, depth + 1));
            }
        }

        return maxDepth;
    }
}