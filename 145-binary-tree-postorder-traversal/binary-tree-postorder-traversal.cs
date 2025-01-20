public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        var stack = new Stack<TreeNode>();
        var result = new List<int>();
        TreeNode last = null;
        PushLeftNodes(root);

        while (stack.TryPeek(out var node))
        {
            if (node.right == last || node.right == null)
                result.Add((last = stack.Pop()).val);
            else
                PushLeftNodes(node.right);
        }

        return result;

        void PushLeftNodes(TreeNode node)
        {
            for (; node != null; node = node.left)
                stack.Push(node);
        }
    }
}