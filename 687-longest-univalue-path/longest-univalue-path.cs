public class Solution
{
    public int LongestUnivaluePath(TreeNode root)
    {
        var result = 0;
        Dfs(root, int.MinValue);
        return result;

        int Dfs(TreeNode node, int parentValue)
        {
            if (node == null)
                return 0;

            var left = Dfs(node.left, node.val);
            var right = Dfs(node.right, node.val);
            result = Math.Max(result, left + right);

            if (node.val != parentValue)
                return 0;

            return Math.Max(left, right) + 1;
        }
    }
}