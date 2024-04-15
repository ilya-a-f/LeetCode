public class Solution
{
    public int SumNumbers(TreeNode root)
    {
        var sum = 0;
        var stack = new Stack<(TreeNode, int)>();
        stack.Push((root, 0));

        while (stack.Any())
        {
            var (node, num) = stack.Pop();
            num = num * 10 + node.val;

            if (node.left is null && node.right is null)
            {
                sum += num;
            }

            if (node.left is not null)
            {
                stack.Push((node.left, num));
            }

            if (node.right is not null)
            {
                stack.Push((node.right, num));
            }
        }

        return sum;
    }
}