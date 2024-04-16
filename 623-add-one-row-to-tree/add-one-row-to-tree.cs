public class Solution
{
    public TreeNode AddOneRow(TreeNode node, int val, int depth, int level = 1, bool isLeft = true)
    {
        if (depth == level)
        {
            return new TreeNode(val)
            {
                left = isLeft ? node : null,
                right = isLeft ? null : node,
            };
        }

        if (node != null)
        {
            node.left = AddOneRow(node.left, val, depth, level + 1, isLeft: true);
            node.right = AddOneRow(node.right, val, depth, level + 1, isLeft: false);
        }

        return node;
    }
}