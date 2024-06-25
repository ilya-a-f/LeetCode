public class Solution
{
    public TreeNode BstToGst(TreeNode root)
    {
        var sum = 0;
        var node = root;
        var nodes = new Stack<TreeNode>();

        while (node != null || nodes.Any())
        {
            while (node != null)
            {
                nodes.Push(node);
                node = node.right;
            }

            node = nodes.Pop();
            sum = node.val += sum;
            node = node.left;
        }

        return root;
    }
}