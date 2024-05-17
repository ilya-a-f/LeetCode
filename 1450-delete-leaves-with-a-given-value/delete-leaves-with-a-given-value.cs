public class Solution
{
    public TreeNode RemoveLeafNodes(TreeNode root, int target)
    {        
        return Dfs(ref root);

        TreeNode Dfs(ref TreeNode root)
        {
            if (root != null &&
                Dfs(ref root.left) == null &
                Dfs(ref root.right) == null &
                root.val == target)
                root = null;

            return root;
        }
    }
}