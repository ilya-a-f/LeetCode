public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        var stack = new Stack<TreeNode>();
        var result = new List<int>();
        TreeNode last = null;
        PushLeftNodes(root);

        while (stack.TryPeek(out var peek))
        {
            if (peek.right == null || peek.right == last)
                result.Add((last = stack.Pop()).val);
            else
                PushLeftNodes(peek.right);
        }

        return result;

        void PushLeftNodes(TreeNode node)
        {
            while (node != null)
            {
                stack.Push(node);
                node = node.left;
            }
        }
    }
}