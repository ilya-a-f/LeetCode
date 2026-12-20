public class Solution
{
    public TreeNode[] SplitBST(TreeNode root, int target)
    {
        var node = root;
        var result = new TreeNode[2];
        ref var nodeL = ref result[0];
        ref var nodeR = ref result[1];

        while (node != null)
        {
            if (node.val > target)
            {
                nodeR = node;
                nodeR = ref node.left;
                node = node.left;
                nodeR = null;
            }
            else if (node.val <= target)
            {
                nodeL = node;
                nodeL = ref node.right;
                node = node.right;
                nodeL = null;
            }
        }

        return result;
    }
}