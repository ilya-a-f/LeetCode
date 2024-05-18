public class Solution
{
    public int DistributeCoins(TreeNode root)
    {
        var result = 0;
        Dfs(root);
        return result;

        int Dfs(TreeNode node)
        {
            if (node is null)
                return 0;

            var left  = Dfs(node.left);
            var right = Dfs(node.right);
            var delta = left + right + node.val - 1;
            result += Math.Abs(delta);
            return delta;
        }
    }
}