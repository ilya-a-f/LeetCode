public class Solution
{
    public TreeNode AddOneRow(TreeNode node, int val, int depth, bool isLeft = true)
    {
        if (depth == 1)
        {
            node = new(val, isLeft ? node : null, isLeft ? null : node);
        }
        else if (node != null)
        {
            node.left = AddOneRow(node.left, val, depth - 1, isLeft: true);
            node.right = AddOneRow(node.right, val, depth - 1, isLeft: false);
        }

        return node;
    }
}