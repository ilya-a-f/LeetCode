public class Solution
{
    public TreeNode RemoveLeafNodes(TreeNode root, int target)
    {
        Dfs(ref root);
        return root;

        void Dfs(ref TreeNode root)
        {
            if (root != null)
            {
                Dfs(ref root.left);
                Dfs(ref root.right);

                if (root.left == null && root.right == null && root.val == target)
                    root = null;
            }
        }
    }
}