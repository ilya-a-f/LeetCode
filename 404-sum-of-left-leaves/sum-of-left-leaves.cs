public class Solution
{
    public int SumOfLeftLeaves(TreeNode root)
    {
        var result = 0;
        var stack = new Stack<(TreeNode node, bool isLeft)>();
        stack.Push((root, false));

        while (stack.Any())
        {
            var (node, isLeft) = stack.Pop();

            if (isLeft && node.left is null && node.right is null)
                result += node.val;

            if (node.left is not null)
                stack.Push((node.left, true));

            if (node.right is not null)
                stack.Push((node.right, false));
        }

        return result;
    }
}