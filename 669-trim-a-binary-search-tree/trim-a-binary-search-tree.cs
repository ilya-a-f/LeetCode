public class Solution
{
    public TreeNode TrimBST(TreeNode root, int low, int high)
    {
        if (root == null)
            return null;

        root.left = TrimBST(root.left, low, high);
        root.right = TrimBST(root.right, low, high);

        if (root.val < low || root.val > high)
            root = root.left ?? root.right;

        return root;
    }
}
