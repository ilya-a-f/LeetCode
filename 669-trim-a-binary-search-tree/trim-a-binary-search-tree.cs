public class Solution
{
    public TreeNode TrimBST(TreeNode root, int low, int high)
    {
        if (root == null)
            return null;

        var left = TrimBST(root.left, low, high);
        var right = TrimBST(root.right, low, high);

        if (root.val >= low && root.val <= high)
        {
            return new TreeNode(root.val, left, right);
        }
        else
        {
            return left ?? right;
        }
    }
}
