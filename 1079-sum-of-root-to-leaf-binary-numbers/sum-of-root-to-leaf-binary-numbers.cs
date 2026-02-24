public class Solution
{
    public int SumRootToLeaf(TreeNode root)
    {
        var result = 0;
        var nodes = new Stack<TreeNode>();
        var values = new Stack<int>();

        if (root != null)
        {
            nodes.Push(root);
            values.Push(0);
        }

        while (nodes.Any())
        {
            var node = nodes.Pop();
            var value = values.Pop();
            value = (value << 1) + node.val;

            if (node.left == null && node.right == null)
            {
                result += value;
            }

            if (node.left != null)
            {
                nodes.Push(node.left);
                values.Push(value);
            }

            if (node.right != null)
            {
                nodes.Push(node.right);
                values.Push(value);
            }
        }

        return result;
    }
}