public class Solution
{
    public TreeNode RemoveLeafNodes(TreeNode root, int target)
    {
        if (root != null)
        {
            root.left = RemoveLeafNodes(root.left, target);
            root.right = RemoveLeafNodes(root.right, target);
            var remove = root.left == null && root.right == null && root.val == target;
            root = remove ? null : root;
        }

        return root;
    }
}