public class Solution
{
    public int CountDominantNodes(TreeNode root)
    {
        var result = 0;
        Dfs(root);
        return result;

        int Dfs(TreeNode node)
        {
            if (node == null)
                return int.MinValue;

            var max = node.val;
            max = Math.Max(max, Dfs(node.left));
            max = Math.Max(max, Dfs(node.right));
            result += max == node.val ? 1 : 0;
            return max;
        }
    }
}