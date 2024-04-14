public class Solution
{
    public int SumOfLeftLeaves(TreeNode root)
    {
        var sum = 0;
        var stack = new Stack<(TreeNode node, bool isLeft)>();
        stack.Push((root, false));

        while (stack.Any())
        {
            var (node, isLeft) = stack.Pop();

            if (isLeft && node.left is null && node.right is null)
                sum += node.val;

            if (node.left != null)
                stack.Push((node.left, true));

            if (node.right != null)
                stack.Push((node.right, false));
        }

        return sum;        
    }
}