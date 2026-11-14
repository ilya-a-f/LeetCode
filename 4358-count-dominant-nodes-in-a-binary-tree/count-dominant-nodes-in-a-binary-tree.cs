public class Solution
{
    public int CountDominantNodes(TreeNode root)
    {
        var result = 0;
        Dfs(root);
        return result;

        int Dfs(TreeNode root)
        {
            if (root == null)
                return int.MinValue;

            var max = root.val;
            max = Math.Max(max, Dfs(root.left));
            max = Math.Max(max, Dfs(root.right));
            result += max == root.val ? 1 : 0;
            return max;
        }
    }
}